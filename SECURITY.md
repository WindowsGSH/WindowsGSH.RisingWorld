# Security policy

## Security and trust

The Rising World module executes C# and starts the Rising World dedicated server with the current user's Windows permissions. WindowsGSH cannot guarantee arbitrary third-party or modified modules. Review source, manifests, dependencies, and download origins before use.

## Download modules safely

Obtain the module from the official repository or another trusted source and install server files/plugins through legitimate vendor or Steam sources. Review plugins and external RCON tools independently.

## Protect credentials and server data

Protect RCON credentials, server properties, player data, worlds, logs, plugins, and backups. RCON is a private administration service and must not be automatically exposed; redact diagnostics.

## Report a vulnerability

Use the [private repository advisory page](https://github.com/WindowsGSH/WindowsGSH.RisingWorld/security/advisories/new). Do not publish exploits, credentials, private server data, or unredacted diagnostics.

## Include in a report

Include module/WindowsGSH/server versions, plugin or client provenance, reproduction steps, impact, and sanitized diagnostics.

## Supported versions

Security fixes target the latest module release and current WindowsGSH module API unless stated otherwise.

