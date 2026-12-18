# Origin and licence

This repository contains a port for **MediaPortal 1.39** (x86 and x64).

* **Original project:** https://svn.code.sf.net/p/mp-plugins/code/trunk/plugins/ShortCuter%26SkinEditor/
* **Original licence:** no licence file was found in the original repository - all rights remain with its author
* **Changes in this repository:** target framework set to .NET Framework 4.7.2,
  references switched to the MediaPortal 1.39 assemblies, references to
  assemblies that no longer exist removed (`WindowPlugins`,
  `Microsoft.DirectX*`), SVN placeholders (`$WCREV$`) replaced in
  `AssemblyInfo.cs`, build events that require an SVN/ILMerge toolchain disabled.
* **2.1.3.1:** the RawInput `RAWINPUT` structure uses `LayoutKind.Sequential`, so
  the keyboard union offset is 16 bytes on x86 and 24 bytes on x64 (2.1.3.0
  hardcoded 16 and ignored all keys on x64).

The original code is licensed as stated above; these changes are distributed under
the same licence.
