using System;
using MaskTransitions;
using TextAnimation;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class WinPopup : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TMP_Text _timerText;
    [SerializeField] private Button _oneMoreButton;
    [SerializeField] private Button _mainMenuButton;
    [SerializeField] private TextAnimatorManager _textAnimatorManager;

    private TimerUI _timerUI;
    private AudioManager _audioManager;
    private BackgroundMusic _backgroundMusic;

    [Inject]
    private void ZenjectSetup(TimerUI timerUI, AudioManager audioManager, BackgroundMusic backgroundMusic)
    {
        _timerUI = timerUI;
        _audioManager = audioManager;
        _backgroundMusic = backgroundMusic;
    }

    private void OnEnable() 
    {
        SetTimerText();
        _audioManager.Play(SoundType.WinSound);
        _backgroundMusic.PlayBackgroundMusic(false);

        _oneMoreButton.onClick.AddListener(OnOneMoreButtonClicked);
        _mainMenuButton.onClick.AddListener(OnMainMenuButtonClicked);
    }

    private void OnMainMenuButtonClicked()
    {
        _oneMoreButton.interactable = false;
        _mainMenuButton.interactable = false;
        if (_textAnimatorManager != null)
        {
            Destroy(_textAnimatorManager.gameObject);
        }
        _audioManager.Play(SoundType.TransitionSound);
        if (TransitionManager.Instance != null)
        {
            TransitionManager.Instance.LoadLevel(Consts.SceneNames.MENU_SCENE);
        }
        else
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(Consts.SceneNames.MENU_SCENE);
        }
    }

    private void OnOneMoreButtonClicked()
    {
        _oneMoreButton.interactable = false;
        _mainMenuButton.interactable = false;
        if (_textAnimatorManager != null)
        {
            Destroy(_textAnimatorManager.gameObject);
        }
        _audioManager.Play(SoundType.ButtonClickSound);
        string currentSceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        if (TransitionManager.Instance != null)
        {
            TransitionManager.Instance.LoadLevel(currentSceneName);
        }
        else
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(currentSceneName);
        }
    }

    private void SetTimerText()
    {
        _timerText.text = _timerUI.GetFinalTime();
    }

    private void OnDisable() 
    {
        _oneMoreButton.onClick.RemoveListener(OnOneMoreButtonClicked);
        _mainMenuButton.onClick.RemoveListener(OnMainMenuButtonClicked);    
    }   
}
