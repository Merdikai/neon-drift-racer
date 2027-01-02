using UnityEngine;

/// <summary>
/// Single source of truth for the vibrant Sunset Motorsport Festival color palette.
/// Replaces the dark monochrome neon palette with sunlit golden-hour motorsport realism.
/// </summary>
public static class Palette
{
    // --- Track & Surface Colors ---
    public static readonly Color FloorInk       = Hex("#2B2E36"); // Realistic racing tarmac
    public static readonly Color BoundsMidnight = Hex("#D8DCE2"); // Crisp concrete safety wall
    public static readonly Color CurbRed        = Hex("#E62E2D"); // FIA racing curb red
    public static readonly Color CurbWhite      = Hex("#F5F6F8"); // FIA racing curb white
    public static readonly Color TurfGreen      = Hex("#2E7D32"); // Lush stadium infield grass
    public static readonly Color TurfDark       = Hex("#1F5E24"); // Mowed grass stripe dark
    public static readonly Color GravelSand     = Hex("#C8B28A"); // Corner runoff gravel trap

    // --- Car & Hardware ---
    public static readonly Color CarBody    = Hex("#E53935"); // Default Sunset Pearl Red
    public static readonly Color CarAccent  = Hex("#1F2430"); // Carbon trim / splitter / diffuser
    public static readonly Color TireRubber = Hex("#14161B"); // Matte tire rubber
    public static readonly Color WheelRim   = Hex("#C9CED6"); // Brushed alloy rim
    public static readonly Color BrakeGlow  = Hex("#FF1744"); // Brake light red
    public static readonly Color GlassTint  = Hex("#121A2B"); // Tinted cockpit canopy

    // --- Vibrant Festival Accents ---
    public static readonly Color NeonCyan    = Hex("#00C2B8"); // Electric Teal accent
    public static readonly Color NeonMagenta = Hex("#FF5722"); // Coral Flame accent
    public static readonly Color ScoreGold   = Hex("#FFD54F"); // Festival Gold / trophies / lights
    public static readonly Color RoyalBlue   = Hex("#1E88E5"); // Grandstand / banner blue
    public static readonly Color FestivalLime = Hex("#7CB342"); // Fresh green accent
    public static readonly Color FestivalPurple = Hex("#8E24AA"); // Banner violet

    // --- Sunset Sky & Atmosphere ---
    public static readonly Color SkyZenith  = Hex("#1A3C7A");
    public static readonly Color SkyMid     = Hex("#5B6FA8");
    public static readonly Color SkyHorizon = Hex("#FF9A44");
    public static readonly Color SunWarm    = Hex("#FFD7A8");
    public static readonly Color Building   = Hex("#ECEFF1"); // Sunlit concrete grandstand
    public static readonly Color Abyss      = Hex("#243248"); // Distant sunset haze

    // --- UI ---
    public static readonly Color UIBackground = Hex("#101828");
    public static readonly Color UIPanel      = new Color(0.06f, 0.09f, 0.16f, 0.88f);
    public static readonly Color UIText       = Hex("#F8FAFC");
    public static readonly Color UIMuted      = Hex("#B6C2D9");

    // --- HDR Emissive Highlights ---
    public static readonly Color NeonCyanHDR    = Hex("#00E5D4") * 2.2f;
    public static readonly Color NeonMagentaHDR = Hex("#FF5722") * 2.4f;
    public static readonly Color ScoreGoldHDR   = Hex("#FFD54F") * 2.5f;

    // --- 4 Selectable Car Liveries ---
    public static readonly Color[] LiveryPrimary = {
        Hex("#E53935"), // 0: Sunset Pearl Red
        Hex("#1E88E5"), // 1: Electric Cobalt
        Hex("#FFB300"), // 2: Solar Gold
        Hex("#00A86B"), // 3: Emerald Viper
    };

    public static readonly Color[] LiveryStripe = {
        Hex("#FFFFFF"), // White stripe
        Hex("#FFD54F"), // Gold stripe
        Hex("#1F2430"), // Carbon stripe
        Hex("#FFFFFF"), // White stripe
    };

    public static readonly string[] LiveryNames = {
        "SUNSET RED",
        "COBALT PRO",
        "SOLAR GOLD",
        "EMERALD GT"
    };

    // --- Cheering Crowd Vibrant Jersey Colors ---
    public static readonly Color[] CrowdShirts = {
        Hex("#E53935"), // Crimson
        Hex("#1E88E5"), // Royal Blue
        Hex("#FFD54F"), // Gold
        Hex("#00C2B8"), // Teal
        Hex("#FF5722"), // Coral Orange
        Hex("#FFFFFF"), // Crisp White
        Hex("#8E24AA"), // Purple
        Hex("#43A047"), // Green
    };

    public static Color Hex(string hex)
    {
        ColorUtility.TryParseHtmlString(hex, out Color c);
        return c;
    }
}
