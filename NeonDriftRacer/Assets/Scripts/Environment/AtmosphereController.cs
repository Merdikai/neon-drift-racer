using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Builds the vibrant Golden-Hour Sunset Skybox, glowing sun disc,
/// warm directional sun light, cool sky fill gradient, and ACES post-processing.
/// </summary>
public static class AtmosphereController
{
    public static void Setup()
    {
        // Clear existing directional lights
        var lights = Object.FindObjectsByType<Light>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (var l in lights)
            if (l.type == LightType.Directional) Object.Destroy(l.gameObject);

        // Warm Golden-Hour Sun
        var sunGO = new GameObject("SunsetKeyLight");
        var sun = sunGO.AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.color = Palette.SunWarm;
        sun.intensity = 1.45f;
        sun.shadows = LightShadows.Soft;
        sun.shadowStrength = 0.72f;
        sunGO.transform.rotation = Quaternion.Euler(26f, -42f, 0f);

        // Secondary Cool Sky Rim Fill (no shadows, keeps shady side lively)
        var rimGO = new GameObject("SkyFillLight");
        var rim = rimGO.AddComponent<Light>();
        rim.type = LightType.Directional;
        rim.color = new Color(0.55f, 0.72f, 1.0f);
        rim.intensity = 0.42f;
        rim.shadows = LightShadows.None;
        rimGO.transform.rotation = Quaternion.Euler(48f, 140f, 0f);

        // Vibrant Trilight Ambient Gradient
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.36f, 0.54f, 0.78f);
        RenderSettings.ambientEquatorColor = new Color(0.85f, 0.58f, 0.42f);
        RenderSettings.ambientGroundColor = new Color(0.18f, 0.24f, 0.16f);

        // Sunset Skybox
        var sky = CreateSunsetSkybox();
        if (sky != null) RenderSettings.skybox = sky;

        // Warm golden atmospheric perspective fog
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = new Color(0.92f, 0.64f, 0.44f);
        RenderSettings.fogDensity = 0.0014f;

        // Glowing Sun Disc on the horizon
        var sunDisc = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        sunDisc.name = "SunsetSunDisc";
        sunDisc.transform.position = new Vector3(280f, 95f, 340f);
        sunDisc.transform.localScale = Vector3.one * 58f;
        Object.Destroy(sunDisc.GetComponent<Collider>());
        var sunMat = new Material(Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Sprites/Default"));
        sunMat.SetColor("_BaseColor", new Color(1f, 0.88f, 0.55f) * 2.5f);
        sunDisc.GetComponent<Renderer>().sharedMaterial = sunMat;
        sunDisc.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;

        SetupPostProcessing();
    }

    static Material CreateSunsetSkybox()
    {
        var skyShader = Shader.Find("Skybox/6 Sided");
        if (skyShader == null) return null;

        var sideTex = GenerateSunsetGradient(128, 256);
        var topTex = GenerateSolid(16, 16, Palette.SkyZenith);
        var botTex = GenerateSolid(16, 16, new Color(0.18f, 0.28f, 0.16f));

        var sky = new Material(skyShader);
        sky.name = "M_SunsetSkybox";
        sky.SetTexture("_FrontTex", sideTex);
        sky.SetTexture("_BackTex", sideTex);
        sky.SetTexture("_LeftTex", sideTex);
        sky.SetTexture("_RightTex", sideTex);
        sky.SetTexture("_UpTex", topTex);
        sky.SetTexture("_DownTex", botTex);
        sky.SetColor("_Tint", new Color(0.56f, 0.54f, 0.52f, 1f));
        sky.SetFloat("_Exposure", 1.15f);
        return sky;
    }

    static Texture2D GenerateSunsetGradient(int w, int h)
    {
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        var cols = new Color[w * h];

        Color lowHaze = new Color(0.95f, 0.62f, 0.36f);
        Color golden  = new Color(1.00f, 0.72f, 0.34f);
        Color coral   = new Color(0.96f, 0.45f, 0.42f);
        Color violet  = new Color(0.42f, 0.38f, 0.68f);
        Color zenith  = Palette.SkyZenith;

        for (int y = 0; y < h; y++)
        {
            float t = (float)y / (h - 1);
            Color c;
            if (t < 0.49f)
                c = Color.Lerp(new Color(0.22f, 0.38f, 0.20f), lowHaze, t / 0.49f);
            else if (t < 0.56f)
                c = Color.Lerp(lowHaze, golden, (t - 0.49f) / 0.07f);
            else if (t < 0.65f)
                c = Color.Lerp(golden, coral, (t - 0.56f) / 0.09f);
            else if (t < 0.78f)
                c = Color.Lerp(coral, violet, (t - 0.65f) / 0.13f);
            else
                c = Color.Lerp(violet, zenith, (t - 0.78f) / 0.22f);

            for (int x = 0; x < w; x++)
                cols[y * w + x] = c;
        }
        tex.SetPixels(cols);
        tex.Apply();
        return tex;
    }

    static Texture2D GenerateSolid(int w, int h, Color c)
    {
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        var cols = new Color[w * h];
        for (int i = 0; i < cols.Length; i++) cols[i] = c;
        tex.SetPixels(cols);
        tex.Apply();
        return tex;
    }

    static void SetupPostProcessing()
    {
        var existing = GameObject.Find("Post Processing Volume");
        if (existing != null) Object.Destroy(existing);

        var ppGO = new GameObject("Post Processing Volume");
        var vol = ppGO.AddComponent<Volume>();
        vol.isGlobal = true;
        vol.priority = 10;

        var profile = ScriptableObject.CreateInstance<VolumeProfile>();

        var tone = profile.Add<Tonemapping>();
        tone.active = true;
        tone.mode.overrideState = true;
        tone.mode.value = TonemappingMode.ACES;

        var bloom = profile.Add<Bloom>();
        bloom.active = true;
        bloom.threshold.overrideState = true;
        bloom.threshold.value = 1.05f;
        bloom.intensity.overrideState = true;
        bloom.intensity.value = 0.55f;
        bloom.scatter.overrideState = true;
        bloom.scatter.value = 0.65f;

        var vig = profile.Add<Vignette>();
        vig.active = true;
        vig.intensity.overrideState = true;
        vig.intensity.value = 0.18f;
        vig.color.overrideState = true;
        vig.color.value = new Color(0.08f, 0.06f, 0.12f);

        var ca = profile.Add<ColorAdjustments>();
        ca.active = true;
        ca.contrast.overrideState = true;
        ca.contrast.value = 14f;
        ca.saturation.overrideState = true;
        ca.saturation.value = 18f;

        vol.profile = profile;
    }
}
