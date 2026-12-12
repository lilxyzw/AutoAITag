using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using UnityEditor;
using VRC.SDKBase.Editor.Api;
using VRC.SDK3.Editor;

namespace AutoAITag
{
    [HarmonyPatch]
    [InitializeOnLoad]
    static class AutoAITagApplier
    {
        static readonly string[] AI_USAGE_TAGS = { "ai_none", "ai_assets", "ai_code", "ai_other" };
        static readonly AccessTools.FieldRef<VRCSdkControlPanelWorldBuilder, VRCWorld> WorldData =
            AccessTools.FieldRefAccess<VRCSdkControlPanelWorldBuilder, VRCWorld>("_worldData");

        static bool loading;

        static AutoAITagApplier() => new Harmony("autoaitag").PatchAll(Assembly.GetExecutingAssembly());

        [HarmonyPatch(typeof(VRCSdkControlPanelWorldBuilder), "CreateContentInfoGUI")]
        static void Prefix() => loading = true;

        // Apply the configured tags once, right after the world data has loaded
        [HarmonyPatch(typeof(VRCSdkControlPanelWorldBuilder), "RefreshAiUsageFields")]
        static void Prefix(VRCSdkControlPanelWorldBuilder __instance)
        {
            if (!loading) return;
            loading = false;

            var tags = AutoAITagSettings.instance.SelectedTags();
            if (tags.Length == 0) return;

            ref VRCWorld world = ref WorldData(__instance);
            var list = world.Tags ?? new List<string>();
            list.RemoveAll(t => AI_USAGE_TAGS.Contains(t));
            list.AddRange(tags);
            if (tags[0] == "ai_none") world.AiDisclosure = "";
            world.Tags = list;
        }
    }
}
