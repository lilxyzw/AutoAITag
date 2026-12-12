using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace AutoAITag
{
    [FilePath("AutoAITag/Settings.asset", FilePathAttribute.Location.PreferencesFolder)]
    public class AutoAITagSettings : ScriptableSingleton<AutoAITagSettings>
    {
        // The AI Usage Details field is limited to 512 characters by the SDK
        public const int MAX_DISCLOSURE_LENGTH = 512;

        public bool ai_assets = true;
        public bool ai_code = true;
        public bool ai_other = true;
        public bool ai_none;

        // Optional free-form text for the AI Usage Details field, empty means "leave it alone"
        public string disclosure = "";

        // No AI is exclusive with the other tags
        public string[] SelectedTags()
        {
            if (ai_none) return new[] { "ai_none" };
            var tags = new List<string>();
            if (ai_assets) tags.Add("ai_assets");
            if (ai_code) tags.Add("ai_code");
            if (ai_other) tags.Add("ai_other");
            return tags.ToArray();
        }

        // Trimmed to the SDK limit, null when there is nothing to apply
        public string DisclosureOrNull()
        {
            var text = (disclosure ?? "").Trim();
            if (text.Length == 0) return null;
            return text.Length > MAX_DISCLOSURE_LENGTH ? text.Substring(0, MAX_DISCLOSURE_LENGTH) : text;
        }

        void SaveSettings() => Save(true);

        [SettingsProvider]
        static SettingsProvider Provider() => new SettingsProvider("Preferences/Auto AI Tag", SettingsScope.User)
        {
            label = "Auto AI Tag",
            guiHandler = _ =>
            {
                var s = instance;
                EditorGUI.BeginChangeCheck();
                s.ai_assets = EditorGUILayout.ToggleLeft("AI Assets", s.ai_assets);
                s.ai_code = EditorGUILayout.ToggleLeft("AI Code", s.ai_code);
                s.ai_other = EditorGUILayout.ToggleLeft("Other AI", s.ai_other);
                s.ai_none = EditorGUILayout.ToggleLeft("No AI", s.ai_none);

                EditorGUILayout.LabelField("AI Usage Details");
                // The panel hides and clears the details field when No AI is selected, so there is nothing to fill in.
                // A disabled TextArea swallows its own text in IMGUI, so instead edits made while No AI is ticked are
                // simply discarded and the stored value is shown as it is.
                var disclosureBefore = s.disclosure;
                s.disclosure = EditorGUILayout.TextArea(disclosureBefore, GUILayout.MinHeight(45f));
                if (s.ai_none) s.disclosure = disclosureBefore;

                var length = (s.disclosure ?? "").Trim().Length;
                var style = new GUIStyle(EditorStyles.miniLabel) { alignment = TextAnchor.UpperRight };
                if (length > MAX_DISCLOSURE_LENGTH) style.normal.textColor = new Color(0.9f, 0.35f, 0.35f);
                EditorGUILayout.LabelField($"{length} / {MAX_DISCLOSURE_LENGTH}", style);

                if (EditorGUI.EndChangeCheck()) s.SaveSettings();
            }
        };
    }
}
