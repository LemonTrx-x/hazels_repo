using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadScene : MonoBehaviour
{
    public GameObject loadingPanel;
    public Image bar;

    void Start()
    {
        if (loadingPanel != null) loadingPanel.SetActive(false);
    }

    public void OnLoadScene(int newScene)
    {
        //No SFX here: it’s already played by the button that starts the transition
        if (loadingPanel != null) loadingPanel.SetActive(true);
        if (bar != null) bar.fillAmount = 0f;

        StartCoroutine(Loading(newScene)); //It charges even if the panel or the bar is missing
    }

    IEnumerator Loading(int scene)
    {
        Application.backgroundLoadingPriority = ThreadPriority.High; //Faster charging

        AsyncOperation operation = SceneManager.LoadSceneAsync(scene);
        operation.allowSceneActivation = false;

        // Progress only goes up to 0.9 -> we normalise it to 0..1
        while (operation.progress < 0.9f)
        {
            if (bar != null) bar.fillAmount = operation.progress / 0.9f;
            yield return null;
        }

        if (bar != null) bar.fillAmount = 1f;
        yield return null; //A frame so that the bar appears full

        Application.backgroundLoadingPriority = ThreadPriority.Normal;
        operation.allowSceneActivation = true;
    }
}