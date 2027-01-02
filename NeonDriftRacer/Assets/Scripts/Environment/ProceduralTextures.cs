using UnityEngine;

/// <summary>
/// High-craft procedural PBR textures for realistic racing tarmac, FIA red-and-white curbs,
/// mowed stadium turf, gravel runoff traps, concrete walls, and checkered start/finish lines.
/// </summary>
public static class ProceduralTextures
{
    public static Texture2D RacingAsphalt(int w = 512, int h = 512)
    {
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, true);
        tex.wrapMode = TextureWrapMode.Repeat;
        tex.anisoLevel = 8;
        var cols = new Color[w * h];

        for (int y = 0; y < h; y++)
        {
            float v = (float)y / h;
            bool centerDash = (v % 0.25f) < 0.12f;
            for (int x = 0; x < w; x++)
            {
                float u = (float)x / w;
                float fine = Mathf.PerlinNoise(x * 0.45f, y * 0.45f) * 0.06f;
                float macro = Mathf.PerlinNoise(x * 0.06f, y * 0.03f) * 0.035f;
                float laneDist = Mathf.Min(Mathf.Abs(u - 0.30f), Mathf.Abs(u - 0.70f));
                float rubberWear = Mathf.Exp(-laneDist * laneDist * 95f) * -0.055f;

                float baseVal = 0.18f + fine + macro + rubberWear;
                Color c = new Color(baseVal, baseVal * 1.02f, baseVal * 1.07f, 1f);

                // Crisp painted white track edge lines
                if (u < 0.032f || u > 0.968f)
                    c = new Color(0.95f, 0.96f, 0.98f, 1f);
                // Painted golden-white dashed center line
                else if (Mathf.Abs(u - 0.5f) < 0.011f && centerDash)
                    c = new Color(0.96f, 0.96f, 0.92f, 1f);

                cols[y * w + x] = c;
            }
        }
        tex.SetPixels(cols);
        tex.Apply();
        return tex;
    }

    public static Texture2D FIARumbleCurb(int w = 128, int h = 256, bool flip = false)
    {
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, true);
        tex.wrapMode = TextureWrapMode.Repeat;
        tex.anisoLevel = 8;
        var cols = new Color[w * h];

        for (int y = 0; y < h; y++)
        {
            float v = (float)y / h;
            bool isRed = (v % 0.5f) < 0.25f;
            if (flip) isRed = !isRed;
            Color c = isRed ? Palette.CurbRed : Palette.CurbWhite;

            for (int x = 0; x < w; x++)
            {
                float grit = (Mathf.PerlinNoise(x * 0.25f, y * 0.25f) - 0.5f) * 0.06f;
                cols[y * w + x] = new Color(
                    Mathf.Clamp01(c.r + grit),
                    Mathf.Clamp01(c.g + grit),
                    Mathf.Clamp01(c.b + grit), 1f);
            }
        }
        tex.SetPixels(cols);
        tex.Apply();
        return tex;
    }

    public static Texture2D MowedStadiumTurf(int w = 512, int h = 512)
    {
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, true);
        tex.wrapMode = TextureWrapMode.Repeat;
        tex.anisoLevel = 8;
        var cols = new Color[w * h];

        for (int y = 0; y < h; y++)
        {
            bool stripe = (y / 64) % 2 == 0;
            Color baseCol = stripe ? Palette.TurfGreen : Palette.TurfDark;
            for (int x = 0; x < w; x++)
            {
                float n = (Mathf.PerlinNoise(x * 0.18f, y * 0.18f) - 0.5f) * 0.09f;
                cols[y * w + x] = new Color(
                    Mathf.Clamp01(baseCol.r + n),
                    Mathf.Clamp01(baseCol.g + n * 1.2f),
                    Mathf.Clamp01(baseCol.b + n), 1f);
            }
        }
        tex.SetPixels(cols);
        tex.Apply();
        return tex;
    }

    public static Texture2D GravelRunoff(int w = 256, int h = 256)
    {
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, true);
        tex.wrapMode = TextureWrapMode.Repeat;
        var cols = new Color[w * h];
        Color sand = Palette.GravelSand;

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                float g = (Mathf.PerlinNoise(x * 0.55f, y * 0.55f) - 0.5f) * 0.16f;
                cols[y * w + x] = new Color(
                    Mathf.Clamp01(sand.r + g),
                    Mathf.Clamp01(sand.g + g),
                    Mathf.Clamp01(sand.b + g), 1f);
            }
        }
        tex.SetPixels(cols);
        tex.Apply();
        return tex;
    }

    public static Texture2D CheckeredFinish(int w = 256, int h = 128)
    {
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        var cols = new Color[w * h];
        int cell = 16;

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                bool white = ((x / cell) + (y / cell)) % 2 == 0;
                cols[y * w + x] = white ? Color.white : new Color(0.08f, 0.08f, 0.10f);
            }
        }
        tex.SetPixels(cols);
        tex.Apply();
        return tex;
    }

    public static Texture2D ConcreteSafetyWall(int w = 256, int h = 128)
    {
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, true);
        tex.wrapMode = TextureWrapMode.Repeat;
        var cols = new Color[w * h];

        for (int y = 0; y < h; y++)
        {
            float v = (float)y / h;
            for (int x = 0; x < w; x++)
            {
                float u = (float)x / w;
                float n = (Mathf.PerlinNoise(x * 0.2f, y * 0.2f) - 0.5f) * 0.05f;
                Color c = new Color(0.84f + n, 0.86f + n, 0.89f + n, 1f);

                // Colorful motorsport racing wall stripe
                if (v > 0.72f && v < 0.88f)
                    c = (u < 0.5f) ? Palette.CurbRed : Palette.RoyalBlue;
                else if (v < 0.12f)
                    c = new Color(0.45f, 0.47f, 0.52f, 1f);

                cols[y * w + x] = c;
            }
        }
        tex.SetPixels(cols);
        tex.Apply();
        return tex;
    }
}
