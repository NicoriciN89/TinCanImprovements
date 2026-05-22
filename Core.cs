using MelonLoader;

// ─── Метаданные мода ─────────────────────────────────────────────────────────
[assembly: MelonInfo(typeof(TinCanImprovements.Core),
    "TinCanImprovements", "2.0.0",
    "zeobviouslyfakeacc (port: MelonLoader 0.6+)",
    "https://github.com/zeobviouslyfakeacc/TinCanImprovements")]
[assembly: MelonGame("Hinterland", "TheLongDark")]
[assembly: MelonColor(255, 180, 120, 60)]

namespace TinCanImprovements;

/// <summary>
/// TinCanImprovements v2.0.0 — порт с MelonLoader v0.2.3 на v0.6+ / net6.0
///
/// Изменения по сравнению с оригиналом (TLD 1.78 / MelonLoader 0.2.3):
///   • Harmony    → HarmonyLib
///   • OnApplicationStart → OnInitializeMelon
///   • BlueprintItem (старый AddComponent) → BlueprintData (ScriptableObject, BlueprintManager)
///   • UnhollowerBaseLib → Il2CppInterop.Runtime
///   • .NET 4.7.2 → net6.0
///   • Встроенный ассет-бандл с иконкой убран — игра сама отображает
///     стандартную иконку металлолома через BlueprintData
/// </summary>
public class Core : MelonMod
{
    // ── Константы, доступные из Patches ──────────────────────────────────────
    internal const float  TIN_CAN_WEIGHT_KG = 0.05f;   // реальный вес пустой банки
    internal const string TIN_CAN_NAME      = "GEAR_RecycledCan";
    internal const string SCRAP_METAL_NAME  = "GEAR_ScrapMetal";

    internal static MelonLogger.Instance Logger = null;

    public override void OnInitializeMelon()
    {
        Logger = LoggerInstance;
        Logger.Msg("TinCanImprovements v2.0.0 загружен.");
        Logger.Msg("  • Вес жестяной банки: 0,05 кг");
        Logger.Msg("  • Рецепт крафта: 4 банки → 1 металлолом (20 мин, где угодно)");
    }

    public override void OnDeinitializeMelon()
    {
        Logger?.Msg("TinCanImprovements выгружен.");
    }
}
