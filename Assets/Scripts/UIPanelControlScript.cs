using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIPanelControlScript : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject MainScreenPanel;
    public GameObject SettingPanel;
    public GameObject ShopPanel;

    [Header("Audio")]
    [SerializeField] private AudioClip clickSound;
    [SerializeField] private AudioClip gameplayMusic; // Add this for the next scene
    private AudioSource audioSource;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        // Initialize panels
        MainScreenPanel.SetActive(true);
        SettingPanel.SetActive(false);
        ShopPanel.SetActive(false);

        Debug.Log("Game Start!");
    }

    public void SettingBtnClicked()
    {
        SetActivePanel(SettingPanel);
        PlayButtonSound();
        Debug.Log("Setting Btn Clicked!");
    }

    public void ShopBtnClicked()
    {
        SetActivePanel(ShopPanel);
        PlayButtonSound();
        Debug.Log("Shop Btn Clicked!");
    }

    public void BackBtnClicked()
    {
        SetActivePanel(MainScreenPanel);
        PlayButtonSound();
        Debug.Log("Back btn Clicked!");
    }

    public void PlayBtnClicked()
    {
        StartCoroutine(LoadGameplayScene());
    }

    private void SetActivePanel(GameObject activePanel)
    {
        MainScreenPanel.SetActive(activePanel == MainScreenPanel);
        SettingPanel.SetActive(activePanel == SettingPanel);
        ShopPanel.SetActive(activePanel == ShopPanel);
    }

    private void PlayButtonSound()
    {
        if (clickSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(clickSound);
        }
    }

    

    private IEnumerator LoadGameplayScene()
    {
        // Play button SFX
        AudioManagerScript.Instance?.PlayButtonClick();

        // Stop current music
        AudioManagerScript.Instance?.StopMusic();

        // Wait for button SFX to finish
        yield return new WaitForSeconds(AudioManagerScript.Instance.buttonClickSound.length);

        // Load GamePlayScene
        AudioManagerScript.Instance.PlayMusic(AudioManagerScript.Instance.gamePlayMusic);
        SceneManager.LoadScene("GamePlayScene");
        
    }

}