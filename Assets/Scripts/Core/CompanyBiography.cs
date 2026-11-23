// Added by the VoreWar mercenary-company conversion fork.
// 2026-11-13: Generate persistent recruit backgrounds from editable templates and word lists.
// See CHANGES.md and License.txt for GPL-3.0 terms.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using UnityEngine;

internal static class CompanyBiography
{
    private static readonly string[] Sections = { "origin", "formerWork", "departure", "mercenaryStart", "motivation" };
    private static readonly Regex Token = new Regex(@"\{([A-Za-z][A-Za-z0-9_]*)\}", RegexOptions.Compiled);
    private static readonly HashSet<string> DynamicTokens = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        { "name", "species", "subject", "object", "possessive", "possessivePronoun", "reflexive", "is", "was", "has", "does" };
    private static Dictionary<string, string[]> templates, words;
    private static bool loaded;

    internal static void Load()
    {
        if (loaded) return;
        loaded = true;
        try
        {
            string folder = Path.Combine(Application.streamingAssetsPath, "Narrative");
            templates = JsonConvert.DeserializeObject<Dictionary<string, string[]>>(
                File.ReadAllText(Path.Combine(folder, "BackgroundTemplates.json")));
            words = JsonConvert.DeserializeObject<Dictionary<string, string[]>>(
                File.ReadAllText(Path.Combine(folder, "BackgroundWordLists.json")));
            if (templates == null || words == null) throw new InvalidDataException("A background catalog is empty.");
            templates = new Dictionary<string, string[]>(templates, StringComparer.OrdinalIgnoreCase);
            words = new Dictionary<string, string[]>(words, StringComparer.OrdinalIgnoreCase);
            foreach (string section in Sections)
                if (!templates.ContainsKey(section) || templates[section] == null || !templates[section].Any(s => !string.IsNullOrWhiteSpace(s)))
                    throw new InvalidDataException("Missing background section: " + section);
        }
        catch (Exception ex)
        {
            templates = null; words = null;
            Debug.LogWarning("Could not load recruit background catalogs; existing placeholder backgrounds will be used. " + ex.Message);
        }
    }

    internal static void Assign(CompanyCampaign campaign, CompanyCharacter character)
    {
        Load();
        if (templates == null || words == null || campaign.Towns == null || campaign.Towns.Count == 0) return;
        var choices = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var towns = campaign.Towns.Where(t => t != null && !string.IsNullOrWhiteSpace(t.Name)).ToArray();
        if (towns.Length == 0) return;
        choices["town"] = towns[campaign.Next(towns.Length)].Name;
        var result = new System.Text.StringBuilder();
        foreach (string section in Sections)
        {
            var candidates = templates[section].Where(s => !string.IsNullOrWhiteSpace(s) && IsUsable(s)).ToArray();
            if (candidates.Length == 0)
            {
                Debug.LogWarning("No usable recruit background templates in section: " + section);
                return;
            }
            result.Append(Token.Replace(candidates[campaign.Next(candidates.Length)], match =>
            {
                string key = match.Groups[1].Value;
                if (DynamicTokens.Contains(key)) return match.Value;
                string value;
                if (!choices.TryGetValue(key, out value))
                {
                    string[] options = words[key].Where(s => !string.IsNullOrWhiteSpace(s)).ToArray();
                    choices[key] = value = options[campaign.Next(options.Length)];
                }
                return CapitalizeIfRequested(key, value);
            }));
        }
        character.Biography = result.ToString();
        character.BiographyUsesTokens = true;
    }

    private static bool IsUsable(string template)
    {
        foreach (Match match in Token.Matches(template))
        {
            string key = match.Groups[1].Value;
            string[] entries;
            if (DynamicTokens.Contains(key) || string.Equals(key, "town", StringComparison.OrdinalIgnoreCase)) continue;
            if (!words.TryGetValue(key, out entries) || entries == null || !entries.Any(s => !string.IsNullOrWhiteSpace(s))) return false;
        }
        return true;
    }

    internal static string Display(CompanyCharacter character)
    {
        if (character == null) return "";
        string biography = character.Biography ?? "";
        if (!character.BiographyUsesTokens || character.Unit == null) return biography;
        Unit unit = character.Unit;
        bool plural = string.Equals(Pronoun(unit, 5, "plural"), "plural", StringComparison.OrdinalIgnoreCase);
        return Token.Replace(biography, match =>
        {
            string key = match.Groups[1].Value;
            string value;
            switch (key.ToLowerInvariant())
            {
                case "name": return unit.Name ?? "";
                case "species": value = SpeciesPolicy.DisplayName(unit.Race); break;
                case "subject": value = Pronoun(unit, 0, "they"); break;
                case "object": value = Pronoun(unit, 1, "them"); break;
                case "possessive": value = Pronoun(unit, 2, "their"); break;
                case "possessivepronoun": value = Pronoun(unit, 3, "theirs"); break;
                case "reflexive": value = Pronoun(unit, 4, "themself"); break;
                case "is": value = plural ? "are" : "is"; break;
                case "was": value = plural ? "were" : "was"; break;
                case "has": value = plural ? "have" : "has"; break;
                case "does": value = plural ? "do" : "does"; break;
                default: return match.Value;
            }
            return CapitalizeIfRequested(key, value);
        });
    }

    private static string Pronoun(Unit unit, int index, string fallback)
    {
        try { string value = unit.GetPronoun(index); return string.IsNullOrEmpty(value) ? fallback : value; }
        catch (Exception) { return fallback; }
    }
    private static string CapitalizeIfRequested(string token, string value)
    {
        return string.IsNullOrEmpty(value) || !char.IsUpper(token[0]) ? value : char.ToUpperInvariant(value[0]) + value.Substring(1);
    }
}
