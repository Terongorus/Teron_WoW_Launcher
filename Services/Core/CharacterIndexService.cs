using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using TeronWoWLauncher.Models;

namespace TeronWoWLauncher.Services.Core;

/// <summary>
/// Indexes played characters from &lt;wowDir&gt;\WTF\Account\&lt;Account&gt;\&lt;Realm&gt;\&lt;Character&gt;.
/// Separates lightweight change detection (<see cref="HasChanged"/>) from directory enumeration
/// (<see cref="RefreshIfChanged"/>) so idle checks never recurse into SavedVariables or read files.
/// </summary>
public static class CharacterIndexService
{
    public static string? ComputeStamp(string wowDir)
    {
        if (string.IsNullOrWhiteSpace(wowDir))
        {
            return null;
        }

        string accountRoot = Path.Combine(wowDir, "WTF", "Account");
        if (!Directory.Exists(accountRoot))
        {
            return null;
        }

        try
        {
            var sb = new StringBuilder();
            var accountDirs = Directory.GetDirectories(accountRoot)
                .OrderBy(d => d, StringComparer.OrdinalIgnoreCase);

            foreach (string acctDir in accountDirs)
            {
                string acctName = Path.GetFileName(acctDir);
                if (string.Equals(acctName, "SavedVariables", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                sb.Append(acctName).Append('|').Append(Directory.GetLastWriteTimeUtc(acctDir).Ticks).Append(';');

                var realmDirs = Directory.GetDirectories(acctDir)
                    .OrderBy(d => d, StringComparer.OrdinalIgnoreCase);

                foreach (string realmDir in realmDirs)
                {
                    string realmName = Path.GetFileName(realmDir);
                    if (string.Equals(realmName, "SavedVariables", StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    sb.Append(realmName).Append('|').Append(Directory.GetLastWriteTimeUtc(realmDir).Ticks).Append(';');
                }
            }

            return sb.ToString();
        }
        catch (Exception ex)
        {
            Logger.Instance.Warn($"Failed to compute WTF character index stamp: {ex.Message}");
            return null;
        }
    }

    public static bool HasChanged(string wowDir, DirectorySettings settings)
    {
        string? currentStamp = ComputeStamp(wowDir);
        return !string.Equals(currentStamp, settings.CharacterIndexStamp, StringComparison.Ordinal);
    }

    /// <summary>
    /// Refreshes <paramref name="settings"/>.<see cref="DirectorySettings.IndexedCharacters"/> only if
    /// the WTF\Account directory stamp changed. Returns true if the index was updated.
    /// </summary>
    public static bool RefreshIfChanged(string wowDir, DirectorySettings settings)
    {
        string? currentStamp = ComputeStamp(wowDir);
        if (string.Equals(currentStamp, settings.CharacterIndexStamp, StringComparison.Ordinal))
        {
            return false;
        }

        settings.IndexedCharacters = ScanCharacters(wowDir);
        settings.CharacterIndexStamp = currentStamp;
        return true;
    }

    public static List<IndexedCharacter> ScanCharacters(string wowDir)
    {
        var results = new List<IndexedCharacter>();
        if (string.IsNullOrWhiteSpace(wowDir))
        {
            return results;
        }

        string accountRoot = Path.Combine(wowDir, "WTF", "Account");
        if (!Directory.Exists(accountRoot))
        {
            return results;
        }

        try
        {
            foreach (string acctDir in Directory.GetDirectories(accountRoot))
            {
                string acctName = Path.GetFileName(acctDir);
                if (string.Equals(acctName, "SavedVariables", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                foreach (string realmDir in Directory.GetDirectories(acctDir))
                {
                    string realmName = Path.GetFileName(realmDir);
                    if (string.Equals(realmName, "SavedVariables", StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    foreach (string charDir in Directory.GetDirectories(realmDir))
                    {
                        string charName = Path.GetFileName(charDir);
                        if (string.Equals(charName, "SavedVariables", StringComparison.OrdinalIgnoreCase))
                        {
                            continue;
                        }

                        results.Add(new IndexedCharacter
                        {
                            AccountName = acctName,
                            RealmName = realmName,
                            CharacterName = charName,
                        });
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Logger.Instance.Warn($"Failed to scan WTF characters: {ex.Message}");
        }

        results.Sort((a, b) =>
        {
            int realmCmp = string.Compare(a.RealmName, b.RealmName, StringComparison.OrdinalIgnoreCase);
            return realmCmp != 0
                ? realmCmp
                : string.Compare(a.CharacterName, b.CharacterName, StringComparison.OrdinalIgnoreCase);
        });

        return results;
    }
}

