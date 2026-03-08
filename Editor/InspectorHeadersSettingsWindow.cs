using UnityEngine;
using UnityEditor;

namespace FinalNailStudio.InspectorHeaders
{
    public class InspectorHeadersSettingsWindow : EditorWindow
    {
        [MenuItem("Tools/Inspector Headers/Settings")]
        public static void ShowWindow()
        {
            var window = GetWindow<InspectorHeadersSettingsWindow>("Inspector Headers");
            window.minSize = new Vector2(320, 200);
        }

        void OnEnable()
        {
            InspectorHeadersSettings.SettingsChanged += Repaint;
        }

        void OnDisable()
        {
            InspectorHeadersSettings.SettingsChanged -= Repaint;
        }

        void OnGUI()
        {
            var settings = InspectorHeadersSettings.Instance;

            EditorGUILayout.Space(6);
            EditorGUILayout.LabelField("Inspector Headers", EditorStyles.boldLabel);
            EditorGUILayout.Space(4);

            EditorGUI.BeginChangeCheck();

            bool enabled = EditorGUILayout.Toggle("Enabled", settings.Enabled);
            EditorGUILayout.Space(4);

            EditorGUI.BeginDisabledGroup(!enabled);

            Color headerColor = EditorGUILayout.ColorField(
                new GUIContent("Header Tint"),
                settings.HeaderColor, true, true, false);

            FontStyle fontStyle = (FontStyle)EditorGUILayout.EnumPopup("Font Style", settings.FontStyle);

            int fontSize = EditorGUILayout.IntField(
                new GUIContent("Font Size", "0 = use Unity's default"),
                settings.FontSize);

            EditorGUI.EndDisabledGroup();

            if (EditorGUI.EndChangeCheck())
            {
                settings.Enabled = enabled;
                settings.HeaderColor = headerColor;
                settings.FontStyle = fontStyle;
                settings.FontSize = fontSize;
                settings.SaveAndNotify();
            }
        }
    }
}
