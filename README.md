# TinCanImprovements

A port of [zeobviouslyfakeacc's TinCanImprovements](https://github.com/zeobviouslyfakeacc/TinCanImprovements) updated for **The Long Dark v2.55+** and **MelonLoader v0.7.2** (net6.0 / IL2Cpp).

## Features

- **Correct tin can weight** — Empty Recycled Tin Can weighs 0.05 kg instead of the vanilla value
- **Crafting recipe** — Craft **1× Scrap Metal** from **4× Empty Recycled Tin Can** (20 min, anywhere, no tool required)
- **Proper crafting tab** — Recipe appears under the **Tools** tab in the crafting panel

## Requirements

- The Long Dark v2.55+
- [MelonLoader v0.7.2 Open-Beta](https://github.com/LavaGang/MelonLoader/releases/tag/v0.7.2)
- [ModComponent](https://github.com/dommrogers/ModComponent) (for blueprint registration)

## Installation

1. Install MelonLoader v0.7.2 into your TLD directory
2. Install ModComponent
3. Drop **`TinCanImprovements.dll`** into `Mods/`
4. Drop **`TinCanImprovements.modcomponent`** into `Mods/`

## Building from source

```powershell
cd TinCanImprovements_Dev
.\build.ps1
```

Requires .NET SDK 6+ and all DLL references present in `MelonLoader/` and `MelonLoader/Il2CppAssemblies/`.

## Credits

Original mod by [zeobviouslyfakeacc](https://github.com/zeobviouslyfakeacc/TinCanImprovements) — ported to MelonLoader 0.7.2 / net6.0.
