using System;
using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditorInternal;

namespace FinalNailStudio.InspectorHeaders
{
    [Serializable]
    public class InspectorHeadersSettings
    {
        const string k_SettingsPath = "ProjectSettings/InspectorHeadersSettings.json";

        [SerializeField] bool enabled = true;
        [SerializeField] string headerColorHex = "4D99FF26"; // light blue, ~15% alpha
        [SerializeField] FontStyle fontStyle = FontStyle.Bold;
        [SerializeField] int fontSize;

        public bool Enabled
        {
            get => enabled;
            set => enabled = value;
        }

        public Color HeaderColor
        {
            get
            {
                if (ColorUtility.TryParseHtmlString("#" + headerColorHex, out var c))
                    return c;
                return new Color(0.3f, 0.6f, 1f, 0.15f);
            }
            set => headerColorHex = ColorUtility.ToHtmlStringRGBA(value);
        }

        public FontStyle FontStyle
        {
            get => fontStyle;
            set => fontStyle = value;
        }

        public int FontSize
        {
            get => fontSize;
            set => fontSize = Mathf.Max(0, value);
        }

        static InspectorHeadersSettings s_Instance;

        public static InspectorHeadersSettings Instance
        {
            get
            {
                if (s_Instance == null)
                    s_Instance = Load();
                return s_Instance;
            }
        }

        public static event Action SettingsChanged;

        public void SaveAndNotify()
        {
            Save();
            SettingsChanged?.Invoke();
            InternalEditorUtility.RepaintAllViews();
        }

        void Save()
        {
            var json = JsonUtility.ToJson(this, true);
            File.WriteAllText(k_SettingsPath, json);
        }

        static InspectorHeadersSettings Load()
        {
            if (File.Exists(k_SettingsPath))
            {
                try
                {
                    var json = File.ReadAllText(k_SettingsPath);
                    var settings = JsonUtility.FromJson<InspectorHeadersSettings>(json);
                    if (settings != null) return settings;
                }
                catch (Exception e)
                {
                    Debug.LogWarning($"[InspectorHeaders] Failed to load settings: {e.Message}");
                }
            }
            return new InspectorHeadersSettings();
        }
    }
}
