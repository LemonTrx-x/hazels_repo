using System.Collections;
using UnityEngine;

public class FadeInOut : MonoBehaviour
{
    [SerializeField] float transitionTime = 1f;
    public Animator transitionAnimator;
    public LoadScene loadScene;

    bool isTransitioning;

    void Awake()
    {
        //The animation should play even when the game is paused (timeScale = 0)
        if (transitionAnimator != null) transitionAnimator.updateMode = AnimatorUpdateMode.UnscaledTime;
    }

    public void GoToScene(int sceneIndex)
    {
        if (isTransitioning) return;
        StartCoroutine(SceneLoad(sceneIndex));
    }

    public void CloseGame()
    {
        if (isTransitioning) return;
        StartCoroutine(ExitGame());
    }

    IEnumerator SceneLoad(int sceneIndex)
    {
        isTransitioning = true;

        transitionAnimator.SetTrigger("StartTransition");
        yield return new WaitForSecondsRealtime(transitionTime);

        Time.timeScale = 1f; //The new scene doesn’t start out frozen
        loadScene.OnLoadScene(sceneIndex);
    }

    IEnumerator ExitGame()
    {
        isTransitioning = true;
        Time.timeScale = 1f;

        transitionAnimator.SetTrigger("StartTransition");
        yield return new WaitForSecondsRealtime(transitionTime);

        Debug.Log("You closed the game");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
        Application.Quit();
    }
}