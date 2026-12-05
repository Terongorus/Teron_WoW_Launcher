# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).
Versions follow major.minor.hotfix (e.g. 1.2.3).

## [2.4.0-beta.1] - 2026-12-05

### Added

- **Duplicate Profile**: added a Copy button next to each profile in the Home tab's Profiles list, creating a duplicate with `" - Copy"` / `" - Copy (#)"` naming (stripping any existing copy suffix first) and switching to the new profile automatically.
- **Multi-profile shared directories**: decoupled profile identity from `WowDirectory` (with automatic one-time migration from `ManagedDirectories`) so multiple profiles can share the same WoW installation folder with separate accounts, realmlists, auto-enter characters, and tweak selections.
- **Auto-login character selection**: added **Auto-enter world with character** and a character dropdown under Profile settings → Advanced, backed by low-resource `WTF\Account` character indexing (`CharacterIndexService`, checking directory stamps and watching `WTF\Account` for changes).
  - When enabled alongside Auto-Login, `TeronAutoLogin.dll` switches to the character's realm via `RealmList` if needed, selects the character on Character Select, and enters the world automatically once per login/disconnect cycle.

### Changed

- **DLL injection resilience**: increased `LoadLibraryW` wait timeout from 10s to 30s to tolerate cold antivirus scans on newly built DLLs, and made `TeronAutoLogin.dll` an optional helper so a `LoadLibraryW` `NULL` return falls back to `SendInput` auto-login instead of aborting the game launch.

## [2.3.0] - 2026-11-24

### Added

- **In-process Auto-Login & disconnect re-login**: added a bundled 32-bit native helper (`TeronAutoLogin.dll`) injected automatically when Auto-Login is enabled, receiving DPAPI-decrypted credentials in memory over a current-user named pipe instead of using `SendInput` or storing plaintext in `Config.wtf`.
  - Logs in directly in-process without stealing foreground focus (`SetForegroundWindow`) or depending on keyboard layout.
  - Detects when `WoW.exe` returns to the login screen after a disconnect and automatically re-fills and re-logs in once (dismissing `DISCONNECTED` notices while skipping if an error `GlueDialog` is shown, with a 1-retry guard).
  - Automatically falls back to the existing `SendInput` auto-login if `TeronAutoLogin.dll` is missing or cannot hook a custom client build.
- **Remember account name (in-game)** toggle (Profile → Login): syncs `SET accountName` in `WTF\Config.WTF` and the login screen's "Remember Account Name" checkbox across both the in-process helper and `SendInput` fallback.

### Fixed

- **Auto-Login `SendInput` fallback with "Remember Account Name"**: checked `WTF\Config.WTF`'s `accountName` CVar so when the client pre-fills the username and focuses the password box, the fallback no longer types the password into the username field.

## [2.2.1] - 2026-11-23

### Fixed

- **Quest Log Patch**: fixed an off-by-one payload offset (`0x19B` instead of `0x19A`) that overwrote a `jb` opcode in the `.octoql` section and caused an access violation (`0xC0000005`) when launching `WoW.exe` with the tweak enabled.
- **Quest Log Patch rebuild detection**: versioned the `quest-log-patch` signature (`:v2`) so directories that already had the tweak applied automatically rebuild `WoW.exe` from the pristine backup without needing to toggle the patch off and on.

## [2.2.0] - 2026-11-17

### Added

- **Check for updates** button (Settings → Launcher updates): manually checks GitHub Releases for a newer launcher installer while retaining the automatic startup check.
- **Ignore updates** toggle (Settings → Launcher updates): global setting that ignores any newer launcher version found on GitHub Releases while enabled.

### Fixed

- **"What's new?" dialog**: normalized the 4-part assembly version (`X.Y.Z.Build`) to 3-part SemVer (`X.Y.Z`) when matching `CHANGELOG.md` headers so the post-update changelog popup displays properly, and avoided overwriting `LastSeenVersion` if the changelog fetch fails.
- **Multi-monitor window placement**: persisted the last-used monitor device name (`WindowMonitor`) alongside window bounds/state and deferred `Maximized` restoration until `SourceInitialized` so the launcher opens directly on the saved monitor instead of starting on the primary monitor.

## [2.1.0] - 2026-11-17

### Added

- **Quest Log Patch** (Vanilla+ profiles): adds a configurable PE patch (20–40 quests) that
  expands the client's quest log capacity beyond the vanilla 20-quest limit (actual in-game cap
  still depends on the realm backend).
- **Focus the launcher when the game closes** (Settings → Launcher window): global toggle
  controlling whether the launcher automatically returns to the foreground after the game exits
  (enabled by default; uncheck to avoid interrupting single-monitor setups).

### Changed

- Extended the executable patcher to support PE section-append patches alongside classic byte
  edits, with stricter structural verification and error reporting.
- Refactored internal services to static helpers and source-generated regexes, and updated
  `SharpCompress` (0.50.4) and `LibGit2Sharp` (0.32.0).

### Fixed

- Updated the Inno Setup installer script output directory to `Build\InstallerPackage`.

## [2.0.0] - 2026-08-25

The 2.0.0 pre-release cycle (beta.1 through beta.5), promoted to a stable release, plus one
further tweak. Everything below is new or changed since the last stable release, v1.12.0.

### Added

- **Profiles**: the launcher now manages multiple WoW installations at once. Each Profile
  bundles its own directory, name, realmlist, Client identifier, login delay/WDB cleanup, and
  account — add, rename, switch, and delete them from the Home tab's three-column layout
  (News/Changelog, Profile list, that profile's settings), with every other tab (Tweaks, DLLs,
  MPQ Patches, Addons) following whichever Profile is active. A fresh install seeds a default
  Profile automatically instead of showing an empty list.
- **Client Identifiers**: a shared, editable table (Settings tab) of known clients — name,
  download URL, and category (Vanilla or Vanilla+) — seeded with Kronos, TurtleWoW, and OctoWoW,
  replacing the old fixed three-way client-type choice. Each Profile picks one by reference; a
  custom/unknown Vanilla+ client gets a generic, byte-verified baseline.
- **Patch reversibility**: TurtleWoW/OctoWoW tweaks that ship baked into the client (Large
  Address Aware, sound-in-background, auto-loot, the camera rotation glitch fix, widescreen FoV,
  nameplate distance) are now genuinely togglable — unchecking one reverts that byte range to
  Blizzard's original value — instead of read-only "already included" notes.
- Addons tab gained a **Browse** sub-tab: search and filter Legacy-WoW's (~700 entries) and
  Warperia's addon catalogs directly inside the launcher, read each addon's own description, and
  install in one click.
- Local ("Manual") addon folders with a real `.git` checkout now auto-link to their GitHub/GitLab
  remote on Refresh, enabling update checks for addons cloned in by hand. GitLab repo URLs are
  now supported as an addon source too, alongside GitHub, direct archive URLs, and local archives.
- A Config.WTF toggle on the Tweaks tab forces the specific settings some HD/visual MPQ patches
  need to render correctly, reapplied automatically at the start of every launch.
- Custom MPQ patches and DLLs now show a real title/author/description/version/website when the
  file itself provides it (extracted from a bundled `Patch.toc`/readme, or the DLL's own version
  resource), with an info button to fill in whatever wasn't found automatically. Search boxes
  added to MPQ Patches and DLLs (Addons already had one).
- The launcher checks GitHub on startup for a newer stable release and offers to update:
  confirming downloads the installer, verifies it against the release's own published checksum,
  and launches it. A "what's new" summary shows once automatically the first run after updating.
- Client download/install/update/repair and the launcher's own self-update now show a real
  progress percentage, transfer speed, and estimated time remaining instead of a generic spinner;
  canceling an in-progress download asks for confirmation first.
- The installer offers a Start Menu shortcut checkbox alongside the existing desktop shortcut one.

### Changed

- Icon buttons (Add/Install/Update/Remove) now use a consistent color across every tab, matching
  the Play button's own state palette, instead of most sharing a plain neutral gray.
- Static per-tab and footer status labels are replaced with toast notifications: a stack of up to
  5 dismissible tab-scoped cards, plus a whole-launcher banner for overall status/directory-switch
  warnings.
- The DLLs tab is a single list (tracked DLLs grouped above detected ones) instead of two
  side-by-side panels, each row with its own track/untrack/ignore/info buttons directly on it.
- The Tweaks tab is split into Mandatory (Signature Removal, Large Address Aware, the Config.WTF
  toggle) and Optional sections.
- The launcher's own per-directory files (addon tracking, DLL/MPQ patch info, directory settings,
  DLL load-order cache) now live inside a `.teronwow` subfolder in each WoW installation instead
  of sitting loose alongside the actual game files.
- The Tweaks/DLLs/MPQ Patches/Addons/Settings page card width and the Home tab's column margins
  now scale with the window's own width instead of fixed values, so a maximized window on a large
  monitor doesn't strand content in empty side margins.
- The launcher's default and enforced-minimum window size is now 1350×900 (was 980×700 default /
  820×540 minimum).
- Addon installs (extracting a downloaded archive, copying a git-tracked working tree) now run on
  a background thread instead of freezing the launcher window for the duration.

### Fixed

- The custom window-chrome fix for the maximize-overhang bug was silently disabling WPF's own
  minimum-size enforcement, letting the window shrink far below its declared minimum and badly
  break the three-column Home layout.
- TurtleWoW's max-camera-distance tweak could incorrectly report a client as "already patched" on
  builds that ship `CameraDistanceMax` already raised to 100 instead of the previously-assumed 50.
- Toggling a tweak against a mismatched Client identifier now shows a dialog explaining the
  problem with a one-click "Fix It", instead of a toast or a raw stack trace only visible in the
  Log tab.
- Warperia addon installs failed every time with a decoding error (the site's download token is
  unpadded base64); addon archive installs now share the same zip-slip path-traversal guard the
  client installer already had.
- The startup addon refresh (and manual Refresh) no longer crashes the whole launcher on an
  unexpected error — it logs and shows a toast instead.
- Several smaller UI fixes: invisible dropdown/Profile-list text against the dark background,
  addon Browse's list not wrapping or scrolling correctly, a shared scrollbar staying visible on
  the wrong sub-tab, and a stale self-update temp folder left behind under `%TEMP%`.

## [2.0.0-beta.5] - 2026-08-25

### Changed

- The Tweaks/DLLs/MPQ Patches/Addons/Settings page card and the Home tab's three column margins now
  scale with the window's own width instead of using fixed values everywhere. Below roughly 1160px
  wide, both look exactly as before (the page card stays capped at 720px, Home's margins stay at
  50/40); above that, the page card grows up to 1400px so a maximized window on a large or ultrawide
  monitor doesn't strand its content in a wall of empty side margins, and Home's margins shrink down
  toward 20/16 as the window approaches the enforced 900px minimum, giving the three columns more
  usable width right where it was tightest.
- Trimmed the MPQ Patches and Addons tab description text (split one run-on note into two lines on
  MPQ Patches, dropped a redundant sentence on Addons) and gave Repair Game Files its own accent
  color, matching Delete Game Files' existing treatment.

## [2.0.0-beta.4] - 2026-08-24

### Added

- Local ("Manual") addon folders with a real `.git` checkout are now automatically linked to their
  GitHub/GitLab remote on Refresh — enabling update checks for addons you cloned in by hand instead
  of leaving them permanently untrackable. Checked for already-tracked folders too, not just
  newly-discovered ones, so an addon adopted before this existed (or one you added a remote to
  afterward) still gets picked up.

### Changed

- Toggling a tweak against a mismatched Client identifier now shows a dialog explaining the
  problem, with a one-click "Fix It" that jumps straight to the Client identifier dropdown in
  Profile settings, instead of a toast.
- The Profile list's Add/Remove controls now match the icon-button style already used on the
  DLLs/MPQ Patches/Addons tabs (a colored add icon, a colored trash icon) instead of a plain text
  button and an unstyled "×".
- The active/selected profile row's highlight is now a single consistent gold accent (border +
  fill), replacing a mismatched blue border with a gold fill.
- The launcher window's enforced minimum size is now 900×600 (was 820×540).

### Fixed

- A launcher with no tracked WoW directories yet (a brand-new install) showed an empty Profile list
  until the user noticed and clicked Add Profile themselves; a default profile — pointed at the
  launcher's own folder, or an existing pre-Profiles installation directory if one was already
  configured — is now seeded automatically.
- The custom window-chrome fix for the maximize-overhang bug was silently preventing WPF's own
  MinWidth/MinHeight enforcement from ever running, letting the window shrink far below its
  declared minimum size and badly break the 3-column Home layout.
- The Profile list's row text was rendering at WPF's own default styling (black, ~12px) instead of
  the app's theme, since a bare TextBlock has no app-wide default style to fall back on — nearly
  invisible against the dark background.
- TurtleWoW's max-camera-distance tweak could incorrectly report a client as "already patched" and
  refuse to establish a pristine backup, on TurtleWoW builds that ship CameraDistanceMax already
  raised to 100 instead of the previously-assumed 50.

## [2.0.0-beta.3] - 2026-08-24

### Added

- **Client Identifiers**: a shared, editable table (Settings tab) of known clients — name,
  download URL, and category (Vanilla or Vanilla+) — seeded with Kronos, TurtleWoW, and OctoWoW
  defaults, replacing the old fixed three-way client-type choice and single global download URL.
  Each profile picks one by reference, so several profiles can point at the same server without
  re-entering its URL, and a custom/unknown Vanilla+ client is supported too (it just gets the
  generic, byte-verified Vanilla+ baseline instead of a known seed's own extra-widened values).
- TurtleWoW/OctoWoW tweaks that ship already baked into the client (Large Address Aware,
  sound-in-background, auto-loot, the camera rotation glitch fix, widescreen FoV, nameplate
  distance) are now genuinely togglable instead of read-only "already included" notes —
  unchecking one actually reverts that byte range to Blizzard's original value on rebuild. They
  default to checked the first time a profile's patches are configured, so an existing install
  isn't silently reverted the moment this shipped.
- Home tab redesigned around **Profiles**: a three-column layout (News/Changelog, a Profile list,
  and that profile's settings) replaces the old two-column Realm/Login layout. A Profile bundles a
  directory, name, realmlist, Client identifier, login delay, WDB cleanup, and login credentials —
  add, rename, switch, and delete them entirely from Home, with every other tab (Tweaks, DLLs, MPQ
  Patches, Addons) following whichever profile is active. Play/Install stays disabled, with an
  inline explanation, until a profile has a Client identifier assigned.

### Changed

- Settings tab trimmed now that Home's Profile settings panel owns them: installation directory,
  realmlist, the old singular client-profile selector, login delay, and the WDB cleanup toggle are
  gone from Settings — only Client Identifiers (the shared table), Repair/Delete Game Files
  (applying to whichever profile is active on Home), Config.WTF, Launcher window, and Ignored DLLs
  remain.
- "Client Profile(s)" was renamed to "Client Identifier(s)" throughout the UI to avoid clashing
  with the new "Profile" (WoW directory/installation) concept — purely a naming change, no
  behavior difference.
- Vanilla+ (TurtleWoW/OctoWoW) tweaks now apply in the same fixed order as the plain Vanilla
  catalog, instead of a different order that made the two catalogs' Tweaks-tab layouts inconsistent
  with each other.
- A profile with no Client identifier assigned shows an inline warning and a disabled Play/Install
  button instead of a blocking pop-up dialog.

### Fixed

- A `PatchCatalog` static-initialization-order bug could throw a `NullReferenceException` on
  startup (constant fingerprint fields were declared after the catalog fields that captured them).
- Addon definitions from one WoW directory could incorrectly appear as tracked in another
  directory's own addon list, if that other directory's addons.json had never been created yet
  when a legacy global-addons migration ran — the migration now only adopts entries whose folders
  actually exist on disk for the directory it's migrating into.
- Selecting a Client identifier, or naming a profile, didn't show up in the Profile list, the
  Tweaks tab, or the Play-button gate until several hundred milliseconds later (or, in the worst
  case, only after restarting) — those all read a value that's only updated on the debounced
  settings-save tick; they now read the live UI selection directly instead.
- Applying a tweak against a profile whose Client identifier doesn't actually match its WoW.exe
  (most commonly: the wrong identifier assigned to a directory) failed with the underlying error
  only ever visible in the Log tab as a raw stack trace; it now surfaces as a toast naming the
  mismatched identifier and pointing at Profile settings, instead of failing silently from the
  user's point of view.
- The Realmlist field (the one editable dropdown in the app) clipped its own text, because its
  internal text box picked up the app-wide text box style's padding on top of the dropdown's own,
  doubling the vertical inset.
- The Profile list read as a wall of near-invisible text over the background art (fully transparent
  row backgrounds); rows now sit inside a solid card with a solid per-row background.

## [2.0.0-beta.2] - 2026-07-20

### Added

- A Config.WTF toggle on the Tweaks tab forces the specific settings some HD/visual MPQ patches
  (e.g. Project Reforged Kronos) need to render correctly, re-applied automatically at the start
  of every launch since the game client can rewrite some of the same settings itself between
  sessions. Only touches the handful of keys it needs — every other video setting is left exactly
  as you set it.
- Custom MPQ patches now show a real title, author, description, version, and website when
  available, auto-extracted from a bundled `Patch.toc` or readme-style file inside the patch
  itself. A new info button per patch lets you fill in whatever wasn't found automatically.
- DLLs now support the same kind of info entry — many small hand-built mod DLLs carry no
  version/author/description in the file itself, so a new info button per DLL lets you fill that
  in by hand. Anything the DLL's own file already provides is shown read-only.
- Search boxes added to the MPQ Patches and DLLs tabs (Addons already had one).

### Changed

- The Tweaks tab is now split into "Mandatory" and "Optional" sections. Mandatory (Signature
  Removal, Large Address Aware, the Config.WTF toggle) is called out explicitly as what you need
  enabled to safely run custom MPQ patches; everything else is optional quality-of-life/visual
  tweaks that work with or without them.
- The DLLs tab is restructured into a single list instead of two separate side-by-side panels —
  every DLL sitting in the game folder shows up together, tracked ones grouped above detected
  ones, each with its own track/untrack, ignore, and info buttons directly on the row instead of
  needing to select an item first and click a separate toolbar button.
- The launcher's own per-directory files (addon tracking, DLL/MPQ patch info, directory settings,
  DLL load-order cache) now live inside a `.teronwow` subfolder in each WoW installation instead
  of sitting loose alongside your actual game files.

### Fixed

- The launcher window no longer overhangs past the screen edge when maximized — content used to
  read as pushed in a few pixels from every edge compared to the same window restored.
- An addon with no version listed in its `.toc` now shows "v?" instead of a blank gap; an addon
  whose `.toc` version already starts with "v" no longer shows a doubled "vv1.0.0".
- Fixed a rare case where adding a new WoW installation could silently copy in another
  installation's saved account/realmlist/tweaks instead of starting fresh, if an earlier internal
  cleanup step failed without being noticed.
- The launcher could potentially crash during Install if pointed at a folder already containing a
  corrupted or locked `WoW.exe`.
- Removing an addon (especially one tracked via GitHub) or clearing the WDB cache before launch no
  longer freezes the launcher window while it works.

## [2.0.0-beta.1] - 2026-07-17

### Added

- Addons tab gained a Browse sub-toggle alongside Installed: search and filter Legacy-WoW's full
  addon catalog (~700 entries, by category) and Warperia's paginated catalog directly inside the
  launcher, view each addon's own description page, and install straight from the browse results
  using the same install path as pasting a URL manually.
- The launcher now supports multiple WoW installations: a quick-switch dropdown on the Home tab
  lists every installation directory you've ever pointed it at, and switching one loads that
  directory's own account, realmlist, tweaks, patches, DLLs, and addons instead of sharing one
  global set across every folder. If a previously-configured directory no longer exists on disk,
  the launcher now falls back to the most recently used surviving one automatically, with a clear
  warning instead of silently failing.
- The launcher's own location is no longer tied to any WoW installation — it can live anywhere
  and simply points at whichever game folder(s) you configure, instead of assuming it's installed
  inside one.
- Installing over an existing, already-up-to-date 1.12.1 client now adopts it in place instead of
  blindly re-downloading and overwriting it.
- The launcher now checks GitHub on startup for a newer stable release and offers to update:
  confirm the prompt and it downloads the installer, verifies it against the release's own
  published checksum, then launches it and closes itself so the update can proceed.
- A "what's new" summary now shows once, automatically, the first time you run the launcher after
  it's updated to a new version.
- Client download/install/update/repair, extraction, and the launcher's own self-update download
  now all show a real progress percentage, transfer speed, and estimated time remaining, instead
  of a generic spinner that gave no sense of how long an install or extraction would actually
  take.
- Canceling an in-progress download now asks for confirmation first, instead of stopping
  immediately on a single click.
- GitLab repo URLs are now supported as an addon source alongside GitHub — paste a
  `gitlab.com/...` repo link and it installs and tracks for updates the same way.
- Add/Install/Update/Remove icon buttons now use a consistent color across every tab (DLLs, MPQ
  Patches, Addons Installed and Browse) matching the Play button's own state palette — green for
  Add, blue for Install, gold for Update, and a new red for Remove/Uninstall — instead of most of
  them sharing the same plain neutral gray as unrelated actions like Refresh.
- The installer now offers a Start Menu shortcut checkbox alongside the existing desktop shortcut
  one, so either can be turned off independently instead of always creating a Start Menu entry.

### Changed

- Reorganized every service class into namespaced subfolders (`Services/Addons`, `Services/Core`,
  `Services/Dlls`, `Services/Launch`, `Services/Patching`, `Services/UI`) instead of one flat
  `Services` folder — no behavior change, purely internal organization.
- Replaced the static per-tab and footer status labels with toast notifications: tab-scoped
  messages now appear as a stack of up to 5 dismissible cards floating over the active tab, and
  whole-launcher messages (overall status, directory-switch warnings) show as a single banner that
  auto-dismisses for informational messages but stays until closed for warnings/errors. This also
  fixes tab-scoped messages going invisible when triggered from a sub-tab (e.g. addon Browse) that
  wasn't the one the old static label lived on.
- Addon installs — copying a multi-folder local addon, extracting a downloaded archive, and
  copying a GitHub/GitLab-tracked addon's working tree — now run on a background thread instead
  of freezing the launcher window for the duration, matching the client installer's own behavior.
- A fresh WoW installation directory now starts with every Tweaks-tab patch unchecked, rather than
  silently inheriting whichever ones happened to be enabled by default — each installation's
  settings are fully independent (see multi-installation support above).
- Home tab's Client Path, Realm, and Login sections now sit in that fixed order with even spacing
  between them that scales with the window instead of using mismatched fixed-pixel gaps.

### Fixed

- Non-editable dropdowns (used by the new addon Browse category filter) rendered with invisible
  selected-item text; a shared style trigger only ever handled the editable case used by the
  Realmlist history dropdown.
- Height-constrained lists (used by Browse's results) could ignore their own scrollbar visibility
  and horizontal-scroll settings, letting long addon names/descriptions run off the side instead
  of wrapping.
- A shared scrollbar between the Installed and Browse sub-tabs stayed visible even while its own
  sub-tab wasn't the active one.
- Switching from a long addon list to a much shorter one (e.g. changing a Browse filter) could
  leave the list scrolled partway down instead of resetting to the top.
- Loading the addon Browse tab no longer fires a thumbnail/detail fetch for every single entry at
  once (noticeable stutter on Legacy-WoW's ~700-entry catalog) — only rows actually scrolled into
  view are fetched.
- Warperia addon installs failed every time with a decoding error, because the site's download
  token is base64 without padding and .NET's decoder requires it; the token is now padded before
  decoding.
- Extended the client installer's zip-slip path-traversal guard to addon archive installs as well
  (a maliciously crafted addon archive could otherwise have written outside the intended addon
  folder) — addon sources are third-party content and deserve at least the same guard as the
  launcher's own client download.
- The startup addon refresh (and manual Refresh) could crash the whole launcher on an unexpected
  error with nothing catching it; it now logs and shows a toast instead.
- Adding an addon whose source download itself fails is now handled by the add flow directly
  rather than depending on whichever caller happens to wrap it.
- A normal client download no longer double-checks the remote version a second time after already
  confirming it during the download step.
- The launcher no longer leaves a temporary installer folder behind under `%TEMP%` after every
  self-update — stale ones from previous updates are now swept automatically on the next check.
- The addon marketplace cache loader now tolerates any read/parse failure instead of only a
  malformed-JSON one, falling back to a fresh fetch either way.
- The auto-update checker's version comparison couldn't parse a running pre-release version (e.g.
  this beta), which would have silently disabled update checking entirely for anyone on a beta
  build; it now strips the pre-release suffix before comparing, so a beta install can still
  correctly detect a newer stable release.
- The installer's title bar/version display showed a padded four-part version number (e.g.
  "1.12.0.0") instead of the real three-part one, because the build passed MSBuild's auto-padded
  `FileVersion` to the installer script instead of the project's actual `Version` string.

## [1.12.0] - 2026-07-15

### Added

- Legacy-WoW and Warperia addon page URLs are now supported as addon sources, alongside GitHub
  and direct archive links — paste a `legacy-wow.com/vanilla-addons/...` or
  `warperia.com/addon-vanilla/...` addon page and it installs and tracks for updates the same way.

### Fixed

- The realm-status dot no longer deletes a perfectly valid realm from history just because this
  machine has no network connection at the moment (Wi-Fi down, cable unplugged, etc.). It now
  shows a distinct "no network" indicator instead and leaves history untouched until a real check
  can run.
- Auto-login gives a Direct3D9 hook/translation layer (most commonly DXVK's `d3d9.dll`) extra time
  to bring up its device and show the game window before giving up — previously a single fixed
  timeout could log "game window not found" for a launch that just needed a few more seconds.
- Addons whose real download resolves to a plain archive URL (not GitHub) — including the two new
  sources above — now actually extract correctly; the destination folder was never being created
  before handing it to the archive extractor, only working for local files added before this fix.
- Update checks for any non-GitHub-sourced addon (direct archive, Legacy-WoW, Warperia) now
  actually compare signatures instead of silently re-adopting the latest one as a new baseline on
  every check, which meant those addons could never be flagged as updatable.

## [1.11.0] - 2026-07-12

### Added

- "Clean up client cache (WDB) before every launch" option (Settings tab): deletes the WDB folder
  right before Play starts the game. The client rebuilds it automatically from the server, so this
  is always safe — useful on private servers where stale cached item/quest data causes wrong
  names, tooltips, or icons.
- "Minimize the launcher when the game starts" option (Settings tab): minimizes the launcher the
  moment the game process is up and every DLL is injected, rather than waiting for auto-login to
  finish first.
- The launcher now always comes back to the foreground automatically the moment the game closes,
  whether or not the option above is enabled — no more manually alt-tabbing back to it.
- The Addons tab's "Refresh" (local-folder adoption + update check) now also runs once
  automatically on startup, alongside the DLL and MPQ patch scans that already did.
- The Play button now turns a flat gray whenever it's actually disabled (game already running, or
  a launch/install/update in progress), instead of just fading its state color to partial opacity.

### Fixed

- The multi-instance guard now tracks the launched game's process ID from the moment it's created
  and injected, instead of only after the entire launch (including auto-login) finishes — closing
  a window where clicking Play again during that stretch would fall back to a less reliable,
  folder-based process check.

## [1.10.0] - 2026-07-11

### Added

- Live realm status indicator next to the Realmlist label: a dot that turns green when the
  configured realm's auth server actually accepts a TCP connection, red when a real host refuses
  or times out, and gray when the address doesn't even resolve via DNS — deliberately not a ping,
  since a host can answer ICMP while its login service is down (or block ICMP while fully up) and
  prove nothing either way.
- The Realmlist field is now an editable dropdown remembering every realm you've actually used.
  Only realms that resolve get cached (a typo'd address is discarded, not saved), and a cached
  realm is automatically pruned if a later check finds it no longer resolves at all.
- A dimmed background image behind the tab content, randomly chosen once per launch from a set of
  Turtle WoW concept art.
- The Log tab has been redesigned to match the rest of the app — a pinned header and toolbar over
  a scrolling list, entries color-coded by severity, and Clear, Copy, and Open Folder actions.

### Fixed

- The Play button could still launch a second WoW.exe instance while the first was mid-load: the
  guard now tracks the actual launched process by PID instead of relying on a fragile
  path-matching check that could silently misreport "not running" right after injection.
- Auto-login could type credentials into the wrong window if focus shifted away during the
  loading screen — it now verifies the game window is actually focused, retrying briefly before
  giving up, rather than typing blind.
- Auto-login's load-detection no longer needs elevated access to the freshly-launched process
  (which intermittently failed with "access is denied" right after injection); it now waits on
  the game window's own responsiveness instead, with the configured delay kept as a true fallback
  if that check can't complete in time.
- WoW.exe patch rebuilds/restores, and writes to `settings.json`, `addons.json`, `realmlist.wtf`,
  `dlls.txt`, and `dlls.txt.cache`, are now atomic (write-to-temp-then-rename) instead of writing
  directly over the live file — an interruption mid-write (crash, killed process, disk hiccup)
  can no longer leave any of them corrupted or truncated. Writing `realmlist.wtf` now also reads
  it back afterward to confirm the change actually took, warning in the Log tab if it didn't.
- Added an integrity check for the pristine WoW.exe backup that every executable patch is rebuilt
  from, run once per launch — if it no longer matches the hash recorded when it was first created
  (disk corruption, an interrupted write, tampering), you're offered a one-click repair instead of
  patches silently building on a backup that's no longer actually clean.
- Fixed a path-traversal (Zip Slip) vulnerability in the game installer's archive extraction,
  where a maliciously-crafted zip entry could have written outside the intended install folder.
- A number of file and folder reads across the DLL manager, MPQ patch manager, and local addon
  scanner could throw on a transient failure (a locked file, an antivirus scan, a permissions
  hiccup) with nothing catching it — several of these were reachable from startup or from a
  settings auto-save with no enclosing handler, and could have crashed the whole app. All of them
  now degrade to "nothing found" and log a warning instead.
- The Log tab's entry list is now capped instead of growing unbounded for the lifetime of a long
  launcher session.

## [1.9.0] - 2026-07-08

### Added

- "Update All" button on the Addons tab, next to Add/Refresh, updating every addon currently flagged as having an available update in one go — reuses the same per-row update path, so individual "Update" buttons behave exactly as before. It's disabled (no blue accent) unless at least one addon actually has an update available.
- "Ignore updates for this addon" checkbox in the Addon Details dialog. Once checked, that addon is permanently excluded from the "update available" flag, even if a newer version shows up on GitHub — for addons you deliberately want to keep pinned to their current version.
- The MPQ Patches and Addons tabs now use the same centered, fixed-width card layout as Tweaks and Settings, so their content no longer stretches uncomfortably far apart when the launcher window is maximized. Each tab's header and toolbar row stay pinned in place while only the list below scrolls, through a dedicated scrollbar that shares its column width with the header so the two halves can't drift out of alignment as the window is resized.

### Fixed

- Mouse-wheel scrolling didn't work while hovering directly over an addon row on the Addons tab — the list's own internal (deliberately disabled) scrollbar was silently intercepting the scroll input before it could reach the tab's real scrollbar.

## [1.8.0] - 2026-07-08

### Added

- "Details" button (info icon, no background) on the left of each Addons list row. Shows the addon's own README when it was installed from GitHub, falling back to a local README file in its own folder if it wasn't, and finally to whatever the addon's `.toc` itself carries (title/notes/author/etc.) if neither README exists — for out-of-support, never-tracked, or locally-developed addons.

## [1.7.1] - 2026-07-08

### Fixed

- Addons search box: the "Search Addons" placeholder didn't reappear after clearing the search text (via backspace or the clear button) — it now tracks focus/text state directly instead of through an XAML trigger that could miss the update.

## [1.7.0] - 2026-07-08

### Added

- Search box on the Addons tab, right-aligned on the same row as Add/Refresh, filtering the addon list live by name as you type. Includes a "Search Addons" placeholder shown only while empty and unfocused, a clear ("×") button that appears once there's text to clear, and pressing Escape while focused clears focus without touching the typed text.

## [1.6.2] - 2026-07-08

### Fixed

- Removing or reinstalling an addon whose folder contained a real `.git` checkout (adopted from a manual local install) could fail silently — git marks its own pack files read-only, which a plain recursive delete can't remove. Read-only attributes are now cleared before deleting.
- Installing a GitHub-sourced addon whose default branch isn't literally named "master" could 404 once GitHub's unauthenticated API rate limit (60/hour) was used up earlier in the same session, since the branch lookup would silently fall back to a hardcoded guess. It now retries with the other common branch name ("main"/"master") before giving up, and logs rate-limiting clearly instead of burying it.
- Addons could keep showing "update available" even right after updating them, when a version-check signature was missing its confirmed commit sha (same rate-limiting cause as above) and got compared against a previously-stored full signature. An unconfirmed signature is no longer compared at all — that check cycle is just skipped instead of producing a false positive.

## [1.6.1] - 2026-07-07

### Added

- An application icon (`game.ico`), used for the launcher's own executable/taskbar/Alt+Tab, and for the installer wizard and its "Programs and Features" uninstall entry.

### Fixed

- Home tab's Readme/Changelog preview boxes were rendering at different heights despite sharing equal grid space, because of a stray margin on one of them; both now split the column exactly evenly.

## [1.6.0] - 2026-07-07

### Added

- Settings and Tweaks tabs are now centered cards with their own dark background/border, instead of their content being pinned to the left edge of a bare tab.
- Settings tab's Realmlist/Client download URL/Login delay fields now have short headers with the extra explanatory text moved into a description line below, matching every other field's header style; the login-delay header was reworded to make clear it's the auto-login delay specifically.
- "Un-ignore All" button next to "Un-ignore Selected" on the Settings tab, clearing every ignored DLL in one click instead of requiring a multi-select first.
- DLL lists (tracked and detected) now show each file's version, author, and description alongside its name, read from the DLL's own version resource where one is present.
- Repair Game Files' confirmation is now a themed dialog matching the rest of the app, instead of a plain Windows message box.

### Changed

- Tweaks tab: removed the per-slider label that just repeated the tweak's own name/header, and widened every slider to use the freed space; value boxes are center-aligned.

## [1.5.1] - 2026-07-07

### Fixed

- Add Addon dialog's Cancel/Add buttons were clipped by the bottom of its card after the dialog got its own window chrome; the dialog is taller now.

## [1.5.0] - 2026-07-07

### Added

- Every dialog (Install, Add Addon, Local Addons, Update Confirm, Markdown Preview) now uses the app's own dark window chrome instead of the OS's default title bar, with rounded outer corners matching their inner content card.
- Every dialog is locked to a fixed size and position — none of them can be dragged or resized anymore, staying exactly where they're centered on the launcher.
- The launcher visibly darkens ("fogs") behind any dialog it opens, instead of looking identical whether a dialog is open or not.
- Markdown preview dialog (opened from the Home tab's Readme/Changelog panels) now uses the same flat scrollbar as the rest of the app, hides Markdig's built-in zoom/print toolbar, and scrolls noticeably faster per mouse-wheel notch.

### Fixed

- Maximizing the launcher (or any dialog with its own window chrome) no longer overhangs the screen edge/taskbar by the invisible resize-border thickness — windows now size themselves to the monitor's actual work area when maximized.

## [1.4.1] - 2026-07-07

### Fixed

- DLLs tab: the tracked/detected lists were reduced to a sliver (or collapsed entirely when empty) after moving their buttons above the list, because the row heights weren't updated to match — the list row is the one that grows now, not the button row.

## [1.4.0] - 2026-07-07

### Added

- DLLs tab split into two side-by-side columns (tracked DLLs on the left, detected-but-untracked on the right) with a vertical divider, matching the Home tab's layout; both lists' add/remove/refresh buttons now sit above their list instead of below, matching the Addons and MPQ Patches tabs.

## [1.3.1] - 2026-07-07

### Fixed

- Nav tab labels (Home/Tweaks/DLLs/...) silently ignored their own font size and never showed the gold "selected" color, and a long checkbox label ("Remember password...") was clipped instead of wrapping — both were the same underlying cause as 1.2.1 (an app-wide implicit style overriding a control's own styling), just for `FontSize`/`Foreground` instead of `FontFamily`. The base text style is now opt-in everywhere instead of applying automatically.

## [1.3.0] - 2026-07-07

### Added

- A single consistent text hierarchy (heading/sub-heading/body/caption/micro sizes and colors) applied across every tab and dialog, instead of each screen picking its own font size and color combination.
- Tweaks tab: slider values are now editable text boxes instead of read-only labels, every value is a whole number, and Widescreen FoV is shown/edited in degrees instead of raw radians (existing saved values are migrated automatically).

## [1.2.1] - 2026-07-07

### Fixed

- Every icon-only button (toolbar actions and the window's own minimize/maximize/close) rendered as a blank "tofu" box instead of its icon, caused by an app-wide text style unintentionally overriding the icon font on any button whose glyph is plain text content.

## [1.2.0] - 2026-07-07

### Added

- Rounded corners on every text box, password box, and list box, matching the buttons and Markdown preview panels.
- Checkboxes restyled to match the app's theme (a small rounded box with a gold fill and checkmark when checked) instead of the OS default.
- A vertical divider between the Home tab's "How to use" and "Login" panels.

### Changed

- The handful of control styles (text/checkbox/text box/password box/list box/button/scrollbar) that were previously duplicated per-window are now defined once, app-wide, so every dialog picks them up automatically instead of falling back to unstyled OS defaults.

## [1.1.1] - 2026-07-07

### Fixed

- Auto-login could crash the whole launch right after DLL injection when it tried to detect that the login screen had finished loading, because opening a handle to the freshly-launched game process was denied; it now falls back cleanly to a fixed delay instead of failing.

## [1.1.0] - 2026-07-07

### Added

- Auto-login now types the account/password using direct Unicode character injection instead of translating through the current keyboard layout, so a non-English active layout can no longer type the wrong characters into the login screen (a likely cause of client-side account lockouts after repeated bad "passwords").
- Auto-login now waits for the client to actually finish loading (based on its disk I/O activity going quiet) instead of a fixed configurable delay, and keeps the game window focused the whole time.

## [1.0.0] - 2026-07-07

First official release.

### Added

- Installer packaging: an Inno Setup script wired into `dotnet publish -p:PublishProfile=win-x86`, producing a ready-to-distribute `TeronWoWLauncherSetup-x86.exe` in `bin\InstallerPackage` with no extra manual steps. x86-only, matching the app itself. The setup wizard's destination page is worded for this app's specific install model — you point it at your existing WoW folder, not a `Program Files` location.
- A small version label in the header's top-left corner (mirroring the window controls' position on the right), so the main title stays just the app name.

## [0.10.0] - 2026-07-07

### Added

- Custom window chrome: the native Windows title bar/icon/Minimize/Maximize/Close are replaced with the launcher's own — merged into the same row as the app title and navigation, so there's no empty strip above it. The three buttons have no background fill (matching the nav labels' style), just a color change on hover, with Close getting its own soft-red hover.
- The window's size, position, and normal/maximized/minimized state are now remembered across restarts. A saved position is only honored if it still falls on a currently-connected monitor, so a since-removed second monitor can't strand the window off-screen.

## [0.9.0] - 2026-07-07

### Added

- Icon-only toolbar and per-row buttons (Segoe Fluent Icons) with tooltips, replacing text labels on the common, self-explanatory actions (add/remove/refresh/move/select-all/browse/etc.). A few buttons whose action isn't obvious from an icon (Repair Game Files, Un-ignore Selected) kept their text, as did the main Play/Install/Update button and every dialog's Cancel/Confirm buttons.
- Every button now has its own custom hover/press/keyboard-focus look (a subtle lightening overlay plus a gold border) instead of the OS's default highlight, which didn't match the app's dark theme.
- The Home tab's Readme/Changelog previews now fill the available space in their column instead of using a fixed height, with no internal scrollbar — clicking either one opens it full-size in its own window for easier reading.
- Clicking the realmlist label on the Home tab briefly flashes the realmlist field on the Settings tab, so it's obvious which control to edit.

### Changed

- The MPQ Patches list now matches the DLL/Addon lists' visual style (previously it stood out with no border/background), and its Add/Refresh/Select All/Deselect All buttons moved above the list.

## [0.8.0] - 2026-07-07

### Added

- Addon names render with their in-game color codes (`|cAARRGGBB...|r`), matching how they'd appear in the client's own addon list.
- Addon versions are read from each addon's own `.toc` "## Version:" field uniformly across every source (GitHub, archive, manually-adopted) — an addon with no version in its `.toc` simply shows none, instead of a GitHub release tag being shown as if it were the addon's own version.
- Addon list rows have their own Delete and Update buttons; Update only appears when a tracked GitHub/archive addon actually has a newer version available (checked via a lightweight remote-signature comparison, no download needed).
- "Refresh" on the Addons tab now does everything at once: reloads from disk, re-reads each addon's `.toc`, silently adopts untracked local `Interface\AddOns` folders, and checks every remote-tracked addon for updates — a dialog only appears if a local folder's name collides with an already-tracked addon.
- Adding an addon moved from inline URL/file controls into its own "Add Addon" dialog.

## [0.7.0] - 2026-07-07

### Added

- Home tab split into two panels: a "How to use" panel rendering this project's README.md and CHANGELOG.md — fetched live from GitHub and rendered as real Markdown (via Markdig.Wpf) — alongside the login fields, which moved to their own panel on the right.

## [0.6.0] - 2026-07-07

### Added

- Ignoring DLLs: "Ignore Selected" on the DLLs tab's detected list hides files that aren't actually meant for injection (e.g. framework DLLs); manageable from Settings.
- MPQ Patches: "Select All"/"Deselect All" buttons.
- Modern flat scrollbar theme and a general font-size bump across the UI.

### Changed

- Auto-login/account fields and launcher-level settings now save automatically on change (debounced) instead of requiring a "Save" button; a malformed client download URL is rejected rather than persisted.

## [0.5.1] - 2026-07-07

### Fixed

- Header navigation labels weren't centered across the full header width, and their font was too small.
- The DLLs tab's two lists (tracked and detected) had uneven heights.
- The realmlist label on the Home tab was docked to the wrong side.
- The Home tab didn't load until a nav button was clicked, instead of showing on startup.

## [0.5.0] - 2026-07-07

### Added

- Play button now reflects client state — **Install** (no client found; prompts for a target folder, defaulting to the launcher's own folder), **Update** (a different remote archive is available; shows a confirmation dialog before re-downloading), or **Play** (client up to date) — replacing the separate Install/Update tab.
- Settings tab consolidating launcher-level configuration: installation directory (single source of truth, replacing the separate Home-tab and Install-tab folder fields), realmlist, client download URL, and Repair Game Files (re-downloads and reinstalls the full client).
- Header navigation: tab headers are hidden in favor of clickable labels in the title bar.
- DLL auto-detection: a "Detected in game folder" list on the DLLs tab, for adding DLLs already sitting in the game folder without a file picker.
- Addon manual-detection: finds `Interface\AddOns` folders installed outside the launcher and offers to adopt them into tracking via a review dialog.
- Login & Game moved to the first (Home) tab; "Patches" renamed to "Tweaks".

## [0.4.1] - 2026-07-07

### Fixed

- Toggling a tweak while the game was running, or two patch rebuilds overlapping, could throw an `IOException` on `WoW.exe`/a leftover temp file. Executable-patch rebuilds are now serialized, skip cleanly (with a status message) while the game process is detected running, and use a collision-proof temp filename with automatic cleanup of any stale leftovers.

## [0.4.0] - 2026-07-07

### Added

- Addon manager: install from a GitHub repository, a direct archive URL, or a local archive (`.zip`, `.rar`, `.7z`); installs into `Interface\AddOns` by `.toc`, tracked in `addons.json`, with add/remove/update.

## [0.3.0] - 2026-07-07

### Added

- Game client download/install: configurable client ZIP URL, resumable download with progress, extraction into a chosen folder, and a client version check.

## [0.2.0] - 2026-07-07

### Added

- VanillaTweaks patch table: Large Address Aware, widescreen FoV, farclip, grass distance, nameplate distance, sound channels, sound-in-background, auto-loot, camera-skip fix, and an opt-in max camera distance — the value tweaks are adjustable in the UI.
- Executable patches now apply only when the selection actually changes, instead of rebuilding `WoW.exe` on every launch.
- Custom MPQ patch tracking (`patch-A.mpq` … `patch-Z.mpq`, underscore prefix to disable), ignoring base game patches.
- Realmlist support for any private vanilla server, written to `realmlist.wtf`.

## [0.1.0] - 2026-07-06

### Added

- WPF launcher (.NET 10, built 32-bit to match the WoW 1.12.1 client) designed to live in the game folder.
- One-click Play running the full fixed-order flow: executable patches → DLL injection → launch → auto-login.
- In-process DLL injection (launch suspended, `CreateRemoteThread` + `LoadLibraryW` per `dlls.txt` entry, then resume) — no external injector.
- `dlls.txt` management (add/remove/reorder) with a change-detection cache.
- Auto-login via synthetic input, shift-aware so passwords containing symbols type correctly; password stored with Windows DPAPI.
- Executable patch pipeline using a pristine `WoW.exe` backup with rebuild-from-clean in fixed order:
  - Signature Removal (lets custom MPQ patches and edited DBC files load).
- Logging to `%LocalAppData%\TeronWoWLauncher\Logs`, crash logging to `error.log`, and a single-instance guard.
