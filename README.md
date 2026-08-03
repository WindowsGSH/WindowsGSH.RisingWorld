# Rising World Dedicated Server

[![WindowsGSH](.github/assets/windowsgsh-badge.svg)](https://windowsgsh.com)
[![Status](https://img.shields.io/badge/status-needs_live_test-F59E0B)](#status)
[![Module version](https://img.shields.io/badge/dynamic/json?url=https%3A%2F%2Fraw.githubusercontent.com%2FWindowsGSH%2FWindowsGSH.RisingWorld%2Fmain%2FRisingWorld.mod%2Fmodule.json&query=%24.version&prefix=v&label=module&color=0F766E)](RisingWorld.mod/module.json)
[![Requires WindowsGSH](https://img.shields.io/badge/dynamic/json?url=https%3A%2F%2Fraw.githubusercontent.com%2FWindowsGSH%2FWindowsGSH.RisingWorld%2Fmain%2FRisingWorld.mod%2Fmodule.json%3Fbadge%3Dminimum&query=%24.minimumWindowsGshVersion&prefix=v&label=requires%20WindowsGSH&color=2563EB)](RisingWorld.mod/module.json)
[![Licence](https://img.shields.io/badge/licence-MIT-64748B)](LICENSE.md)

This module installs, configures, starts, stops, monitors, imports, and backs up the current Rising World dedicated server.

## Status

**NEEDS LIVE TEST.** The current Unity executable, normal Steam branch, property-file contract, network surface, and import layouts are implemented from the developer's current guide. A fresh install and remote join still need live verification.

## Installation

WindowsGSH anonymously installs Steam app `339010` and launches `RisingWorldServer.exe`. The current server no longer requires Java and no longer needs SteamCMD's former `unity` beta selection. Import `RisingWorld.mod`, add a server, install, configure, and start it.

### Import an existing server

Import accepts either a direct Rising World installation or a WindowsGSM root containing `serverfiles`. Preview verifies `RisingWorldServer.exe`, reads supported values from `server.properties`, and warns when no `Worlds` directory is present. Copy and Adopt remain explicit host choices; preview does not modify the source.

## Configuration

WindowsGSH safely updates only its supported keys in root `server.properties`, preserving vendor comments and unrelated settings. Managed settings cover name/password, administrator UIDs, bind IP, game port, world, game mode, player limit, and optional vendor RCON. Additional arguments are appended as trusted raw text and can override property values.

For a home server behind a router, leave Bind IP blank. Game mode `0` is Survival and `1` is Creative; it applies when a new world is created.

## Networking

| Purpose | Port | Protocol | Exposure |
| --- | ---: | --- | --- |
| Game | `4255` by default | TCP and UDP | Required for direct joins; eligible for opt-in UPnP. |
| HTTP/JSON query and server list | game port minus 1 (`4254`) | TCP | Required for public listing; eligible for opt-in UPnP. |
| Vendor RCON | `4253` by default | TCP | Optional, disabled by default, and not opened automatically. |

The query endpoint is Rising World's HTTP/JSON protocol, not Steam A2S. WindowsGSH therefore reports process-based status until a dedicated query implementation exists.

## Query, console, and administration

The embedded process console is supported. Rising World also supplies its own optional RCON service/tool, but WindowsGSH does not claim protocol compatibility and does not send commands through its RCON box. If external RCON is enabled, use a strong unique password of at least six characters and forward its port manually only when necessary.

## Files and backups

| Purpose | Path |
| --- | --- |
| Executable | `RisingWorldServer.exe` |
| Configuration | `server.properties` |
| Worlds | `Worlds` |
| Permissions | `Permissions` |
| Plugins | `Plugins` |
| Logs | `Logs` |

WindowsGSH backup targets include worlds, configuration, permissions, and plugins. The game developer recommends restarting the server at least every 24 hours.

## Known limitations

- Fresh install, remote direct join, public listing, graceful stop, and backup restore still require live testing.
- Player counts are not available until WindowsGSH supports Rising World's HTTP/JSON query.
- The optional vendor RCON protocol is not available through WindowsGSH's RCON command box.

## Beta verification checklist

- [ ] Fresh-install Steam app `339010`; confirm root `RisingWorldServer.exe` and generated `server.properties`.
- [ ] Confirm TCP+UDP game connectivity and TCP query/listing on game port minus one, including opt-in UPnP.
- [ ] Test direct and WindowsGSM imports using Copy and Adopt with an existing world.
- [ ] Test configuration preservation, Survival/Creative world creation, password, admins, player limit, console, graceful Stop, crash detection, reattachment, update, Verify Files, backup, and restore.
- [ ] If RCON is tested, use the vendor client and verify its optional TCP port without treating it as WindowsGSH-compatible RCON.

## Support

Report issues at <https://github.com/WindowsGSH/WindowsGSH.RisingWorld> with versions and redacted diagnostics.

## Support development

If you like the work I do and would like to support continued WindowsGSH and module development, you can contribute here:

- [Ko-fi](https://ko-fi.com/shenniko)
- [PayPal](https://paypal.me/shenniko)

## Trust and source

Modules run with WindowsGSH's permissions. Review the manifest, C# source, [SECURITY.md](SECURITY.md), and [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md). The implementation follows Rising World's current [developer-maintained dedicated-server guide](https://forum.rising-world.net/thread/11490-dedicated-server-setup-new-version/).
