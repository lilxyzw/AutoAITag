using System.Collections.Generic;
using UnityEditor;

namespace AutoAITag
{
    [FilePath("AutoAITag/Settings.asset", FilePathAttribute.Location.PreferencesFolder)]
    public class AutoAITagSettings : ScriptableSingleton<AutoAITagSettings>
    {
        public bool ai_assets = true;
        public bool ai_code = true;
        public bool ai_other = true;
        public bool ai_none;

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
                if (EditorGUI.EndChangeCheck()) s.SaveSettings();
            }
        };
    }
}
