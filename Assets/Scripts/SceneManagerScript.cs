
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneManagerScript : MonoBehaviour
{
    public void BackBtnClicked()
    {
        StartCoroutine(PlaySoundAndLoadScene());
    }

    private IEnumerator PlaySoundAndLoadScene()
    {
        // Use the new PlayButtonClick() method
        AudioManagerScript.Instance.PlayButtonClick();

        yield return new WaitForSeconds(AudioManagerScript.Instance.buttonClickSound.length);

        AudioManagerScript.Instance.PlayMusic(AudioManagerScript.Instance.mainMenuMusic);
        SceneManager.LoadScene("MainScreenScene");
    }
}