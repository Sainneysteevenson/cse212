using System.Text.Json;

public static class SetsAndMaps
{
    // Problem 1: Find reversed word pairs
    public static string[] FindPairs(string[] words)
    {
        HashSet<string> wordSet = new(words);
        List<string> pairs = new();

        foreach (string word in wordSet)
        {
            if (word == null || word.Length != 2)
                continue;

            string reversed = new string(new[] { word[1], word[0] });

            // CompareOrdinal prevents adding the same pair twice.
            if (wordSet.Contains(reversed) &&
                string.CompareOrdinal(word, reversed) < 0)
            {
                pairs.Add($"{word} & {reversed}");
            }
        }

        return pairs.OrderBy(pair => pair, StringComparer.Ordinal).ToArray();
    }

    // Problem 2: Count the number of people with each education level
    public static Dictionary<string, int> SummarizeDegrees(string filename)
    {
        var degrees = new Dictionary<string, int>();

        foreach (var line in File.ReadLines(filename))
        {
            var fields = line.Split(",");

            if (fields.Length <= 3)
                continue;

            string education = fields[3].Trim();

            if (degrees.ContainsKey(education))
            {
                degrees[education]++;
            }
            else
            {
                degrees[education] = 1;
            }
        }

        return degrees;
    }

    // Problem 3: Determine whether two words are anagrams
    public static bool IsAnagram(string word1, string word2)
    {
        int[] counts = new int[char.MaxValue + 1];

        foreach (char character in word1)
        {
            if (!char.IsWhiteSpace(character))
            {
                char lower = char.ToLowerInvariant(character);
                counts[lower]++;
            }
        }

        foreach (char character in word2)
        {
            if (!char.IsWhiteSpace(character))
            {
                char lower = char.ToLowerInvariant(character);
                counts[lower]--;

                if (counts[lower] < 0)
                    return false;
            }
        }

        // Every character must have been matched.
        foreach (int count in counts)
        {
            if (count != 0)
                return false;
        }

        return true;
    }

    // Problem 5: Get earthquake information from the USGS website
    public static string[] EarthquakeDailySummary()
    {
        const string uri = "https://earthquake.usgs.gov/earthquakes/feed/v1.0/summary/all_day.geojson";

        using var client = new HttpClient();
        using var getRequestMessage = new HttpRequestMessage(HttpMethod.Get, uri);
        using var response = client.Send(getRequestMessage);

        response.EnsureSuccessStatusCode();

        using var jsonStream = response.Content.ReadAsStream();
        using var reader = new StreamReader(jsonStream);

        var json = reader.ReadToEnd();

        using var document = JsonDocument.Parse(json);
        if (!document.RootElement.TryGetProperty("features", out var features) ||
            features.ValueKind != JsonValueKind.Array)
            return [];

        List<string> summaries = new();

        foreach (var feature in features.EnumerateArray())
        {
            string place = "Unknown place";
            string magnitude = "Unknown";

            if (feature.TryGetProperty("properties", out var properties))
            {
                if (properties.TryGetProperty("place", out var placeValue) &&
                    placeValue.ValueKind == JsonValueKind.String)
                    place = placeValue.GetString() ?? place;

                if (properties.TryGetProperty("mag", out var magnitudeValue) &&
                    magnitudeValue.ValueKind != JsonValueKind.Null)
                    magnitude = magnitudeValue.ToString();
            }

            summaries.Add($"{place} - Mag {magnitude}");
        }

        return summaries.ToArray();
    }
}
