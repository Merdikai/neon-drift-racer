using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Central URP PBR material factory for the vibrant Sunset Motorsport Stadium.
/// </summary>
public static class CyberMaterialFactory
{
    static Dictionary<string, Material> cache = new Dictionary<string, Material>();

    public static void ClearCache() => cache.Clear();

    static Shader LitShader() =>
        Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Universal Render Pipeline/Simple Lit");

    static Shader UnlitShader() =>
        Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Sprites/Default");

    public static Material GetOrCreate(string key, System.Func<Material> builder)
    {
        if (cache.TryGetValue(key, out var m) && m != null) return m;
        m = builder();
        m.name = key;
        cache[key] = m;
        return m;
    }

    public static Material SolidLit(string key, Color color, float metallic = 0.1f, float smoothness = 0.45f) =>
        GetOrCreate(key, () =>
        {
            var m = new Material(LitShader());
            m.SetColor("_BaseColor", color);
            m.SetFloat("_Metallic", metallic);
            m.SetFloat("_Smoothness", smoothness);
            return m;
        });

    public static Material EmissiveMat(string key, Color color, float intensity) =>
        GetOrCreate(key, () =>
        {
            var m = new Material(LitShader());
            m.SetColor("_BaseColor", color);
            m.SetFloat("_Metallic", 0.05f);
            m.SetFloat("_Smoothness", 0.6f);
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", color * intensity);
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            return m;
        });

    public static Material CarBodyMat(int liveryIndex = 0)
    {
        int idx = Mathf.Clamp(liveryIndex, 0, Palette.LiveryPrimary.Length - 1);
        return GetOrCreate($"M_CarLivery_{idx}", () =>
        {
            var m = new Material(LitShader());
            var tex = CarLiveryTextures.CreateLiveryTexture(Palette.LiveryPrimary[idx], Palette.LiveryStripe[idx]);
            m.SetTexture("_BaseMap", tex);
            m.SetColor("_BaseColor", Color.white);
            m.SetFloat("_Metallic", 0.62f);
            m.SetFloat("_Smoothness", 0.88f);
            return m;
        });
    }

    public static Material CarAccentMat() => SolidLit("M_CarAccent", Palette.CarAccent, 0.35f, 0.55f);
    public static Material GlassCanopyMat() => SolidLit("M_GlassCanopy", Palette.GlassTint, 0.55f, 0.96f);
    public static Material TireRubberMat() => SolidLit("M_TireRubber", Palette.TireRubber, 0.02f, 0.18f);
    public static Material WheelRimMat() => SolidLit("M_WheelRim", Palette.WheelRim, 0.92f, 0.84f);

    public static Material NeonCyanMat() => EmissiveMat("M_FestivalTeal", Palette.NeonCyan, 2.2f);
    public static Material NeonMagentaMat() => EmissiveMat("M_BrakeRed", Palette.BrakeGlow, 2.8f);
    public static Material ScoreGoldMat() => EmissiveMat("M_FestivalGold", Palette.ScoreGold, 2.4f);

    public static Material HeadlightBeamMat() => GetOrCreate("M_HeadlightBeam", () =>
    {
        var m = new Material(UnlitShader());
        m.SetColor("_BaseColor", new Color(1.0f, 0.96f, 0.82f, 0.14f));
        m.SetFloat("_Surface", 1f);
        m.SetFloat("_Blend", 1f);
        m.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        m.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.One);
        m.SetInt("_ZWrite", 0);
        m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        m.renderQueue = 3000;
        return m;
    });

    public static Material RoadAsphaltMat() => GetOrCreate("M_RacingAsphalt", () =>
    {
        var m = new Material(LitShader());
        m.SetTexture("_BaseMap", ProceduralTextures.RacingAsphalt());
        m.SetColor("_BaseColor", Color.white);
        m.SetFloat("_Metallic", 0.05f);
        m.SetFloat("_Smoothness", 0.42f);
        return m;
    });

    public static Material NeonRumbleCurbMat(bool flipOrder = false) => GetOrCreate($"M_FIACurb_{flipOrder}", () =>
    {
        var m = new Material(LitShader());
        m.SetTexture("_BaseMap", ProceduralTextures.FIARumbleCurb(128, 256, flipOrder));
        m.SetColor("_BaseColor", Color.white);
        m.SetFloat("_Metallic", 0.02f);
        m.SetFloat("_Smoothness", 0.30f);
        return m;
    });

    public static Material TrackBarriersMat() => GetOrCreate("M_ConcreteBarrier", () =>
    {
        var m = new Material(LitShader());
        m.SetTexture("_BaseMap", ProceduralTextures.ConcreteSafetyWall());
        m.SetColor("_BaseColor", Color.white);
        m.SetFloat("_Metallic", 0.05f);
        m.SetFloat("_Smoothness", 0.25f);
        return m;
    });

    public static Material StadiumTurfMat() => GetOrCreate("M_StadiumTurf", () =>
    {
        var m = new Material(LitShader());
        var tex = ProceduralTextures.MowedStadiumTurf();
        m.SetTexture("_BaseMap", tex);
        m.SetColor("_BaseColor", Color.white);
        m.SetFloat("_Metallic", 0.0f);
        m.SetFloat("_Smoothness", 0.14f);
        m.mainTextureScale = new Vector2(45f, 45f);
        return m;
    });

    public static Material GravelRunoffMat() => GetOrCreate("M_GravelRunoff", () =>
    {
        var m = new Material(LitShader());
        m.SetTexture("_BaseMap", ProceduralTextures.GravelRunoff());
        m.SetColor("_BaseColor", Color.white);
        m.SetFloat("_Metallic", 0.0f);
        m.SetFloat("_Smoothness", 0.08f);
        return m;
    });

    public static Material CheckeredFinishMat() => GetOrCreate("M_CheckeredFinish", () =>
    {
        var m = new Material(LitShader());
        m.SetTexture("_BaseMap", ProceduralTextures.CheckeredFinish());
        m.SetColor("_BaseColor", Color.white);
        m.SetFloat("_Smoothness", 0.35f);
        return m;
    });

    public static Material GrandstandSeatMat() => GetOrCreate("M_GrandstandSeats", () =>
    {
        var m = new Material(LitShader());
        m.SetTexture("_BaseMap", BillboardTextures.CreateGrandstandSeats());
        m.SetColor("_BaseColor", Color.white);
        m.SetFloat("_Smoothness", 0.22f);
        m.mainTextureScale = new Vector2(6f, 3f);
        return m;
    });

    public static Material SponsorBoardMat(int variant) => GetOrCreate($"M_Sponsor_{variant % 8}", () =>
    {
        var m = new Material(LitShader());
        m.SetTexture("_BaseMap", BillboardTextures.CreateSponsorBoard(variant));
        m.SetColor("_BaseColor", Color.white);
        m.SetFloat("_Smoothness", 0.45f);
        return m;
    });

    public static Material JumbotronMat() => GetOrCreate("M_Jumbotron", () =>
    {
        var m = new Material(LitShader());
        var tex = BillboardTextures.CreateJumbotronScreen();
        m.SetTexture("_BaseMap", tex);
        m.SetColor("_BaseColor", Color.white);
        m.EnableKeyword("_EMISSION");
        m.SetTexture("_EmissionMap", tex);
        m.SetColor("_EmissionColor", Color.white * 1.4f);
        return m;
    });

    public static Material BoostPadMat() => GetOrCreate("M_BoostPad", () =>
    {
        var m = new Material(LitShader());
        m.SetColor("_BaseColor", Palette.NeonCyan);
        m.EnableKeyword("_EMISSION");
        m.SetColor("_EmissionColor", Palette.NeonCyan * 2.2f);
        return m;
    });

    public static void RemapFBXMaterials(GameObject root, int liveryIndex = 0)
    {
        if (root == null) return;
        foreach (var rend in root.GetComponentsInChildren<Renderer>(true))
        {
            var src = rend.sharedMaterials;
            var dst = new Material[src.Length];
            for (int i = 0; i < src.Length; i++)
            {
                string n = src[i] != null ? src[i].name : "";
                if (n.Contains("CarBody"))          dst[i] = CarBodyMat(liveryIndex);
                else if (n.Contains("CarAccent"))   dst[i] = CarAccentMat();
                else if (n.Contains("GlassCanopy")) dst[i] = GlassCanopyMat();
                else if (n.Contains("TireRubber"))  dst[i] = TireRubberMat();
                else if (n.Contains("WheelRim"))    dst[i] = WheelRimMat();
                else if (n.Contains("NeonCyan"))    dst[i] = EmissiveMat("M_HeadlightWhite", new Color(1f, 0.96f, 0.85f), 2.5f);
                else if (n.Contains("NeonMagenta")) dst[i] = NeonMagentaMat();
                else if (n.Contains("ScoreGold"))   dst[i] = ScoreGoldMat();
                else if (n.Contains("RoadAsphalt")) dst[i] = RoadAsphaltMat();
                else if (n.Contains("TrackBounds")) dst[i] = TrackBarriersMat();
                else                                dst[i] = CarAccentMat();
            }
            rend.sharedMaterials = dst;
        }
    }
}
