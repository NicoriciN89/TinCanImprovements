using HarmonyLib;
using MelonLoader;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Il2Cpp;
using Il2CppTLD.Gear;
using Il2CppTLD.IntBackedUnit;
using System;

namespace TinCanImprovements;

// =============================================================================
// Patch 1: BlueprintManager.LoadAllUserBlueprints
//   Вызывается один раз при старте после загрузки всех чертежей.
//   → Исправляем вес жестяной банки (GearItemData.m_BaseWeight)
//   Рецепт 4 банки → металлолом теперь в TinCanImprovements.modcomponent
// =============================================================================
[HarmonyPatch(typeof(BlueprintManager),
              nameof(BlueprintManager.LoadAllUserBlueprints))]
internal static class Patch_BlueprintManager_Load
{
    private static bool s_Applied = false;

    static void Postfix(BlueprintManager __instance)
    {
        if (s_Applied) return;
        s_Applied = true;

        try   { TinCanPatches.FixTinCanWeight(); }
        catch (Exception e) { Core.Logger?.Error($"[TinCan] FixTinCanWeight: {e}"); }
    }
}

// =============================================================================
// Patch 2: Panel_Crafting.ItemPassesFilter  (опциональный)
//   Принудительно показывает рецепт металлолома во вкладке «Инструменты».
//   Если Panel_Crafting или сигнатура метода изменились в новой версии игры —
//   MelonLoader залогирует ошибку патча, но не сломает игру.
// =============================================================================
[HarmonyPatch(typeof(Panel_Crafting), "ItemPassesFilter")]
internal static class Patch_Panel_Crafting_Filter
{
    static void Postfix(Panel_Crafting __instance, ref bool __result, BlueprintData bpi)
    {
        if (bpi?.m_CraftedResultGear?.name == Core.SCRAP_METAL_NAME
            && __instance.m_CurrentCategory == Panel_Crafting.Category.Tools)
        {
            __result = true;
        }
    }
}

// =============================================================================
// Patch 3: BlueprintDisplayItem.Setup — POSTFIX
//   Загружает текстуру иконки через Addressables и устанавливает её на m_Icon.
//   Срабатывает только для нашего рецепта (металлолом из 4 банок).
//   Результат кэшируется — Addressables вызывается лишь один раз.
// =============================================================================
[HarmonyPatch(typeof(BlueprintDisplayItem), "Setup")]
internal static class Patch_BlueprintDisplayItem_Setup
{
    private static Texture2D s_CachedIcon = null;
    private static bool s_LoadAttempted = false;

    static void Postfix(BlueprintDisplayItem __instance, BlueprintData bpi)
    {
        if (bpi?.m_CraftedResultGear?.name != Core.SCRAP_METAL_NAME) return;

        // Убеждаемся что это именно наш рецепт (из банок)
        try
        {
            if (bpi.m_RequiredGear == null || bpi.m_RequiredGear.Length == 0) return;
            if (bpi.m_RequiredGear[0]?.m_Item?.name != Core.TIN_CAN_NAME) return;
        }
        catch { return; }

        if (__instance.m_Icon == null) return;

        // Загружаем иконку один раз через Addressables
        if (!s_LoadAttempted)
        {
            s_LoadAttempted = true;
            s_CachedIcon = TryLoadTexture("ico_GearItem__ScrapMetal")
                        ?? TryLoadTexture("ico_GearItem__RecycledCan");
            if (s_CachedIcon != null)
                Core.Logger?.Msg($"[TinCan] Иконка загружена: {s_CachedIcon.name}");
            else
                Core.Logger?.Warning("[TinCan] Иконка не найдена через Addressables");
        }

        if (s_CachedIcon != null)
        {
            __instance.m_Icon.mainTexture = s_CachedIcon;
            __instance.m_Icon.MarkAsChanged();
        }
    }

    private static Texture2D TryLoadTexture(string key)
    {
        try
        {
            var loadMethod = typeof(Addressables)
                .GetMethods()
                .FirstOrDefault(m => m.Name == "LoadAssetAsync" && m.IsGenericMethod);
            if (loadMethod == null) return null;

            var genericLoad = loadMethod.MakeGenericMethod(typeof(Texture2D));
            var ilPtr = Il2CppInterop.Runtime.IL2CPP.ManagedStringToIl2Cpp(key);
            var ilKey = new Il2CppSystem.Object(ilPtr);
            var handle = genericLoad.Invoke(null, new object[] { ilKey });
            if (handle == null) return null;

            var waitMethod = handle.GetType().GetMethod("WaitForCompletion");
            return waitMethod?.Invoke(handle, null) as Texture2D;
        }
        catch (Exception e)
        {
            Core.Logger?.Warning($"[TinCan] TryLoadTexture({key}): {e.Message}");
            return null;
        }
    }
}

// =============================================================================
// Логика (не патчи напрямую)
// =============================================================================
internal static class TinCanPatches
{
    // ── 1. Исправление веса жестяной банки ───────────────────────────────────
    internal static void FixTinCanWeight()
    {
        var can = FindGearItem(Core.TIN_CAN_NAME);
        if (can == null)
        {
            Core.Logger?.Warning($"[TinCan] Не найден {Core.TIN_CAN_NAME} — вес не исправлен.");
            return;
        }

        if (can.m_GearItemData != null)
        {
            can.m_GearItemData.m_BaseWeight = ItemWeight.FromKilograms(Core.TIN_CAN_WEIGHT_KG);
            Core.Logger?.Msg($"[TinCan] {Core.TIN_CAN_NAME}: вес → {Core.TIN_CAN_WEIGHT_KG} кг");
        }
        else
        {
            Core.Logger?.Warning($"[TinCan] {Core.TIN_CAN_NAME}.m_GearItemData == null — вес не изменён.");
        }
    }

    // ── Вспомогательный поиск GearItem по имени ──────────────────────────────
    internal static GearItem FindGearItem(string gearId)
    {
        foreach (var gi in Resources.FindObjectsOfTypeAll<GearItem>())
        {
            if (gi != null && gi.name == gearId)
                return gi;
        }

        var bm = UnityEngine.Object.FindObjectOfType<BlueprintManager>();
        if (bm?.m_AllBlueprints != null)
        {
            foreach (var bp in bm.m_AllBlueprints)
            {
                if (bp == null) continue;
                if (bp.m_CraftedResultGear?.name == gearId)
                    return bp.m_CraftedResultGear;
                if (bp.m_RequiredGear != null)
                {
                    foreach (var req in bp.m_RequiredGear)
                    {
                        if (req?.m_Item?.name == gearId)
                            return req.m_Item;
                    }
                }
            }
        }

        Core.Logger?.Warning($"[TinCan] FindGearItem: '{gearId}' не найден.");
        return null;
    }
}
