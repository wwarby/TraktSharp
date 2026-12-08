using System;
using System.Linq;
using System.Text.Json;
using FluentAssertions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TraktSharp.Models;
using TraktSharp.Serialization;
using TraktSharp.Tests.Infrastructure;

namespace TraktSharp.Tests.Core;

[TestClass]
public sealed class SerializationTests {

	[TestMethod]
	public void ReadsFullMovie() {
		var movie = JsonSerializer.Deserialize<TraktMovie>(FakeTraktHandler.Fixture("Movies/SummaryFull.json"), TraktJson.Options)!;

		movie.Title.Should().Be("TRON: Legacy");
		movie.Ids!.Trakt.Should().Be(343);
		movie.Ids.Imdb.Should().Be("tt1104001");
		movie.Released.Should().NotBeNull();
		movie.Genres.Should().NotBeEmpty();
	}

	[TestMethod]
	public void KeepsUnknownFieldsAndEnumValues() {
		const string json = """{"name":"My list","privacy":"brand_new_privacy","shiny_new_field":42}""";

		var list = JsonSerializer.Deserialize<TraktList>(json, TraktJson.Options)!;

		list.Privacy.Should().Be(TraktPrivacy.Unknown);
		list.AdditionalData.Should().ContainKey("shiny_new_field");
	}

	[TestMethod]
	public void ReadsDatesLeniently() {
		const string json = """{"first_aired":"2010-12-16","updated_at":"","released":"2010-12-16T08:00:00.000Z"}""";

		var item = JsonSerializer.Deserialize<TraktCalendarItem>(json, TraktJson.Options)!;

		item.FirstAired.Should().Be(new DateTimeOffset(2010, 12, 16, 0, 0, 0, TimeSpan.Zero));
		item.Released.Should().Be(new DateTimeOffset(2010, 12, 16, 8, 0, 0, TimeSpan.Zero));
	}

	[TestMethod]
	public void WritesFlagsAsCommaSeparatedWireValues() {
		Wire(TraktItemTypes.All).Should().Be("movie,show,season,episode");
		Wire(TraktItemTypes.Movie).Should().Be("movie");
		Wire(TraktExtended.Full | TraktExtended.NoSeasons).Should().Be("full,noseasons");
		Wire(TraktHiddenSection.ProgressWatched).Should().Be("progress_watched");

		static string Wire<T>(T value) => JsonSerializer.Deserialize<string>(JsonSerializer.Serialize(value, TraktJson.Options))!;
	}

	[TestMethod]
	public void WritesSyncItems() {
		var items = new TraktSyncItems {
			Movies = [new TraktSyncMovie { Ids = new TraktMovieIds { Trakt = 1 }, WatchedAt = TraktActionDate.Released }],
			Shows = [new TraktSyncShow { Ids = new TraktShowIds { Tvdb = 2 }, Seasons = [TraktSyncSeason.FromNumber(1, 1, 2)] }],
			Episodes = [new TraktSyncEpisode { Ids = new TraktEpisodeIds { Trakt = 3 }, CollectedAt = new DateTimeOffset(2026, 1, 2, 3, 4, 5, TimeSpan.Zero), Is3D = true, MediaType = "bluray" }]
		};

		var json = JsonSerializer.Serialize(items, TraktJson.Options);

		json.Should().Be("""{"movies":[{"ids":{"trakt":1},"watched_at":"released"}],"shows":[{"ids":{"tvdb":2},"seasons":[{"number":1,"episodes":[{"number":1},{"number":2}]}]}],"episodes":[{"ids":{"trakt":3},"collected_at":"2026-01-02T03:04:05.000Z","media_type":"bluray","3d":true}]}""");
	}

	[TestMethod]
	public void ReadsSyncResult() {
		var result = JsonSerializer.Deserialize<TraktSyncResult>(FakeTraktHandler.Fixture("Sync/WatchedAdd.json"), TraktJson.Options)!;

		result.Added!.Movies.Should().BeGreaterThan(0);
		result.NotFound.Should().NotBeNull();
	}

	[TestMethod]
	public void ReadsLastActivities() {
		var activities = JsonSerializer.Deserialize<TraktLastActivities>(FakeTraktHandler.Fixture("Sync/LastActivities.json"), TraktJson.Options)!;

		activities.All.Should().NotBeNull();
		activities.Movies!.WatchedAt.Should().NotBeNull();
	}

	[TestMethod]
	public void ReadsImagesAsAbsoluteUris() {
		const string json = """{"poster":["media.trakt.tv/images/movies/000/001/posters/medium/abc.jpg"]}""";

		var images = JsonSerializer.Deserialize<TraktImages>(json, TraktJson.Options)!;

		images.FirstPoster.Should().Be(new Uri("https://media.trakt.tv/images/movies/000/001/posters/medium/abc.jpg"));
	}

	[TestMethod]
	public void ReadsEveryFixtureWithoutErrors() {
		var root = System.IO.Path.Combine(AppContext.BaseDirectory, "Response");
		var files = System.IO.Directory.GetFiles(root, "*.json", System.IO.SearchOption.AllDirectories);

		files.Should().NotBeEmpty();
		foreach (var file in files) {
			var text = System.IO.File.ReadAllText(file);
			if (string.IsNullOrWhiteSpace(text)) {
				continue;
			}

			var act = () => JsonDocument.Parse(text).RootElement.ValueKind.Should().NotBe(JsonValueKind.Undefined);
			act.Should().NotThrow(file);
		}

		files.Select(System.IO.Path.GetFileName).Should().Contain("Summary.json");
	}

}
