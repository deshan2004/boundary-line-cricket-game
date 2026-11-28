using UnityEngine;

namespace MobileRacing.UI
{
    /// <summary>
    /// Shared procedural dark-glass sports broadcast UI theme ("BOUNDARY LIVE" aesthetic):
    /// - Provides crisp 9-slice rounded card GUIStyles (no corner stretching)
    /// - Provides 1280x720 virtual resolution scaling so UI fits any Unity Game View or mobile screen cleanly
    /// </summary>
    public static class CricketUITheme
    {
        public const float VirtualWidth = 1280f;
        public const float VirtualHeight = 720f;

        public static readonly Color BgDark = new Color(0.04f, 0.07f, 0.08f, 0.94f);
        public static readonly Color BgCard = new Color(0.07f, 0.11f, 0.12f, 0.92f);
        public static readonly Color BgSubtle = new Color(0.12f, 0.17f, 0.18f, 0.90f);
        public static readonly Color BorderMuted = new Color(1f, 1f, 1f, 0.16f);
        public static readonly Color AccentLime = new Color(0.60f, 0.94f, 0.22f, 1f);
        public static readonly Color AccentAmber = new Color(0.95f, 0.66f, 0.18f, 1f);
        public static readonly Color AccentRed = new Color(0.90f, 0.22f, 0.22f, 1f);
        public static readonly Color TextMuted = new Color(0.64f, 0.71f, 0.72f, 1f);

        private static Texture2D texSolid;
        private static Texture2D texCardDark;
        private static Texture2D texCardLime;
        private static Texture2D texPillLime;
        private static Texture2D texCircle;

        private static GUIStyle styleCardDark;
        private static GUIStyle styleCardLime;
        private static GUIStyle stylePillLime;

        private static Matrix4x4 savedMatrix;

        public static void BeginScaledUI(out float vw, out float vh)
        {
            savedMatrix = GUI.matrix;
            float scaleX = Screen.width / VirtualWidth;
            float scaleY = Screen.height / VirtualHeight;
            float scale = Mathf.Min(scaleX, scaleY);
            vw = Screen.width / scale;
            vh = Screen.height / scale;
            GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(scale, scale, 1f));
        }

        public static void EndScaledUI()
        {
            GUI.matrix = savedMatrix;
        }

        public static Texture2D SolidTex
        {
            get
            {
                if (texSolid == null)
                {
                    texSolid = new Texture2D(1, 1);
                    texSolid.SetPixel(0, 0, Color.white);
                    texSolid.Apply();
                }
                return texSolid;
            }
        }

        public static Texture2D CircleTex
        {
            get
            {
                if (texCircle == null)
                    texCircle = CreateCircleTex(64, Color.white);
                return texCircle;
            }
        }

        public static Texture2D PillLimeTex
        {
            get
            {
                if (texPillLime == null)
                    texPillLime = CreateRoundedRect(48, 48, 12, AccentLime, AccentLime, 0f);
                return texPillLime;
            }
        }

        private static void EnsureCardStyles()
        {
            if (texCardDark == null)
                texCardDark = CreateRoundedRect(64, 64, 14, BgCard, BorderMuted, 2f);
            if (texCardLime == null)
                texCardLime = CreateRoundedRect(64, 64, 14, new Color(0.09f, 0.16f, 0.10f, 0.96f), AccentLime, 2.5f);
            if (texPillLime == null)
                texPillLime = CreateRoundedRect(48, 48, 12, AccentLime, AccentLime, 0f);

            if (styleCardDark == null)
            {
                styleCardDark = new GUIStyle();
                styleCardDark.normal.background = texCardDark;
                styleCardDark.border = new RectOffset(16, 16, 16, 16);
            }
            if (styleCardLime == null)
            {
                styleCardLime = new GUIStyle();
                styleCardLime.normal.background = texCardLime;
                styleCardLime.border = new RectOffset(16, 16, 16, 16);
            }
            if (stylePillLime == null)
            {
                stylePillLime = new GUIStyle();
                stylePillLime.normal.background = texPillLime;
                stylePillLime.border = new RectOffset(14, 14, 14, 14);
            }
        }

        public static void DrawCard(Rect rect, bool highlighted = false)
        {
            EnsureCardStyles();
            GUI.Box(rect, GUIContent.none, highlighted ? styleCardLime : styleCardDark);
        }

        public static void DrawLimePill(Rect rect)
        {
            EnsureCardStyles();
            GUI.Box(rect, GUIContent.none, stylePillLime);
        }

        public static void DrawProgressBar(Rect rect, float fill01, Color fillColor)
        {
            GUI.color = new Color(1f, 1f, 1f, 0.12f);
            GUI.DrawTexture(rect, SolidTex);
            GUI.color = fillColor;
            GUI.DrawTexture(new Rect(rect.x, rect.y, rect.width * Mathf.Clamp01(fill01), rect.height), SolidTex);
            GUI.color = Color.white;
        }

        public static Texture2D CreateRoundedRect(int w, int h, int radius, Color fill, Color border, float borderThickness)
        {
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float dx = Mathf.Max(0f, Mathf.Abs(x - (w - 1) * 0.5f) - (w * 0.5f - radius));
                    float dy = Mathf.Max(0f, Mathf.Abs(y - (h - 1) * 0.5f) - (h * 0.5f - radius));
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);

                    if (dist > radius)
                        tex.SetPixel(x, y, Color.clear);
                    else if (borderThickness > 0f && dist >= radius - borderThickness)
                        tex.SetPixel(x, y, border);
                    else
                        tex.SetPixel(x, y, fill);
                }
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D CreateCircleTex(int size, Color col)
        {
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            float r = size * 0.48f;
            float c = (size - 1) * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float d = Vector2.Distance(new Vector2(x, y), new Vector2(c, c));
                    float alpha = Mathf.Clamp01(r - d + 0.5f);
                    tex.SetPixel(x, y, new Color(col.r, col.g, col.b, alpha * col.a));
                }
            }
            tex.Apply();
            return tex;
        }
    }
}
