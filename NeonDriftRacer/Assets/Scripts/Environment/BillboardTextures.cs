using UnityEngine;

/// <summary>
/// Generates colorful motorsport sponsor billboards, grandstands seat mosaics,
/// and LED jumbotron graphic textures.
/// </summary>
public static class BillboardTextures
{
    public static Texture2D CreateSponsorBoard(int variant, int w = 256, int h = 64)
    {
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        Color primary = TrackTheme.SponsorColors[variant % TrackTheme.SponsorColors.Length];
        Color accent = (variant % 2 == 0) ? Color.white : Palette.ScoreGold;
        var cols = new Color[w * h];

        for (int y = 0; y < h; y++)
        {
            float v = (float)y / h;
            for (int x = 0; x < w; x++)
            {
                float u = (float)x / w;
                Color c = primary;

                // Diagonal racing speed stripe
                float diag = u + v * 0.35f;
                if (diag > 0.18f && diag < 0.28f) c = accent;
                else if (diag > 0.32f && diag < 0.37f) c = new Color(0.1f, 0.1f, 0.14f);

                // Crisp top/bottom border
                if (v < 0.08f || v > 0.92f) c = Color.white;
                // Geometric block logo mark on left
                if (u > 0.06f && u < 0.16f && v > 0.24f && v < 0.76f)
                    c = accent;
                // Bold horizontal bar representing stylized lettering on right
                if (u > 0.45f && u < 0.90f && v > 0.36f && v < 0.64f && ((x / 18) % 2 == 0))
                    c = Color.white;

                cols[y * w + x] = c;
            }
        }
        tex.SetPixels(cols);
        tex.Apply();
        return tex;
    }

    public static Texture2D CreateGrandstandSeats(int w = 256, int h = 128)
    {
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, true);
        tex.wrapMode = TextureWrapMode.Repeat;
        var cols = new Color[w * h];

        for (int y = 0; y < h; y++)
        {
            int row = y / 16;
            Color seat = (row % 3 == 0) ? Palette.CurbRed :
                         (row % 3 == 1) ? Palette.RoyalBlue : Palette.ScoreGold;
            bool step = (y % 16) < 4;
            for (int x = 0; x < w; x++)
            {
                bool aisle = (x % 64) < 6;
                if (aisle) cols[y * w + x] = new Color(0.75f, 0.77f, 0.80f);
                else if (step) cols[y * w + x] = new Color(0.32f, 0.34f, 0.38f);
                else cols[y * w + x] = seat;
            }
        }
        tex.SetPixels(cols);
        tex.Apply();
        return tex;
    }

    public static Texture2D CreateJumbotronScreen(int w = 256, int h = 128)
    {
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Repeat;
        var cols = new Color[w * h];

        for (int y = 0; y < h; y++)
        {
            float v = (float)y / h;
            for (int x = 0; x < w; x++)
            {
                float u = (float)x / w;
                Color c = new Color(0.08f, 0.14f, 0.28f);

                // Top & bottom festival LED bands
                if (v > 0.82f) c = Palette.CurbRed;
                else if (v < 0.16f) c = Palette.ScoreGold;
                // Center checkered race pulse graphic
                else if (Mathf.Abs(v - 0.5f) < 0.20f)
                {
                    bool band = ((int)(u * 12f) % 2 == 0);
                    c = band ? Palette.NeonCyan : Palette.RoyalBlue;
                    if (Mathf.Abs(u - 0.5f) < 0.18f && Mathf.Abs(v - 0.5f) < 0.12f)
                        c = Palette.ScoreGold;
                }
                cols[y * w + x] = c;
            }
        }
        tex.SetPixels(cols);
        tex.Apply();
        return tex;
    }
}
