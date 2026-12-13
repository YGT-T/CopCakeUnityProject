using DG.Tweening;
using TMPro;
using UnityEngine;
using Zenject;

public class PlayerInteractUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CanvasGroup _interactObjectCanvasGroup;
    [SerializeField] private TMP_Text _interactText;

    [Header("Settings")]
    [SerializeField] private float _fadeDuration = 0.5f;

    private PlayerInteractionController _playerInteractionController;
    private GameManager _gameManager;
    private bool _isShowing;

    [Inject]
    private void ZenjectSetup(PlayerInteractionController playerInteractionController,
        GameManager gameManager)
    {
        _playerInteractionController = playerInteractionController;
        _gameManager = gameManager;
    }

    private void Update() 
    {
        if(_gameManager.GetCurrentGameState() != GameState.Play 
            && _gameManager.GetCurrentGameState() != GameState.Resume) { return; }

        IInteractable interactable = _playerInteractionController.GetInteractableObject();
        if(interactable != null)
        {
            if (!_isShowing)
            {
                ShowInteractObject(interactable);
            }
            _interactText.text = interactable.GetInteractText();
        }
        else
        {
            if (_isShowing)
            {
                HideInteractObject();
            }
        } 
    }

    private void ShowInteractObject(IInteractable interactable)
    {
        _isShowing = true;
        _interactObjectCanvasGroup.DOKill();
        _interactObjectCanvasGroup.DOFade(1f, _fadeDuration);
    }

    private void HideInteractObject()
    {
        _isShowing = false;
        _interactObjectCanvasGroup.DOKill();
        _interactObjectCanvasGroup.DOFade(0f, _fadeDuration);
    }
}
