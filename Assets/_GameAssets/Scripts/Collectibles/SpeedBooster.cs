using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Zenject;

public class SpeedBooster : MonoBehaviour, ICollectible
{
    [Header("References")]
    [FormerlySerializedAs("_wheatDesignSO")]
    [SerializeField] private BoosterSO _BoosterSO;

    [Header("Settings")]
    [SerializeField] private float _movementIncreaseSpeed;


    private RectTransform _playerBoosterTransform;
    private Image _playerBoosterImage;
    private GameObject _particlesPrefab;
    private GameObject _hitParticlesPrefab;
    private float _particlesDestroyDuration;
    private float _resetBoostDuration;
    private float _hitParticlesDestroyDuration;
    private Sprite _activeSprite;
    private Sprite _passiveSprite;
    private Sprite _activeIconSprite;
    private Sprite _passiveIconSprite;

    private PrometeoCarController _playerController;
    private PlayerStateUI _playerStateUI;
    private CameraShake _cameraShake;
    private AudioManager _audioManager;

    [Inject]
    private void ZenjectSetup(PrometeoCarController playerController, PlayerStateUI playerStateUI,
        [Inject(Optional = true)] CameraShake cameraShake, AudioManager audioManager)
    {
        _playerController = playerController;
        _playerStateUI = playerStateUI;
        _cameraShake = cameraShake;
        _audioManager = audioManager;
    }

    private void Awake() 
    {
        _playerBoosterTransform = _playerStateUI.GetBoosterSpeedTransform;
        if (_playerBoosterTransform != null)
        {
            _playerBoosterImage = _playerBoosterTransform.GetComponent<Image>();
        }
        InitializeSO();
    }

    public void InitializeSO()
    {
        _particlesPrefab = _BoosterSO.ParticlesPrefab;
        _hitParticlesPrefab = _BoosterSO.HitParticlesPrefab;
        _particlesDestroyDuration = _BoosterSO.ParticlesDestroyDuration;
        _resetBoostDuration = _BoosterSO.ResetBoostDuration;
        _hitParticlesDestroyDuration = _BoosterSO.HitParticlesDestroyDuration;
        _activeSprite = _BoosterSO.ActiveSprite;
        _passiveSprite = _BoosterSO.PassiveSprite;
        _activeIconSprite = _BoosterSO.ActiveIconSprite;
        _passiveIconSprite = _BoosterSO.PassiveIconSprite;
    }

    public void Collect()
    {
        _playerController.StartCoroutine(ApplyAccelerationBoost(_resetBoostDuration));
        if (_playerBoosterTransform != null && _playerBoosterImage != null && _playerStateUI != null)
        {
            _playerStateUI.PlayBoosterUIAnimations(_playerBoosterTransform, _playerBoosterImage, _playerStateUI.GetSpeedBoosterIconImage, 
                _activeIconSprite, _passiveIconSprite, _activeSprite, _passiveSprite, _resetBoostDuration);
        }
        
        _cameraShake?.ShakeCamera(0.5f, 0.5f);

        _audioManager.Play(SoundType.PickupGoodSound);

        Destroy(gameObject);
    }

    public void PlayParticle(Transform playerTransform)
    {
        GameObject particleInstance = 
            Instantiate(_particlesPrefab, playerTransform.position, _particlesPrefab.transform.rotation);

        particleInstance.transform.parent = playerTransform;

        Destroy(particleInstance, _particlesDestroyDuration);
    }

    public void PlayHitParticle(Transform playerTransform)
    {
        Vector3 offset = new Vector3(0f, 0.7f, 0f);

        GameObject particleInstance = 
            Instantiate(_hitParticlesPrefab, playerTransform.position + offset, _hitParticlesPrefab.transform.rotation);

        particleInstance.transform.parent = playerTransform;

        Destroy(particleInstance, _hitParticlesDestroyDuration);
    }

    private System.Collections.IEnumerator ApplyAccelerationBoost(float duration)
    {
        int originalAcceleration = _playerController.accelerationMultiplier;
        _playerController.accelerationMultiplier = originalAcceleration * 2;
        yield return new WaitForSeconds(duration);
        _playerController.accelerationMultiplier = originalAcceleration;
    }
}
