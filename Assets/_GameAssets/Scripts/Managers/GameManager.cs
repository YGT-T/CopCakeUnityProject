using System;
using System.Collections;
using UnityEngine;
using Zenject;

public class GameManager : MonoBehaviour
{
    public event Action<GameState> OnGameStateChanged;

    [Header("References")]
    [SerializeField] private GameObject _fightingParticles;
    [SerializeField] private AudioSource _sirenAudioSource;

    [Header("Settings")]
    [SerializeField] private float _delay = 1f;

    private int _currentThiefCount;
    private int _maxThiefCount;
    private GameState _currentGameState;

    private ThiefCounterUI _thiefCounterUI;
    private WinLoseUI _winLoseUI;
    private AudioManager _audioManager;
    private BackgroundMusic _backgroundMusic;

    [Inject]
    private void ZenjectSetup(ThiefCounterUI thiefCounterUI, WinLoseUI winLoseUI, 
        AudioManager audioManager, BackgroundMusic backgroundMusic)
    {
        _thiefCounterUI = thiefCounterUI;
        _winLoseUI = winLoseUI;
        _audioManager = audioManager;
        _backgroundMusic = backgroundMusic;
    }

    private void Start() 
    {
        _maxThiefCount = 5;
    }

    private void OnEnable() 
    {
        ChangeGameState(GameState.CutScene);
        _backgroundMusic.PlayBackgroundMusic(true);
    }

    public void ChangeGameState(GameState gameState)
    {
        OnGameStateChanged?.Invoke(gameState);
        _currentGameState = gameState;
        Debug.Log($"Game State: {gameState}");

        if (_sirenAudioSource != null)
        {
            if (gameState == GameState.Play || gameState == GameState.Resume)
            {
                _sirenAudioSource.mute = false;
                if (!_sirenAudioSource.isPlaying) _sirenAudioSource.Play();
            }
            else
            {
                _sirenAudioSource.mute = true;
            }
        }
        
    }



    private IEnumerator OnGameOver(Transform playerTransform, bool isCaught)
    {
        yield return new WaitForSeconds(_delay);
        Instantiate(_fightingParticles, playerTransform.position, _fightingParticles.transform.rotation);
        ChangeGameState(GameState.GameOver);
        _winLoseUI.OnGameOver();
        if(isCaught) _audioManager.Play(SoundType.CaughtSound);
    }

    public void PlayGameOver(Transform playerTransform, bool isCaught)
    {
        StartCoroutine(OnGameOver(playerTransform, isCaught));
    }

    public void OnThiefCollected()
    {
        _currentThiefCount++;
        _thiefCounterUI.SetThiefCounterText(_currentThiefCount,  _maxThiefCount);

        if(_currentThiefCount == _maxThiefCount)
        {
            ChangeGameState(GameState.GameOver);
            _thiefCounterUI.SetThiefCompleted();
            _winLoseUI.OnGameWin();
        }
    }

    public int GetCurrentThiefCount()
    {
        return _currentThiefCount;
    }

    public GameState GetCurrentGameState()
    {
        return _currentGameState;
    }
}
