namespace TeronWoWLauncher.Models;

/// <summary>
/// A user-configurable launcher profile. Multiple profiles can share the same <see cref="WowDirectory"/>
/// (e.g., duplicated profiles for different accounts or auto-login characters on the same client install),
/// while installation-level state (applied patches, pristine backup hash, indexed characters) stays in
/// <see cref="DirectorySettings"/> inside that folder.
/// </summary>
public sealed class LauncherProfile
{
    public required string Id { get; set; }

    public string? Name { get; set; }

    public string WowDirectory { get; set; } = string.Empty;

    public string? ClientProfileId { get; set; }

    public string Account { get; set; } = string.Empty;

    /// <summary>DPAPI-protected password (base64), scoped to the current Windows user.</summary>
    public string? EncryptedPassword { get; set; }

    public bool RememberAccountNameInGame { get; set; }

    public bool SavePassword { get; set; } = true;

    public bool AutoLoginEnabled { get; set; }

    public bool AutoEnterWorldEnabled { get; set; }

    public string? AutoEnterCharacterName { get; set; }

    public string? AutoEnterRealmName { get; set; }

    public int LoginDelayMs { get; set; } = 4000;

    public string Realmlist { get; set; } = string.Empty;

    public List<string> EnabledPatchIds { get; set; } = [];

    public Dictionary<string, double> PatchParameters { get; set; } = [];

    public bool CleanWdbBeforeLaunch { get; set; }

    public bool ConfigWtfRewriteEnabled { get; set; }

    public Dictionary<string, string?> ConfigWtfOriginalValues { get; set; } = [];

    public List<string> IgnoredDetectedDlls { get; set; } = [];

    /// <summary>Creates a deep copy of this profile with a new <see cref="Id"/> and <paramref name="newName"/>.</summary>
    public LauncherProfile CloneWithNewId(string newName)
    {
        return new LauncherProfile
        {
            Id = Guid.NewGuid().ToString("N"),
            Name = newName,
            WowDirectory = WowDirectory,
            ClientProfileId = ClientProfileId,
            Account = Account,
            EncryptedPassword = EncryptedPassword,
            RememberAccountNameInGame = RememberAccountNameInGame,
            SavePassword = SavePassword,
            AutoLoginEnabled = AutoLoginEnabled,
            AutoEnterWorldEnabled = AutoEnterWorldEnabled,
            AutoEnterCharacterName = AutoEnterCharacterName,
            AutoEnterRealmName = AutoEnterRealmName,
            LoginDelayMs = LoginDelayMs,
            Realmlist = Realmlist,
            EnabledPatchIds = [.. EnabledPatchIds],
            PatchParameters = [with(PatchParameters)],
            CleanWdbBeforeLaunch = CleanWdbBeforeLaunch,
            ConfigWtfRewriteEnabled = ConfigWtfRewriteEnabled,
            ConfigWtfOriginalValues = [with(ConfigWtfOriginalValues)],
            IgnoredDetectedDlls = [.. IgnoredDetectedDlls],
        };
    }

    public static LauncherProfile FromDirectorySettings(string wowDir, DirectorySettings ds, string? id = null)
    {
        return new LauncherProfile
        {
            Id = id ?? Guid.NewGuid().ToString("N"),
            Name = ds.Name,
            WowDirectory = wowDir,
            ClientProfileId = ds.ClientProfileId,
            Account = ds.Account,
            EncryptedPassword = ds.EncryptedPassword,
            RememberAccountNameInGame = ds.RememberAccountNameInGame,
            SavePassword = ds.SavePassword,
            AutoLoginEnabled = ds.AutoLoginEnabled,
            AutoEnterWorldEnabled = ds.AutoEnterWorldEnabled,
            AutoEnterCharacterName = ds.AutoEnterCharacterName,
            AutoEnterRealmName = ds.AutoEnterRealmName,
            LoginDelayMs = ds.LoginDelayMs,
            Realmlist = ds.Realmlist,
            EnabledPatchIds = [.. ds.EnabledPatchIds],
            PatchParameters = [with(ds.PatchParameters)],
            CleanWdbBeforeLaunch = ds.CleanWdbBeforeLaunch,
            ConfigWtfRewriteEnabled = ds.ConfigWtfRewriteEnabled,
            ConfigWtfOriginalValues = [with(ds.ConfigWtfOriginalValues)],
            IgnoredDetectedDlls = [.. ds.IgnoredDetectedDlls],
        };
    }

    public void CopySettingsFromDirectorySettings(DirectorySettings ds)
    {
        Name = ds.Name;
        ClientProfileId = ds.ClientProfileId;
        Account = ds.Account;
        EncryptedPassword = ds.EncryptedPassword;
        RememberAccountNameInGame = ds.RememberAccountNameInGame;
        SavePassword = ds.SavePassword;
        AutoLoginEnabled = ds.AutoLoginEnabled;
        AutoEnterWorldEnabled = ds.AutoEnterWorldEnabled;
        AutoEnterCharacterName = ds.AutoEnterCharacterName;
        AutoEnterRealmName = ds.AutoEnterRealmName;
        LoginDelayMs = ds.LoginDelayMs;
        Realmlist = ds.Realmlist;
        EnabledPatchIds = [.. ds.EnabledPatchIds];
        PatchParameters = [with(ds.PatchParameters)];
        CleanWdbBeforeLaunch = ds.CleanWdbBeforeLaunch;
        ConfigWtfRewriteEnabled = ds.ConfigWtfRewriteEnabled;
        ConfigWtfOriginalValues = [with(ds.ConfigWtfOriginalValues)];
        IgnoredDetectedDlls = [.. ds.IgnoredDetectedDlls];
    }

    public void ApplyToDirectorySettings(DirectorySettings ds)
    {
        ds.Name = Name;
        ds.ClientProfileId = ClientProfileId;
        ds.Account = Account;
        ds.EncryptedPassword = EncryptedPassword;
        ds.RememberAccountNameInGame = RememberAccountNameInGame;
        ds.SavePassword = SavePassword;
        ds.AutoLoginEnabled = AutoLoginEnabled;
        ds.AutoEnterWorldEnabled = AutoEnterWorldEnabled;
        ds.AutoEnterCharacterName = AutoEnterCharacterName;
        ds.AutoEnterRealmName = AutoEnterRealmName;
        ds.LoginDelayMs = LoginDelayMs;
        ds.Realmlist = Realmlist;
        ds.EnabledPatchIds = [.. EnabledPatchIds];
        ds.PatchParameters = [with(PatchParameters)];
        ds.CleanWdbBeforeLaunch = CleanWdbBeforeLaunch;
        ds.ConfigWtfRewriteEnabled = ConfigWtfRewriteEnabled;
        ds.ConfigWtfOriginalValues = [with(ConfigWtfOriginalValues)];
        ds.IgnoredDetectedDlls = [.. IgnoredDetectedDlls];
    }
}

