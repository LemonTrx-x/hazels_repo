using System.Collections;
using UnityEngine;

public class FadeInOut : MonoBehaviour
{
    [SerializeField] float transitionTime = 1f;
    public Animator transitionAnimator;
    public LoadScene loadScene;

    public void CloseGame()
    {
        Time.timeScale = 1;
        StartCoroutine(ExitGame());
    }

    public IEnumerator SceneLoad(int sceneIndex)
    {
        transitionAnimator.SetTrigger("StartTransition");
        yield return new WaitForSeconds(transitionTime);
        
        loadScene.OnLoadScene(sceneIndex);
    }
    
    public IEnumerator ExitGame()
    {
        transitionAnimator.SetTrigger("StartTransition");
        yield return new WaitForSeconds(transitionTime);
        
        Debug.Log("You closed the game");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
        
        Application.Quit();
    }
}