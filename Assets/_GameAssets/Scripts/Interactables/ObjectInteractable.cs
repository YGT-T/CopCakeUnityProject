using UnityEngine;
using Zenject;

public class ObjectInteractable : MonoBehaviour, IInteractable
{
    [Header("Settings")]
    [SerializeField] private string _interactText;
    [SerializeField] private string _speechText;

    private ChatBubbleUI _chatBubbleUI;
    private Animator _animator;
    private GameManager _gameManager;

    [Inject]
    private void ZenjectSetup(ChatBubbleUI chatBubbleUI, GameManager gameManager)
    {
        _chatBubbleUI = chatBubbleUI;
        _gameManager = gameManager;
    }

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        if (_animator == null)
        {
            _animator = GetComponentInChildren<Animator>();
        }
        if (_animator == null)
        {
            _animator = GetComponentInParent<Animator>();
        }
    }

    public string GetInteractText()
    {
        return _interactText;
    }

    public Transform GetTransform()
    {
        return transform;
    }

    public void Interact(Transform interactorTransform)
    {
        _gameManager.OnThiefCollected();
        _chatBubbleUI.PlayChatBubbleAnimation(_speechText);
        if (_animator != null)
        {
            _animator.SetBool("Catched", true);
        }
        enabled = false;
    }
}
