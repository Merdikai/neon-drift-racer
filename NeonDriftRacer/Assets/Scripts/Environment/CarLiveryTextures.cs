using UnityEngine;

/// <summary>
/// Generates glossy racing livery textures with center dual stripes & side accent bands
/// for the player and AI rival cars.
/// </summary>
public static class CarLiveryTextures
{
    public static Texture2D CreateLiveryTexture(Color baseColor, Color stripeColor, int w = 256, int h = 256)
    {
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, true);
        tex.wrapMode = TextureWrapMode.Repeat;
        var cols = new Color[w * h];

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                float u = (float)x / w;
                Color c = baseColor;

                // Crisp dual center motorsport stripes
                if ((u > 0.42f && u < 0.485f) || (u > 0.515f && u < 0.58f))
                    c = stripeColor;
                // Subtle carbon rocker pinstripe near edges
                else if (u < 0.04f || u > 0.96f)
                    c = Palette.CarAccent;

                cols[y * w + x] = c;
            }
        }
        tex.SetPixels(cols);
        tex.Apply();
        return tex;
    }
}
