# ShortCuter

## Original project

- Original repository: https://svn.code.sf.net/p/mp-plugins/code/trunk/plugins/ShortCuter%26SkinEditor/
- Original author(s): nicsergio
- Licence: No licence file was found in the original repository; all rights remain with the author.
- This repository is an unofficial MediaPortal 1.39 port maintained by the
  Mediaportal-Plugin-Team. All credit for the original work remains with its authors.

ShortCuter navigation shortcut plugin for MediaPortal 1.39 (x86 and x64).

Ported to **MediaPortal 1.39** and built for **x86 and x64**. The plugin assembly is
AnyCPU, so the same DLL runs in both clients.

## Installation

Ready-made package: `dist/ShortCuter.mpe1` - install it from MediaPortal Configuration via
*Extensions -> File -> Install package*.

## Building

Requirements: Visual Studio Build Tools (MSBuild) and a MediaPortal 1.39
installation (`C:\Program Files\Team MediaPortal\MediaPortal` for the 64-bit
client, the x86 installation path for the 32-bit client).

```
msbuild Source/Common/My.Common.csproj /t:Rebuild /p:Configuration=Release /p:Platform=AnyCPU ^
  /p:MediaPortalInstallPath="C:\Program Files\Team MediaPortal\MediaPortal\"
```

## Status

* builds against MediaPortal 1.39 (Release) with 0 errors
* process plugin starts in the MediaPortal 1.39 x64 test client
* keyboard shortcuts fire in the MediaPortal 1.39 x64 and x86 client (the RawInput
  keyboard structure uses the native sequential layout; 2.1.3.0 only worked on x86)
* package ships only `ShortCuter.dll`; the Titan skin carries `ShortCuter.Navigator.DialogMenu.xml` and the 43 recovered ShortCuter icons
* package passes release preflight and portable client smoke test

## Skins

The package ships only the plugin payload and no `%Skin%` files. The maintained
MediaPortal 1.39 skins carry this plugin's layouts and media.

Origin and licence: see `NOTICE.md`.
