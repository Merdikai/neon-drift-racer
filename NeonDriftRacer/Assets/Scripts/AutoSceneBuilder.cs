using UnityEngine;

/// <summary>
/// Runtime entry point that delegates cleanly to StadiumGameBootstrap.
/// </summary>
public class AutoSceneBuilder : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void AutoInit()
    {
        StadiumGameBootstrap.BuildAll();
    }
}
