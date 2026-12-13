using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using Zenject;

public class ThiefCounterUI : MonoBehaviour
{
    [Header("References")]
    [FormerlySerializedAs("_eggCounterText")]
    [FormerlySerializedAs("_ThiefCounterText")]
    [SerializeField] private TMP_Text _thiefCounterText;

    [Header("Settings")]
    [FormerlySerializedAs("_eggCounterColor")]
    [FormerlySerializedAs("_ThiefCounterColor")]
    [SerializeField] private Color _thiefCounterColor;
    [SerializeField] private float _colorDuration;
    [SerializeField] private float _scaleDuration;

    private RectTransform _thiefCounterRectTransform;

    private void Awake() 
    {
        _thiefCounterRectTransform = _thiefCounterText.gameObject.GetComponent<RectTransform>();    
    }

    public void SetThiefCounterText(int counter, int max)
    {
        _thiefCounterText.text = counter.ToString() +"/" + max.ToString();
    }

    public void SetThiefCompleted()
    {
        _thiefCounterText.DOColor(_thiefCounterColor, _colorDuration);

        _thiefCounterRectTransform.DOScale(1.2f, _scaleDuration).SetEase(Ease.OutBack);
    }
}
