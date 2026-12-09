using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using FluentAssertions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TraktSharp.Models;
using TraktSharp.Serialization;

namespace TraktSharp.Tests.Core;

/// <summary>The <c>From...</c> and <c>For...</c> shortcuts build the objects the API expects.</summary>
[TestClass]
public sealed class FactoryTests {

	public static IEnumerable<object[]> Factories() =>
		typeof(TraktClient).Assembly.GetExportedTypes()
			.Where(t => t.Namespace == "TraktSharp.Models")
			.SelectMany(t => t.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly))
			.Where(m => (m.Name.StartsWith("From", StringComparison.Ordinal) || m.Name.StartsWith("For", StringComparison.Ordinal)) && m.ReturnType == m.DeclaringType)
			.Select(m => new object[] { m.DeclaringType!.Name, m.Name, m.ToString()! });

	[TestMethod]
	public void FindsTheFactories() => Factories().Count().Should().BeGreaterThan(25);

	[TestMethod]
	[DynamicData(nameof(Factories))]
	public void FactoryWritesTheValueItWasGiven(string type, string method, string signature) {
		var info = typeof(TraktClient).Assembly.GetExportedTypes().Single(t => t.Name == type)
			.GetMethods(BindingFlags.Public | BindingFlags.Static).Single(m => m.ToString() == signature);
		var args = info.GetParameters().Select(p => Sample(p.ParameterType)).ToArray();

		var result = info.Invoke(null, args)!;
		var json = JsonSerializer.Serialize(result, result.GetType(), TraktJson.Options);

		foreach (var arg in args) {
			var expected = arg switch {
				string s => s,
				long l => l.ToString(System.Globalization.CultureInfo.InvariantCulture),
				int i => i.ToString(System.Globalization.CultureInfo.InvariantCulture),
				Array array when array.Length > 0 => JsonSerializer.Serialize(array.GetValue(0), TraktJson.Options).Trim('"'),
				_ => null
			};
			if (expected != null) {
				json.Should().Contain(expected, $"{type}.{method} should send its argument");
			}
		}
	}

	private static object Sample(Type type) {
		if (type == typeof(string)) {
			return "tt0113277";
		}

		if (type == typeof(long)) {
			return 4321L;
		}

		if (type == typeof(int)) {
			return 7;
		}

		if (type.IsArray) {
			var element = type.GetElementType()!;
			var array = Array.CreateInstance(element, 1);
			array.SetValue(element == typeof(int) ? 3 : element == typeof(long) ? 98765L : Activator.CreateInstance(element), 0);
			return array;
		}

		return Activator.CreateInstance(type)!;
	}

}
