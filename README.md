# Transmog - Cosmetic Equipment

A Mount & Blade II: Bannerlord mod that lets you transmogrify equipment — copy the
visual appearance of one item onto another while keeping the original stats — for
heroes, the player inventory, and whole troop types (player-faction-only or global).

Nexus: https://www.nexusmods.com/mountandblade2bannerlord/mods/1976

## Building

Built with the [Bannerlord.BUTRModule.Sdk](https://github.com/BUTR/Bannerlord.BUTRModule.Sdk).
Game reference assemblies and Harmony are pulled from NuGet (compile-only); MCM is
referenced from the local install.

```
dotnet build src/Transmog/Transmog.csproj -c Release
```

Output lands in `src/Transmog/bin/Release/` as `Transmog.v1.4.6.dll` plus the bundled
`TextCopy` runtime assemblies (clipboard import/export). Deploy the contents of
`bin/Release` to `<Module>/Transmog/bin/Win64_Shipping_Client/` and the `_Module`
folder to `<Module>/Transmog/`.

In this workspace, deploy with `scripts\bl-deploy.ps1` (handles locked DLLs while the
game is running).

## Dependencies (runtime)

- Bannerlord.Harmony
- Bannerlord.ButterLib
- Bannerlord.UIExtenderEx
- Bannerlord.MBOptionScreen (MCM)
- Native, SandBoxCore, SandBox, StoryMode, CustomBattle (official)

## Layout

```
src/Transmog/            mod source
src/Transmog/_Module/    SubModule.xml + ModuleData (bundled troop-transmog samples)
```
