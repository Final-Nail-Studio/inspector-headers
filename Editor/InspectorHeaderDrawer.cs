using UnityEngine;
using UnityEditor;
using UnityEditorInternal;

namespace FinalNailStudio.InspectorHeaders
{
    [InitializeOnLoad]
    static class InspectorHeaderDrawer
    {
        static FontStyle s_OriginalFontStyle;
        static int s_OriginalFontSize;
        static FontStyle s_OriginalTextFontStyle;
        static int s_OriginalTextFontSize;
        static Texture2D s_OriginalNormalBg;
        static Texture2D s_OriginalOnNormalBg;
        static RectOffset s_OriginalBorder;
        static bool s_OriginalsCaptured;

        static Texture2D s_TintedNormalBg;
        static Texture2D s_TintedOnNormalBg;
        static Color s_LastColor;
        static bool s_TexturesDirty = true;

        static InspectorHeaderDrawer()
        {
            Editor.finishedDefaultHeaderGUI -= OnFinishedHeaderGUI;
            Editor.finishedDefaultHeaderGUI += OnFinishedHeaderGUI;

            InspectorHeadersSettings.SettingsChanged -= OnSettingsChanged;
            InspectorHeadersSettings.SettingsChanged += OnSettingsChanged;
        }

        static void OnSettingsChanged()
        {
            s_TexturesDirty = true;
        }

        static void CaptureOriginals(GUIStyle titleStyle, GUIStyle textStyle)
        {
            if (s_OriginalsCaptured) return;
            s_OriginalFontStyle = titleStyle.fontStyle;
            s_OriginalFontSize = titleStyle.fontSize;
            s_OriginalNormalBg = titleStyle.normal.background;
            s_OriginalOnNormalBg = titleStyle.onNormal.background;
            s_OriginalBorder = new RectOffset(
                titleStyle.border.left, titleStyle.border.right,
                titleStyle.border.top, titleStyle.border.bottom);
            if (textStyle != null)
            {
                s_OriginalTextFontStyle = textStyle.fontStyle;
                s_OriginalTextFontSize = textStyle.fontSize;
            }
            s_OriginalsCaptured = true;
        }

        static void OnFinishedHeaderGUI(Editor editor)
        {
            // Draw collapse/expand toolbar after the GameObject header
            // (appears between GO header and Transform).
            if (editor.target is GameObject)
                DrawComponentToolbar();

            var titleStyle = GUI.skin.FindStyle("IN Title");
            var textStyle = GUI.skin.FindStyle("IN TitleText");
            if (titleStyle == null) return;

            CaptureOriginals(titleStyle, textStyle);

            var settings = InspectorHeadersSettings.Instance;

            if (!settings.Enabled)
            {
                RestoreOriginals(titleStyle, textStyle);
                return;
            }

            // Rebuild tinted textures if color changed
            var color = settings.HeaderColor;
            if (s_TexturesDirty || color != s_LastColor)
            {
                RebuildTintedTextures(color);
                s_LastColor = color;
                s_TexturesDirty = false;
            }

            // Apply font to both the title container and the text style
            ApplyFont(titleStyle, settings, s_OriginalFontStyle, s_OriginalFontSize);
            if (textStyle != null)
                ApplyFont(textStyle, settings, s_OriginalTextFontStyle, s_OriginalTextFontSize);

            // Apply tinted backgrounds with 9-slice border so the 1px
            // outline stays 1px on screen regardless of stretch.
            if (color.a > 0f && s_TintedNormalBg != null)
            {
                titleStyle.normal.background = s_TintedNormalBg;
                titleStyle.onNormal.background = s_TintedOnNormalBg;
                titleStyle.border = new RectOffset(1, 1, 1, 1);
            }
            else
            {
                titleStyle.normal.background = s_OriginalNormalBg;
                titleStyle.onNormal.background = s_OriginalOnNormalBg;
                titleStyle.border = s_OriginalBorder;
            }
        }

        static void ApplyFont(GUIStyle style, InspectorHeadersSettings settings,
            FontStyle origStyle, int origSize)
        {
            style.fontStyle = settings.FontStyle;
            style.fontSize = settings.FontSize > 0 ? settings.FontSize : origSize;
        }

        static void RestoreOriginals(GUIStyle titleStyle, GUIStyle textStyle)
        {
            titleStyle.fontStyle = s_OriginalFontStyle;
            titleStyle.fontSize = s_OriginalFontSize;
            titleStyle.normal.background = s_OriginalNormalBg;
            titleStyle.onNormal.background = s_OriginalOnNormalBg;
            titleStyle.border = s_OriginalBorder;
            if (textStyle != null)
            {
                textStyle.fontStyle = s_OriginalTextFontStyle;
                textStyle.fontSize = s_OriginalTextFontSize;
            }
        }

        static void RebuildTintedTextures(Color tint)
        {
            if (s_TintedNormalBg != null) Object.DestroyImmediate(s_TintedNormalBg);
            if (s_TintedOnNormalBg != null) Object.DestroyImmediate(s_TintedOnNormalBg);

            s_TintedNormalBg = CreateTintedCopy(s_OriginalNormalBg, tint);
            s_TintedOnNormalBg = CreateTintedCopy(s_OriginalOnNormalBg, tint);
        }

        static Texture2D CreateTintedCopy(Texture2D original, Color tint)
        {
            // Ensure minimum 4x4 so the 1px border leaves a visible interior.
            int w = original != null ? Mathf.Max(original.width, 4) : 4;
            int h = original != null ? Mathf.Max(original.height, 4) : 4;

            // Blit original to a RenderTexture so we can read its pixels
            // (built-in skin textures are not CPU-readable).
            var rt = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGB32);
            var prevRT = RenderTexture.active;

            if (original != null)
                Graphics.Blit(original, rt);
            else
            {
                RenderTexture.active = rt;
                GL.Clear(true, true, new Color(0.22f, 0.22f, 0.22f, 1f));
            }

            RenderTexture.active = rt;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false)
            {
                hideFlags = HideFlags.HideAndDontSave,
                filterMode = original != null ? original.filterMode : FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };
            tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);

            RenderTexture.active = prevRT;
            RenderTexture.ReleaseTemporary(rt);

            // Alpha-composite the tint over interior pixels (inset by 1px),
            // and draw a darker border on the outer edge.
            float a = tint.a;
            Color border = new Color(tint.r * 0.4f, tint.g * 0.4f, tint.b * 0.4f, Mathf.Max(a, 0.5f));
            var pixels = tex.GetPixels();

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    int idx = y * w + x;
                    bool isEdge = x == 0 || x == w - 1 || y == 0 || y == h - 1;

                    if (isEdge)
                    {
                        pixels[idx] = border;
                    }
                    else
                    {
                        Color src = pixels[idx];
                        pixels[idx] = new Color(
                            src.r * (1f - a) + tint.r * a,
                            src.g * (1f - a) + tint.g * a,
                            src.b * (1f - a) + tint.b * a,
                            src.a
                        );
                    }
                }
            }

            tex.SetPixels(pixels);
            tex.Apply(false, true);
            return tex;
        }

        static void DrawComponentToolbar()
        {
            bool allExpanded = AreAllComponentsExpanded();
            var icon = EditorGUIUtility.IconContent(allExpanded ? "IN foldout on" : "IN foldout");
            var tooltip = new GUIContent(icon.image, allExpanded ? "Collapse All" : "Expand All");

            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
            GUILayout.FlexibleSpace();

            if (GUILayout.Button(tooltip, GUIStyle.none, GUILayout.Width(24)))
                EditorApplication.delayCall += () => SetAllComponentsVisible(!allExpanded);

            EditorGUILayout.EndHorizontal();
        }

        static bool AreAllComponentsExpanded()
        {
            var go = Selection.activeGameObject;
            if (go == null) return true;

            foreach (var comp in go.GetComponents<Component>())
            {
                if (comp != null && !InternalEditorUtility.GetIsInspectorExpanded(comp))
                    return false;
            }
            return true;
        }

        static void SetAllComponentsVisible(bool visible)
        {
            var go = Selection.activeGameObject;
            if (go == null) return;

            foreach (var comp in go.GetComponents<Component>())
            {
                if (comp != null)
                    InternalEditorUtility.SetIsInspectorExpanded(comp, visible);
            }

            // Get the tracker via reflection from the focused InspectorWindow
            var inspectorType = System.Type.GetType("UnityEditor.InspectorWindow,UnityEditor");
            if (inspectorType != null)
            {
                var window = EditorWindow.GetWindow(inspectorType);
                if (window != null)
                {
                    var trackerProp = inspectorType.GetProperty("tracker",
                        System.Reflection.BindingFlags.Instance |
                        System.Reflection.BindingFlags.NonPublic |
                        System.Reflection.BindingFlags.Public);

                    if (trackerProp != null)
                    {
                        var tracker = trackerProp.GetValue(window) as ActiveEditorTracker;
                        if (tracker != null)
                        {
                            for (int i = 0; i < tracker.activeEditors.Length; i++)
                            {
                                if (tracker.activeEditors[i].target is GameObject)
                                    continue;
                                tracker.SetVisible(i, visible ? 1 : 0);
                            }
                            tracker.ForceRebuild();
                        }
                    }

                    window.Repaint();
                }
            }
        }
    }
}
