using System;
using HarmonyLib;
using Il2Cpp;
using MelonLoader;

namespace MoreSFPModules
{
    // =========================================================================
    // Cross-mod compatibility with Gamareth's "Cart Item Stacker".
    //
    // Cart Item Stacker replaces the trolley stacking system and classifies SFP
    // module trays by SFPBox.sfpBoxType, which it expects to be a small module-
    // type index in [0, ModuleTypeCount). Our custom boxes deliberately carry
    // sfpBoxType == custom prefabID (>= MOD_ID_BASE) so the game can persist and
    // respawn the correct box across saves. Cart Item Stacker therefore rejects
    // our boxes ("unsupported sfpBoxType") — and with it installed the
    // TrolleyLoadingBay.InteractOnClick prefix returns false for them, so a
    // custom box cannot be placed on the trolley at all.
    //
    // Two additive, self-isolating patches restore compatibility without
    // changing any of our own design (sfpBoxType stays the custom prefabID):
    //
    //  A) NormalizeType postfix (only when Cart Item Stacker is loaded):
    //     present every recognised custom box as the vanilla QSFP+ tray type so
    //     it is accepted, slotted and rehydrated exactly like a QSFP+ tray.
    //     Every classification path in ModuleTrayLayout funnels through
    //     NormalizeType, so this single hook covers placement, routing,
    //     overflow accounting and save-load rehydration.
    //
    //  B) InsertSFPBackIntoBox swap (always applied): Cart Item Stacker's
    //     cart-wide insertion invokes SFPBox.InsertSFPBackIntoBox directly by
    //     reflection, bypassing our InteractOnClick/Hover type-swap. Wrapping
    //     the native method with the same swap lets a held custom module pass
    //     the game's "module.sfpType == box.sfpBoxType" gate on that direct
    //     path too. On the normal interact path the box is already swapped, so
    //     Begin() is a no-op and nothing changes.
    //
    // Both patches are applied manually (outside PatchAll) and guarded so a
    // failure — e.g. a future Cart Item Stacker refactor renaming an internal
    // method — only logs a warning and never disturbs our core patches.
    // =========================================================================
    internal static class CartStackerCompat
    {
        private const string ModuleTrayLayoutType = "CartItemStacker.ModuleTrayLayout";

        // Mirrors CartItemStacker.CartLayout.ModuleTypeCount — the number of
        // vanilla SFP tray categories it recognises. The vanilla QSFP+ type is
        // the highest of those and therefore always sits inside this range.
        private const int ModuleTypeCount = 4;

        internal static void Apply(HarmonyLib.Harmony harmony)
        {
            if (harmony == null)
            {
                MelonLogger.Warning("No Harmony instance — Cart Item Stacker compatibility skipped.");
                return;
            }

            PatchNativeBoxInsert(harmony);       // Patch B
            PatchCartStackerClassification(harmony); // Patch A
        }

        // ---------------------------------------------------------------------
        // Patch B — wrap the native direct-insert method with the type swap.
        // ---------------------------------------------------------------------
        private static void PatchNativeBoxInsert(HarmonyLib.Harmony harmony)
        {
            try
            {
                var target = AccessTools.Method(typeof(SFPBox), "InsertSFPBackIntoBox");
                if (target == null)
                {
                    MelonLogger.Warning("SFPBox.InsertSFPBackIntoBox not found — " +
                                        "cart-wide insertion swap skipped.");
                    return;
                }

                harmony.Patch(target,
                    prefix:  new HarmonyMethod(AccessTools.Method(typeof(CartStackerCompat), nameof(InsertPrefix))),
                    postfix: new HarmonyMethod(AccessTools.Method(typeof(CartStackerCompat), nameof(InsertPostfix))));

                MelonLogger.Msg("Patched SFPBox.InsertSFPBackIntoBox for direct-insert compatibility.");
            }
            catch (Exception ex)
            {
                MelonLogger.Warning($"Could not patch SFPBox.InsertSFPBackIntoBox: {ex.Message}");
            }
        }

        internal static void InsertPrefix(SFPBox __instance, out int __state)
            => __state = BoxInteractTypeSwap.Begin(__instance);

        internal static void InsertPostfix(SFPBox __instance, int __state)
            => BoxInteractTypeSwap.End(__instance, __state);

        // ---------------------------------------------------------------------
        // Patch A — teach Cart Item Stacker to accept our custom boxes.
        // ---------------------------------------------------------------------
        private static void PatchCartStackerClassification(HarmonyLib.Harmony harmony)
        {
            try
            {
                var trayLayout = FindType(ModuleTrayLayoutType);
                if (trayLayout == null)
                {
                    MelonLogger.Msg("Cart Item Stacker not detected — trolley-tray compatibility patch not needed.");
                    return;
                }

                var normalize = AccessTools.Method(trayLayout, "NormalizeType");
                if (normalize == null)
                {
                    MelonLogger.Warning("Cart Item Stacker found but ModuleTrayLayout.NormalizeType is missing — " +
                                        "trolley compatibility skipped (its internals may have changed).");
                    return;
                }

                harmony.Patch(normalize,
                    postfix: new HarmonyMethod(AccessTools.Method(typeof(CartStackerCompat), nameof(NormalizeTypePostfix))));

                MelonLogger.Msg("Cart Item Stacker detected — custom QSFP boxes are now trolley-stackable.");
            }
            catch (Exception ex)
            {
                MelonLogger.Warning($"Cart Item Stacker compatibility patch failed: {ex.Message}");
            }
        }

        // Runs after CartItemStacker.ModuleTrayLayout.NormalizeType. That method
        // returns -1 for any sfpBoxType outside [0, ModuleTypeCount), which
        // includes every custom box (sfpBoxType >= MOD_ID_BASE). Remap ONLY our
        // registered boxes onto the vanilla QSFP+ tray type so they share the
        // QSFP+ tray column and shared overflow; genuinely unknown boxes stay
        // rejected. Vanilla boxes already return a valid type and are skipped.
        internal static void NormalizeTypePostfix(SFPBox __0, ref int __result)
        {
            if (__result >= 0) return;
            if (__0 == null) return;
            if (!ModuleRegistry.TryGet(__0.sfpBoxType, out _)) return;

            __result = MappedTrayType();
        }

        private static int MappedTrayType()
        {
            int t = Core.BaseQsfpSfpType;
            return (t >= 0 && t < ModuleTypeCount) ? t : 0;
        }

        private static Type FindType(string fullName)
        {
            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                Type t;
                try { t = asm.GetType(fullName, false); }
                catch { t = null; }
                if (t != null) return t;
            }
            return null;
        }
    }
}
