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
        static readonly AccessTools.FieldRef<VRCSdkControlPanelWorldBuilder, bool> IsNewWorld =
            AccessTools.FieldRefAccess<VRCSdkControlPanelWorldBuilder, bool>("_isNewWorld");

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

            var settings = AutoAITagSettings.instance;
            var tags = settings.SelectedTags();
            if (tags.Length == 0) return;

            ref VRCWorld world = ref WorldData(__instance);
            var list = world.Tags ?? new List<string>();
            list.RemoveAll(t => AI_USAGE_TAGS.Contains(t));
            list.AddRange(tags);

            // No AI hides and clears the details field, exactly as the panel does. Otherwise the configured
            // text is only applied when it is not empty, so existing details are kept as they are. Newlines are
            // dropped because the panel's field is a single-line text field.
            var disclosure = tags[0] == "ai_none" ? "" : settings.DisclosureOrNull();
            if (disclosure != null) world.AiDisclosure = disclosure.Replace("\r", " ").Replace("\n", " ");

            world.Tags = list;

            // New worlds live in SessionState until they are uploaded, so mirror what we changed there too. The tags
            // have to be mirrored as a whole: the panel restores both values from SessionState on the next load.
            if (IsNewWorld(__instance))
            {
                WorldBuilderSessionState.WorldTags = string.Join("|", world.Tags);
                WorldBuilderSessionState.WorldAiDisclosure = world.AiDisclosure ?? "";
            }
        }
    }
}
