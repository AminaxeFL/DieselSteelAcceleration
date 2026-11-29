using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    [SerializeField] private SpriteRenderer backgroundSprite;
    [SerializeField] private float changeSceneCooldown;
    [SerializeField] private AudioClip buttonClickClip;
    [SerializeField] private AudioClip startClip;
    [SerializeField] private float startClipDelay = 1f;

    private GameObject player;
    private bool isNextScene;
    private bool isPreviousScene;
    private Color backgroundColor;
    private Scene currentScene;

    private void Start()
    {
        ButtonClickSound.SetClip(buttonClickClip);
        player = GameObject.FindGameObjectWithTag("Player");
        backgroundColor = backgroundSprite.color;
        currentScene = SceneManager.GetActiveScene();
        StartCoroutine(StartChangeLoadScreen());

        if (startClip)
            StartCoroutine(PlayStartClip());
    }

    private IEnumerator PlayStartClip()
    {
        yield return new WaitForSeconds(startClipDelay);
        AudioSource src = gameObject.AddComponent<AudioSource>();
        src.spatialBlend = 0f;
        src.playOnAwake = false;
        src.PlayOneShot(startClip);
    }

    private void Update()
    {
        float changeSpeed = 1f / changeSceneCooldown;

        if (isNextScene)
        {
            backgroundSprite.enabled = true;
            backgroundColor.a = Mathf.Clamp01(backgroundColor.a + changeSpeed * Time.deltaTime);
            backgroundSprite.color = backgroundColor;
            AudioListener.volume = 1f - backgroundColor.a;
        }

        if (isPreviousScene)
        {
            backgroundSprite.enabled = true;
            backgroundColor.a = Mathf.Clamp01(backgroundColor.a - changeSpeed * Time.deltaTime);
            backgroundSprite.color = backgroundColor;
            AudioListener.volume = 1f - backgroundColor.a;
        }
    }

    public void NextScene()
    {
        if (EngineLoop.ActiveCar)
            EngineLoop.ActiveCar.FadeOut();

        StartCoroutine(FadeOutAndLoad(currentScene.buildIndex + 1));
    }

    public void PerviousScene()
    {
        if (EngineLoop.ActiveCar)
            EngineLoop.ActiveCar.FadeOut();

        if (currentScene.buildIndex != 0)
            StartCoroutine(FadeOutAndLoad(currentScene.buildIndex - 1));
    }

    public void LoadGarageScene()
    {
        StartCoroutine(LoadSceneNamed("garageScene"));
    }

    public void LeaveGame()
    {
        Application.Quit();
    }

    private IEnumerator LoadSceneNamed(string sceneName)
    {
        yield return FadeOutRoutine();
        SceneManager.LoadScene(sceneName);
    }

    private IEnumerator FadeOutAndLoad(int sceneIndex)
    {
        yield return FadeOutRoutine();
        SceneManager.LoadScene(sceneIndex);
    }

    private IEnumerator FadeOutRoutine()
    {
        isNextScene = true;
        yield return new WaitForSeconds(changeSceneCooldown);
        isNextScene = false;
        backgroundColor.a = 1f;
        backgroundSprite.color = backgroundColor;
        AudioListener.volume = 0f;
        yield return new WaitForSeconds(0.1f);
    }

    private IEnumerator StartChangeLoadScreen()
    {
        backgroundColor.a = 1f;
        backgroundSprite.color = backgroundColor;
        backgroundSprite.enabled = true;
        AudioListener.volume = 0f;
        isPreviousScene = true;

        if (currentScene.buildIndex == 0 && player)
            Destroy(player);

        yield return new WaitForSeconds(changeSceneCooldown);
        isPreviousScene = false;
        backgroundSprite.enabled = false;
        AudioListener.volume = 1f;
    }
}
