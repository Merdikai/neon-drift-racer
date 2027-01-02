using UnityEngine;

/// <summary>
/// Theme metadata and vibrant sponsor brand copy used across stadium boards & jumbotrons.
/// </summary>
public static class TrackTheme
{
    public const string TrackName = "SUNSET GRAND PRIX ARENA";
    public const string GameTitle = "APEX DRIFT GP";
    public const string EventTag  = "CHAMPIONSHIP FINALS";

    public static readonly string[] SponsorNames = {
        "APEX GP",
        "SUNSET CUP",
        "TURBO X",
        "DRIFT LAB",
        "NITRO PRO",
        "VOLT FUEL",
        "REDLINE",
        "AERO MAX"
    };

    public static readonly Color[] SponsorColors = {
        Palette.CurbRed,
        Palette.RoyalBlue,
        Palette.ScoreGold,
        Palette.NeonCyan,
        Palette.NeonMagenta,
        Palette.FestivalLime,
        Palette.FestivalPurple,
        Palette.CarAccent
    };
}
