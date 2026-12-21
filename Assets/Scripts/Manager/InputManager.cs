using UnityEngine;

[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
public static class InputManager
{
    public static PlayerInputActions Actions;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Init()
    {
        Actions?.Dispose();
        Actions = new PlayerInputActions();
        Actions.Enable();
    }
}