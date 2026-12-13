using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class PlayerStateUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RectTransform _boosterSpeedTransform;
    [SerializeField] private RectTransform _boosterSlowTransform;

    [Header("Images")]
    [FormerlySerializedAs("_goldBoosterWheatImage")]
    [SerializeField] private Image _speedBoosterIconImage;
    [FormerlySerializedAs("_rottenBoosterWheatImage")]
    [SerializeField] private Image _slowBoosterIconImage;

    [Header("Settings")]
    [SerializeField] private float _moveDuration;
    [SerializeField] private Ease _moveEase;

    public RectTransform GetBoosterSpeedTransform => _boosterSpeedTransform;
    public RectTransform GetBoosterSlowTransform => _boosterSlowTransform;
    public Image GetSpeedBoosterIconImage => _speedBoosterIconImage;
    public Image GetSlowBoosterIconImage => _slowBoosterIconImage;

    private IEnumerator SetBoosterUserInterfaces(RectTransform activeTransform, Image boosterImage, Image iconImage,
        Sprite activeSprite, Sprite passiveSprite, Sprite activeIconSprite, Sprite passiveIconSprite, float duration)
    {
        if (boosterImage != null) boosterImage.sprite = activeSprite;
        if (iconImage != null) iconImage.sprite = activeIconSprite;
        if (activeTransform != null) activeTransform.DOAnchorPosX(25f, _moveDuration).SetEase(_moveEase);
        yield return new WaitForSeconds(duration);
        if (boosterImage != null) boosterImage.sprite = passiveSprite;
        if (iconImage != null) iconImage.sprite = passiveIconSprite;
        if (activeTransform != null) activeTransform.DOAnchorPosX(90f, _moveDuration).SetEase(_moveEase);
    }

    public void PlayBoosterUIAnimations(RectTransform activeTransform, Image boosterImage, Image iconImage,
        Sprite activeSprite, Sprite passiveSprite, Sprite activeIconSprite, Sprite passiveIconSprite, float duration)
    {
        StartCoroutine(SetBoosterUserInterfaces(activeTransform, boosterImage, iconImage, activeIconSprite,
            passiveIconSprite, activeSprite, passiveSprite, duration));
    }
}
