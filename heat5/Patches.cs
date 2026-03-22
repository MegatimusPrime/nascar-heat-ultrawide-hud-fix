using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using UnityEngine;

namespace heat5;

[HarmonyPatch]
internal static class Patches
{
    private enum ChildName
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
        _16x9
    }

    private static readonly List<float> AspectRatios = new List<float> { 
        16f / 9f
    };

    [HarmonyPatch(typeof(MGI.InGameScreenScaler), "apply_scale")]
    [HarmonyPrefix]
    private static void BeforeApplyScale(ref UnityEngine.Object rt)
    {
        Plugin.Log.LogDebug($"BeforeApplyScale Start");

        var targetWidth = AspectRatios[0] * Screen.height;
        var screenCenter = Screen.width / 2f;
        Plugin.Log.LogDebug($"targetWidth = {targetWidth}, screenCenter = {screenCenter}, Screen.width = {Screen.width}, Screen.height = {Screen.height}");

        RectTransform xf = AccessTools.Field(rt.GetType(), "xf").GetValue(rt) as RectTransform;
        Plugin.Log.LogDebug($"rt.xf.gameObject.name = {xf.gameObject.name}");

        if (Enum.IsDefined(typeof(ChildName), xf.gameObject.name))
        {
            AdjustChild(xf, targetWidth, screenCenter);
        }

        Plugin.Log.LogDebug($"BeforeApplyScale End");
    }

    private static void AdjustChild(Transform tr, float targetWidth, float screenCenter, int padding = 1)
    {
        string indent = new string(' ', padding * 2);
        Transform children = tr.GetComponentInChildren<Transform>();
        foreach (Transform child in children)
        {
            Vector2 orgPosition = child.position;
            if (child.position.x >  Screen.width - (targetWidth / 2f))
            {
                child.position = new Vector3(child.position.x - screenCenter + (targetWidth / 2f), child.position.y, child.position.z);
            }
            else if (child.position.x < (targetWidth / 2f))
            {
                child.position = new Vector3(child.position.x + screenCenter - (targetWidth / 2f), child.position.y, child.position.z);
            }
            Plugin.Log.LogDebug($"{indent}child.gameObject.name = {child.gameObject.name}, child.position: {child.position} => {child.position}");
            AdjustChild(child, targetWidth, screenCenter, padding + 1);
        }
    }
}