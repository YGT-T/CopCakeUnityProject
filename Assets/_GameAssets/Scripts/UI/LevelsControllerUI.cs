using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Zenject;
using MaskTransitions;

public class LevelsControllerUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Button _policeLevelButton;
    [SerializeField] private Button _ambulansLevelButton;
    [SerializeField] private Button _mainMenuButton;

    private AudioManager _audioManager;

    [Inject]
    private void ZenjectSetup(AudioManager audioManager) 
    {
        _audioManager = audioManager;
    }

    private void Awake() 
    {
        _policeLevelButton.onClick.AddListener(OnPoliceLevelButtonClick);
        _ambulansLevelButton.onClick.AddListener(OnAmbulansLevelButtonClick);
        _mainMenuButton.onClick.AddListener(OnMainMenuButtonClick);
    }

    private void OnPoliceLevelButtonClick()
    {
        _audioManager.Play(SoundType.TransitionSound);
        LoadScene(Consts.SceneNames.PoliceLevel_SCENE);
    }

    private void OnAmbulansLevelButtonClick()
    {
        _audioManager.Play(SoundType.TransitionSound);
        LoadScene(Consts.SceneNames.AmbulansLevel_SCENE);
    }

    private void OnMainMenuButtonClick()
    {
        _audioManager.Play(SoundType.TransitionSound);
        LoadScene(Consts.SceneNames.MENU_SCENE);
    }

    private void LoadScene(string sceneName)
    {
        if (TransitionManager.Instance != null)
        {
            TransitionManager.Instance.LoadLevel(sceneName);
        }
        else
        {
            SceneManager.LoadScene(sceneName);
        }
    }
}
