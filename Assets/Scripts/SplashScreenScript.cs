
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using Unity.VisualScripting;

public class SplashScreenScript : MonoBehaviour
{
    public float splashDuration = 5.0f;
    

    void Start()
    {
        // Play splash screen sound effect
        AudioManagerScript.Instance.PlayMusic(AudioManagerScript.Instance.splashMusic);
        StartCoroutine(LoadMainMenuScene());
    }

    private IEnumerator LoadMainMenuScene()
    {
        yield return new WaitForSeconds(splashDuration);

        SceneManager.LoadScene("MainScreenScene");
        AudioManagerScript.Instance.PlayMusic(AudioManagerScript.Instance.mainMenuMusic);
       
    }
}