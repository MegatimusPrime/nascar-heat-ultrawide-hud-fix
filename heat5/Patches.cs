using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace heat5;

[HarmonyPatch]
internal static class Patches
{
    private enum LayoutName
    {
        RaceDay,
        YellowFlag,
        InGame,
        LeftPanel,
        LapPopout,
        TopBarStrechyParent,
        PostRace,
        ButtonPromptStretchyParent,
        TrackLanding,
        InGameOverEverything,
    }

    private enum AspectRatioMode
    {
        _16x9,
        _16x10,
        _21x9,
    }

    private static readonly List<float> AspectRatios = new List<float> { 
        16f / 9f,
        16f / 10f,
        21f / 9f,
    };

    [HarmonyPatch(typeof(MGI.InGameScreenScaler), "apply_scale")]
    [HarmonyPrefix]
    private static void BeforeApplyScale(ref UnityEngine.Object rt)
    {
        Plugin.DebugLog($">>> BeforeApplyScale Start");
        RectTransform xf = AccessTools.Field(rt.GetType(), "xf").GetValue(rt) as RectTransform;
        Plugin.DebugLog($"Layout Name is ({xf.gameObject.name}):");

        int targetAspectIndex = Plugin.TargetAspect.Value;
        if (targetAspectIndex < 0
            || targetAspectIndex >= Enum.GetValues(typeof(AspectRatioMode)).Length)
        {
            Plugin.DebugLog($"Invalid TargetAspect value ({targetAspectIndex}). Defaulting to 16:9.");
            targetAspectIndex = 0;
        }
        float targetWidth = AspectRatios[targetAspectIndex] * Screen.height;
        float excessWidth = (Screen.width - targetWidth) / 2f;
        Plugin.DebugLog($"targetWidth = {targetWidth}, excessWidth = {excessWidth}, Screen.width = {Screen.width}, Screen.height = {Screen.height}");

        if (targetWidth >= Screen.width)
        {
            Plugin.DebugLog($"Target width is greater than or equal to screen width. No adjustment needed.");
            return;
        }

        if (Enum.IsDefined(typeof(LayoutName), xf.gameObject.name))
        {
            Vector2 orgAnchorMin = xf.GetComponent<RectTransform>().anchorMin;
            Vector2 orgAnchorMax = xf.GetComponent<RectTransform>().anchorMax;
            xf.GetComponent<RectTransform>().anchorMin = new Vector2(excessWidth / Screen.width, xf.GetComponent<RectTransform>().anchorMin.y);
            xf.GetComponent<RectTransform>().anchorMax = new Vector2(1f - excessWidth / Screen.width, xf.GetComponent<RectTransform>().anchorMax.y);
            Plugin.DebugLog($"This layout is subject to adjustment.");
            Plugin.DebugLog($"Original AnchorMin: {orgAnchorMin.ToString("G9")} => New AnchorMin: {xf.GetComponent<RectTransform>().anchorMin.ToString("G9")}", 1);
            Plugin.DebugLog($"Original AnchorMax: {orgAnchorMax.ToString("G9")} => New AnchorMax: {xf.GetComponent<RectTransform>().anchorMax.ToString("G9")}", 1);
        }

        Plugin.DebugLog($"<<<BeforeApplyScale End");
    }
}