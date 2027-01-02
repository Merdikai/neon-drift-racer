using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using System.Collections.Generic;

/// <summary>
/// Single clean orchestrator that constructs the entire Sunset Motorsport Stadium:
/// Sky & ACES Lighting, Racing Track, Grandstands, Animated Cheering Crowd,
/// Floodlights, Jumbotrons, Sponsor Boards, Tire Barriers, Palm Trees, Hot-Air Balloons,
/// Player Car + 3 AI Rivals, Audio Layers, Confetti VFX, and App Store-grade UI.
/// </summary>
public static class StadiumGameBootstrap
{
    public static List<AIDriverController> ActiveRivals = new List<AIDriverController>();

    public static void BuildAll()
    {
        if (GameObject.Find("NeonTrack") != null && GameObject.Find("NeonDriftCar") != null)
            return;

        RaceEvents.ClearAll();
        CyberMaterialFactory.ClearCache();
        ActiveRivals.Clear();

        // 1. Golden-Hour Sunset Sky, Sun Light & ACES Post-Processing
        AtmosphereController.Setup();

        // 2. Waypoints & Realistic Motorsport Track
        var tw = SetupTrackAndTurf();

        // 3. Stadium World & Cheering Crowd
        var envRoot = new GameObject("StadiumEnvironment");
        TrackSurfaceDetails.Build(envRoot.transform, tw);
        var seats = StadiumBuilder.BuildGrandstands(envRoot.transform, tw);
        var crowd = envRoot.AddComponent<CheeringCrowd>();
        crowd.Populate(seats);
        StadiumFloodlights.Build(envRoot.transform, tw);
        JumbotronScreen.BuildAll(envRoot.transform, tw);
        SponsorBoardRing.Build(envRoot.transform, tw);
        TireBarrierBuilder.Build(envRoot.transform, tw);
        FestivalProps.Build(envRoot.transform, tw);
        envRoot.AddComponent<CelebrationVFX>();

        // 4. Checkpoints & Boost Pads
        SetupCheckpointsAndBoosts(envRoot.transform, tw);

        // 5. Core Managers
        var tracker = new GameObject("RacePositionTracker").AddComponent<RacePositionTracker>();
        tracker.trackWaypoints = tw;

        var lm = Object.FindAnyObjectByType<LapManager>() ?? new GameObject("LapManager").AddComponent<LapManager>();
        lm.totalCheckpoints = 6;
        lm.totalLaps = 3;

        // 6. Player Car + 3 AI Rivals
        var playerCar = SetupPlayerCar(tw, tracker);
        ActiveRivals = AIRacerSpawner.SpawnRivals(tw, tracker);

        var scoreMgr = new GameObject("DriftScoreManager").AddComponent<DriftScoreManager>();
        scoreMgr.car = playerCar;

        var gl = Object.FindAnyObjectByType<GameLoop>() ?? new GameObject("GameLoop").AddComponent<GameLoop>();
        gl.car = playerCar;
        gl.lapManager = lm;

        // 7. Camera Rig with Post-Processing + SMAA
        SetupCamera(playerCar);

        // 8. Reflection Probe so car liveries gleam with the sunset sky
        var probeGO = new GameObject("StadiumReflectionProbe");
        probeGO.transform.position = new Vector3(0f, 16f, 0f);
        var probe = probeGO.AddComponent<ReflectionProbe>();
        probe.mode = UnityEngine.Rendering.ReflectionProbeMode.Realtime;
        probe.refreshMode = UnityEngine.Rendering.ReflectionProbeRefreshMode.OnAwake;
        probe.resolution = 256;
        probe.size = new Vector3(420f, 120f, 420f);

        // 9. Procedural Audio Coordinator
        var audioGO = new GameObject("AudioManager");
        audioGO.AddComponent<AudioManager>().car = playerCar;

        // 10. Full UI Suite (Start Garage, In-Race HUD, Minimap, Pause, Finish Podium)
        SetupUI(playerCar, lm, gl, tw, scoreMgr, tracker);
    }

    static TrackWaypoints SetupTrackAndTurf()
    {
        var twGO = new GameObject("TrackWaypoints");
        var tw = twGO.AddComponent<TrackWaypoints>();
        var jsonAsset = Resources.Load<TextAsset>("track_waypoints");
        if (jsonAsset != null) tw.LoadFromJson(jsonAsset.text);

        if (tw.waypoints != null && tw.waypoints.Count >= 3)
            TrackMeshGenerator.BuildTrack(tw.waypoints, tw.roadHalfWidth * 2f);

        var turf = GameObject.CreatePrimitive(PrimitiveType.Plane);
        turf.name = "StadiumTurfGround";
        turf.transform.position = new Vector3(0f, -0.35f, 0f);
        turf.transform.localScale = new Vector3(120f, 1f, 120f);
        turf.GetComponent<Renderer>().sharedMaterial = CyberMaterialFactory.StadiumTurfMat();
        return tw;
    }

    static void SetupCheckpointsAndBoosts(Transform parent, TrackWaypoints tw)
    {
        if (tw == null || tw.waypoints.Count < 12) return;
        int n = tw.waypoints.Count;
        int step = n / 6;

        for (int i = 0; i < 6; i++)
        {
            var wp = tw.waypoints[i * step];
            var gate = new GameObject($"CheckpointGate_{i}");
            gate.transform.SetParent(parent);
            gate.transform.position = wp.pos;
            gate.transform.rotation = Quaternion.LookRotation(wp.forward);
            var box = gate.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.center = new Vector3(0f, 4f, 0f);
            box.size = new Vector3(tw.roadHalfWidth * 2f + 3f, 9f, 3.5f);
            gate.AddComponent<CheckpointGate>().checkpointIndex = i;

            // Boost Pad halfway between checkpoints
            int bIdx = (i * step + step / 2) % n;
            var bwp = tw.waypoints[bIdx];
            var pad = new GameObject($"BoostPad_{i}");
            pad.transform.SetParent(parent);
            pad.transform.position = bwp.pos + Vector3.up * 0.06f;
            pad.transform.rotation = Quaternion.LookRotation(bwp.forward);
            var pb = pad.AddComponent<BoxCollider>();
            pb.isTrigger = true;
            pb.size = new Vector3(5.6f, 2.5f, 6.8f);
            pad.AddComponent<BoostPad>();

            var pv = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pv.transform.SetParent(pad.transform, false);
            pv.transform.localScale = new Vector3(5.2f, 0.06f, 6.2f);
            Object.Destroy(pv.GetComponent<Collider>());
            pv.GetComponent<Renderer>().sharedMaterial = CyberMaterialFactory.BoostPadMat();
        }
    }

    static DriftCarController SetupPlayerCar(TrackWaypoints tw, RacePositionTracker tracker)
    {
        int n = tw != null ? tw.waypoints.Count : 0;
        Vector3 pos = new Vector3(0f, 3.2f, -106.6f);
        Quaternion rot = Quaternion.Euler(0f, 250f, 0f);
        if (n > 4)
        {
            var wp = tw.waypoints[(n - 2) % n];
            Vector3 right = Vector3.Cross(Vector3.up, wp.forward).normalized;
            pos = wp.pos - right * 3.4f + Vector3.up * 0.5f;
            rot = Quaternion.LookRotation(wp.forward, Vector3.up);
        }

        var fbx = Resources.Load<GameObject>("Models/NeonDriftCar");
        GameObject carGO;
        if (fbx != null)
        {
            carGO = Object.Instantiate(fbx);
            carGO.name = "NeonDriftCar";
            CyberMaterialFactory.RemapFBXMaterials(carGO, GarageState.SelectedLivery);
        }
        else
        {
            carGO = new GameObject("NeonDriftCar");
            var b = GameObject.CreatePrimitive(PrimitiveType.Cube);
            b.name = "CarBodyVisual";
            b.transform.SetParent(carGO.transform);
            b.transform.localScale = new Vector3(2.1f, 0.85f, 4.4f);
            b.transform.localPosition = new Vector3(0f, 0.5f, 0f);
            b.GetComponent<Renderer>().sharedMaterial = CyberMaterialFactory.CarBodyMat(GarageState.SelectedLivery);
        }

        carGO.transform.SetPositionAndRotation(pos, rot);
        var col = carGO.GetComponent<BoxCollider>() ?? carGO.AddComponent<BoxCollider>();
        col.size = new Vector3(2.05f, 1.05f, 4.4f);
        col.center = new Vector3(0f, 0.6f, 0f);

        var car = carGO.GetComponent<DriftCarController>() ?? carGO.AddComponent<DriftCarController>();
        car.CacheModelParts();
        car.controlsEnabled = false; // Enabled once countdown finishes!

        carGO.AddComponent<CarVisualRig>().car = car;
        carGO.AddComponent<NitroSystem>().car = car;
        carGO.AddComponent<CarResetHelper>().car = car;
        carGO.AddComponent<DriftVFX>().car = car;

        tracker.RegisterRacer("PLAYER", carGO.transform, true, Palette.ScoreGold);
        return car;
    }

    static void SetupCamera(DriftCarController car)
    {
        var cam = Camera.main;
        if (cam == null)
        {
            var camGO = new GameObject("Main Camera");
            cam = camGO.AddComponent<Camera>();
            camGO.tag = "MainCamera";
            camGO.AddComponent<AudioListener>();
        }
        cam.clearFlags = CameraClearFlags.Skybox;
        cam.fieldOfView = 64f;
        cam.farClipPlane = 1200f;

        var urp = cam.GetComponent<UniversalAdditionalCameraData>() ?? cam.gameObject.AddComponent<UniversalAdditionalCameraData>();
        urp.renderPostProcessing = true;
        urp.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
        urp.antialiasingQuality = AntialiasingQuality.High;

        var rig = cam.GetComponent<CameraRig>() ?? cam.gameObject.AddComponent<CameraRig>();
        rig.orbitShowcase = true;
        rig.SetTarget(car.transform);
    }

    static void SetupUI(DriftCarController car, LapManager lm, GameLoop gl, TrackWaypoints tw,
        DriftScoreManager sm, RacePositionTracker pt)
    {
        var canvasGO = new GameObject("HUD Canvas");
        var canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        var scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        canvasGO.AddComponent<GraphicRaycaster>();

        // Ensure EventSystem exists for menu button clicks!
        if (Object.FindAnyObjectByType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            var es = new GameObject("EventSystem");
            es.AddComponent<UnityEngine.EventSystems.EventSystem>();
            es.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
        }

        // Speed flash edge overlay
        canvasGO.AddComponent<SpeedEffectsUI>().Build(canvasGO.transform, car);

        // In-Race HUD Group
        var hudGroup = new GameObject("InRaceHUD");
        hudGroup.transform.SetParent(canvasGO.transform, false);
        var hrt = hudGroup.AddComponent<RectTransform>();
        hrt.anchorMin = Vector2.zero; hrt.anchorMax = Vector2.one;
        hrt.offsetMin = Vector2.zero; hrt.offsetMax = Vector2.zero;

        var hud = canvasGO.AddComponent<HUDController>();
        hud.hudGroup = hudGroup;
        hud.car = car; hud.lapManager = lm; hud.gameLoop = gl;
        hud.trackWaypoints = tw; hud.scoreManager = sm; hud.positionTracker = pt;
        hud.nitroSystem = car.GetComponent<NitroSystem>();

        // Top-Left: Position & Lap
        var rankCard = HUDTheme.CreateCard(hudGroup.transform, "RankCard",
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(32f, -32f), new Vector2(220f, 114f), Palette.ScoreGold);
        hud.rankText = HUDTheme.CreateText(rankCard.transform, "RankText",
            new Vector2(0.5f, 0.64f), new Vector2(0.5f, 0.64f), Vector2.zero, new Vector2(200f, 60f),
            "1ST / 4", 46f, Palette.UIText, TMPro.TextAlignmentOptions.Center);
        hud.lapText = HUDTheme.CreateText(rankCard.transform, "LapText",
            new Vector2(0.5f, 0.22f), new Vector2(0.5f, 0.22f), Vector2.zero, new Vector2(200f, 34f),
            "LAP 1/3", 24f, Palette.ScoreGold, TMPro.TextAlignmentOptions.Center);

        // Top-Right: Timers & Drift Score
        var timeCard = HUDTheme.CreateCard(hudGroup.transform, "TimeCard",
            new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f),
            new Vector2(-32f, -32f), new Vector2(290f, 116f), Palette.NeonCyan);
        hud.timerText = HUDTheme.CreateText(timeCard.transform, "TimerText",
            new Vector2(0.5f, 0.72f), new Vector2(0.5f, 0.72f), Vector2.zero, new Vector2(260f, 42f),
            "00:00.000", 34f, Palette.UIText, TMPro.TextAlignmentOptions.Center);
        hud.bestLapText = HUDTheme.CreateText(timeCard.transform, "BestText",
            new Vector2(0.5f, 0.42f), new Vector2(0.5f, 0.42f), Vector2.zero, new Vector2(260f, 28f),
            "BEST --:--.---", 20f, Palette.ScoreGold, TMPro.TextAlignmentOptions.Center);
        hud.scoreText = HUDTheme.CreateText(timeCard.transform, "ScoreText",
            new Vector2(0.5f, 0.17f), new Vector2(0.5f, 0.17f), Vector2.zero, new Vector2(260f, 28f),
            "SCORE 0", 20f, Palette.NeonCyan, TMPro.TextAlignmentOptions.Center);

        // Bottom-Right: Speedometer + Speed Bar + Nitro Bar
        var spdCard = HUDTheme.CreateCard(hudGroup.transform, "SpeedCard",
            new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(1f, 0f),
            new Vector2(-32f, 32f), new Vector2(320f, 134f), Palette.CurbRed);
        hud.speedText = HUDTheme.CreateText(spdCard.transform, "SpeedText",
            new Vector2(0.5f, 0.68f), new Vector2(0.5f, 0.68f), Vector2.zero, new Vector2(280f, 64f),
            "0 KM/H", 54f, Palette.UIText, TMPro.TextAlignmentOptions.Center);

        hud.speedBarFill = CreateFillBar(spdCard.transform, "SpeedBar", new Vector2(0.08f, 0.28f), new Vector2(0.92f, 0.39f), Palette.NeonCyan);
        hud.nitroBarFill = CreateFillBar(spdCard.transform, "NitroBar", new Vector2(0.08f, 0.10f), new Vector2(0.92f, 0.21f), Palette.ScoreGold);

        // Bottom-Left: Live Minimap with AI rivals
        var mapCard = HUDTheme.CreateCard(hudGroup.transform, "MinimapCard",
            new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(0f, 0f),
            new Vector2(32f, 32f), new Vector2(186f, 186f), Palette.RoyalBlue);
        mapCard.AddComponent<MinimapPro>().Build(mapCard.transform, tw, pt);

        // Drift Combo, Countdown & Toast
        hud.driftText = HUDTheme.CreateText(hudGroup.transform, "DriftCombo",
            new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-42f, 0f), new Vector2(360f, 110f),
            "", 44f, Palette.ScoreGold, TMPro.TextAlignmentOptions.Right);
        hud.countdownText = HUDTheme.CreateText(hudGroup.transform, "Countdown",
            new Vector2(0.5f, 0.55f), new Vector2(0.5f, 0.55f), Vector2.zero, new Vector2(460f, 200f),
            "3", 136f, Palette.ScoreGold, TMPro.TextAlignmentOptions.Center);
        hud.toastText = HUDTheme.CreateText(hudGroup.transform, "Toast",
            new Vector2(0.5f, 0.80f), new Vector2(0.5f, 0.80f), Vector2.zero, new Vector2(680f, 70f),
            "", 38f, Palette.ScoreGold, TMPro.TextAlignmentOptions.Center);
        hud.toastText.gameObject.SetActive(false);

        hudGroup.SetActive(false);

        // Menus
        canvasGO.AddComponent<StartMenuUI>().Build(canvasGO.transform, gl);
        canvasGO.AddComponent<PauseMenuUI>().Build(canvasGO.transform, gl);
        canvasGO.AddComponent<FinishPodiumUI>().Build(canvasGO.transform, gl, lm, sm, pt);
    }

    static Image CreateFillBar(Transform parent, string name, Vector2 aMin, Vector2 aMax, Color fillCol)
    {
        var bg = new GameObject(name + "_BG");
        bg.transform.SetParent(parent, false);
        var brt = bg.AddComponent<RectTransform>();
        brt.anchorMin = aMin; brt.anchorMax = aMax;
        brt.offsetMin = Vector2.zero; brt.offsetMax = Vector2.zero;
        bg.AddComponent<Image>().color = new Color(0.14f, 0.17f, 0.24f, 0.9f);

        var fill = new GameObject(name + "_Fill");
        fill.transform.SetParent(bg.transform, false);
        var frt = fill.AddComponent<RectTransform>();
        frt.anchorMin = Vector2.zero; frt.anchorMax = Vector2.one;
        frt.offsetMin = Vector2.zero; frt.offsetMax = Vector2.zero;
        var img = fill.AddComponent<Image>();
        img.color = fillCol;
        img.type = Image.Type.Filled;
        img.fillMethod = Image.FillMethod.Horizontal;
        img.fillAmount = 0f;
        return img;
    }
}
