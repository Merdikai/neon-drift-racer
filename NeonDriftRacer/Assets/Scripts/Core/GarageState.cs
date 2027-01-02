/// <summary>
/// Stores the player's selected car livery and tuning preset across scene restarts.
/// </summary>
public static class GarageState
{
    public static int SelectedLivery { get; private set; } = 0;
    public static int SelectedTuning { get; private set; } = 0;
    public static bool MusicMuted { get; set; } = false;

    public static void SetLivery(int index)
    {
        int count = Palette.LiveryPrimary.Length;
        SelectedLivery = ((index % count) + count) % count;
        RaceEvents.RaiseLiveryChanged(SelectedLivery);
    }

    public static void NextLivery() => SetLivery(SelectedLivery + 1);
    public static void PrevLivery() => SetLivery(SelectedLivery - 1);

    public static void SetTuning(int index)
    {
        int count = VehicleData.Presets.Length;
        SelectedTuning = ((index % count) + count) % count;
        RaceEvents.RaiseTuningChanged(SelectedTuning);
    }

    public static void NextTuning() => SetTuning(SelectedTuning + 1);

    public static VehicleData CurrentPreset => VehicleData.Presets[SelectedTuning];
}
