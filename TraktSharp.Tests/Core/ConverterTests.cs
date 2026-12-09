using System;
using System.Collections.Generic;
using System.Text.Json;
using FluentAssertions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TraktSharp.Models;
using TraktSharp.Serialization;

namespace TraktSharp.Tests.Core;

[TestClass]
public sealed class ConverterTests {

	private sealed class Dated {
		public DateTimeOffset? At { get; set; }
		public DateTimeOffset Required { get; set; }
	}

	private sealed class Action {
		public TraktActionDate WatchedAt { get; set; }
	}

	[TestMethod]
	[DataRow("\"2024-05-06T07:08:09.000Z\"", "2024-05-06T07:08:09+00:00")]
	[DataRow("\"2024-05-06T08:08:09+01:00\"", "2024-05-06T07:08:09+00:00")]
	[DataRow("\"2024-05-06\"", "2024-05-06T00:00:00+00:00")]
	[DataRow("\"2024-05-06T07:08:09\"", "2024-05-06T07:08:09+00:00")]
	public void ReadsDatesAsUtc(string json, string expected) {
		var result = JsonSerializer.Deserialize<Dated>($"{{\"at\":{json}}}", TraktJson.Options)!;
		result.At.Should().Be(DateTimeOffset.Parse(expected));
		result.At!.Value.Offset.Should().Be(TimeSpan.Zero);
	}

	[TestMethod]
	[DataRow("null")]
	[DataRow("\"\"")]
	[DataRow("\"not a date\"")]
	[DataRow("12345")]
	[DataRow("{\"nested\":true}")]
	public void ReadsBadDatesAsNull(string json) {
		var result = JsonSerializer.Deserialize<Dated>($"{{\"at\":{json},\"required\":{json}}}", TraktJson.Options)!;
		result.At.Should().BeNull();
		result.Required.Should().Be(default);
	}

	[TestMethod]
	public void WritesDatesAsUtcWithMilliseconds() {
		var json = JsonSerializer.Serialize(new Dated { At = new DateTimeOffset(2024, 5, 6, 8, 8, 9, 123, TimeSpan.FromHours(1)), Required = DateTimeOffset.UnixEpoch }, TraktJson.Options);
		json.Should().Be("{\"at\":\"2024-05-06T07:08:09.123Z\",\"required\":\"1970-01-01T00:00:00.000Z\"}");
		JsonSerializer.Serialize(new Dated(), TraktJson.Options).Should().NotContain("\"at\"", "null values are left out");
	}

	[TestMethod]
	public void ActionDatesUseTraktKeywords() {
		TraktActionDate.Now.Value.Should().Be("now");
		TraktActionDate.Released.Value.Should().Be("released");
		TraktActionDate.Unknown.Value.Should().Be("unknown");
		TraktActionDate at = new DateTimeOffset(2024, 1, 2, 3, 4, 5, TimeSpan.FromHours(2));
		at.Value.Should().Be("2024-01-02T01:04:05.000Z");
		at.ToString().Should().Be(at.Value);
		default(TraktActionDate).ToString().Should().BeEmpty();
	}

	[TestMethod]
	public void ActionDatesCompareByValue() {
		TraktActionDate.Now.Should().Be(TraktActionDate.Now);
		(TraktActionDate.Now == TraktActionDate.Now).Should().BeTrue();
		(TraktActionDate.Now != TraktActionDate.Released).Should().BeTrue();
		TraktActionDate.Now.Equals((object) TraktActionDate.Now).Should().BeTrue();
		TraktActionDate.Now.Equals("now").Should().BeFalse();
		TraktActionDate.Now.GetHashCode().Should().Be(TraktActionDate.Now.GetHashCode());
		default(TraktActionDate).GetHashCode().Should().Be(0);
	}

	[TestMethod]
	public void ActionDatesRoundTrip() {
		var json = JsonSerializer.Serialize(new Action { WatchedAt = TraktActionDate.Released }, TraktJson.Options);
		json.Should().Be("{\"watched_at\":\"released\"}");
		JsonSerializer.Deserialize<Action>(json, TraktJson.Options)!.WatchedAt.Should().Be(TraktActionDate.Released);
		JsonSerializer.Deserialize<Action>("{\"watched_at\":\"2024-01-02T01:04:05.000Z\"}", TraktJson.Options)!.WatchedAt.Value.Should().Be("2024-01-02T01:04:05.000Z");
	}

	[TestMethod]
	public void EnumsReadWireNamesNumbersAndUnknownValues() {
		JsonSerializer.Deserialize<TraktPrivacy>("\"friends\"", TraktJson.Options).Should().Be(TraktPrivacy.Friends);
		JsonSerializer.Deserialize<TraktPrivacy>("\"FRIENDS\"", TraktJson.Options).Should().Be(TraktPrivacy.Friends, "wire names are case-insensitive");
		JsonSerializer.Deserialize<TraktPrivacy>("2", TraktJson.Options).Should().Be((TraktPrivacy) 2);
		JsonSerializer.Deserialize<TraktPrivacy>("\"something-new\"", TraktJson.Options).Should().Be(default(TraktPrivacy), "values added to the API later don't break reading");
		JsonSerializer.Deserialize<TraktPrivacy>("true", TraktJson.Options).Should().Be(default(TraktPrivacy));
	}

	[TestMethod]
	public void EnumsUseEnumMemberNames() {
		JsonSerializer.Serialize(TraktReportReason.TooShort, TraktJson.Options).Should().Be("\"too_short\"");
		JsonSerializer.Serialize(TraktExtended.StreamingIds, TraktJson.Options).Should().Be("\"streaming_ids\"");
	}

	[TestMethod]
	public void FlagsWriteEachBitAndReadBack() {
		JsonSerializer.Serialize(TraktSearchType.Movie | TraktSearchType.Person, TraktJson.Options).Should().Be("\"movie,person\"");
		JsonSerializer.Serialize(TraktItemTypes.All, TraktJson.Options).Should().Be("\"movie,show,season,episode\"");
		JsonSerializer.Serialize(TraktExtended.Full | TraktExtended.Images, TraktJson.Options).Should().Be("\"full,images\"");
	}

	[TestMethod]
	public void EnumDictionaryKeysUseWireNames() {
		var json = JsonSerializer.Serialize(new Dictionary<TraktPrivacy, int> { [TraktPrivacy.Friends] = 1 }, TraktJson.Options);
		json.Should().Be("{\"friends\":1}");
		JsonSerializer.Deserialize<Dictionary<TraktPrivacy, int>>(json, TraktJson.Options)!.Should().ContainKey(TraktPrivacy.Friends);
	}

	[TestMethod]
	[DataRow("walter-r2.trakt.tv/images/movies/000/001/poster.jpg", "https://walter-r2.trakt.tv/images/movies/000/001/poster.jpg")]
	[DataRow("//walter-r2.trakt.tv/a.jpg", "https://walter-r2.trakt.tv/a.jpg")]
	[DataRow("https://example.com/a.jpg", "https://example.com/a.jpg")]
	[DataRow("http://example.com/a.jpg", "http://example.com/a.jpg")]
	public void ImageUrlsBecomeAbsolute(string url, string expected) => TraktImages.ToUri(url).Should().Be(new Uri(expected));

	[TestMethod]
	public void MissingImagesAreNull() {
		TraktImages.ToUri(null).Should().BeNull();
		TraktImages.ToUri(" ").Should().BeNull();
		var images = new TraktImages { Headshot = ["a.tv/h.jpg"], Screenshot = ["a.tv/s.jpg"] };
		images.FirstPoster.Should().BeNull();
		images.FirstFanart.Should().BeNull();
		images.FirstHeadshot.Should().Be(new Uri("https://a.tv/h.jpg"));
		images.FirstScreenshot.Should().Be(new Uri("https://a.tv/s.jpg"));
	}

	[TestMethod]
	public void ImageHelpersAreNotSerialized() {
		var json = JsonSerializer.Serialize(new TraktImages { Poster = ["a.tv/p.jpg"] }, TraktJson.Options);
		json.Should().NotContain("first_");
	}

}
