using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class ButtonClickSound
{
    private static AudioSource source;
    private static AudioClip clip;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Init()
    {
        GameObject go = new GameObject("ButtonClickSound");
        Object.DontDestroyOnLoad(go);
        source = go.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0f;

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    public static void SetClip(AudioClip clickClip)
    {
        clip = clickClip;
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Button[] buttons = Object.FindObjectsByType<Button>(FindObjectsInactive.Include);
        for (int i = 0; i < buttons.Length; i++)
            buttons[i].onClick.AddListener(Play);
    }

    public static void Play()
    {
        if (clip)
            source.PlayOneShot(clip);
    }
}
