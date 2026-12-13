using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "BoosterSO", menuName = "ScriptableObjects/BoosterSO")]
public class BoosterSO : ScriptableObject
{
    [SerializeField] private GameObject particlesPrefab;
    [SerializeField] private GameObject hitParticlesPrefab;
    [SerializeField] private float particlesDestroyDuration;
    [SerializeField] private float resetBoostDuration;
    [SerializeField] private float hitParticlesDestroyDuration;
    [SerializeField] private Sprite activeSprite;
    [SerializeField] private Sprite passiveSprite;
    [FormerlySerializedAs("activeWheatSprite")]
    [SerializeField] private Sprite activeIconSprite;
    [FormerlySerializedAs("passiveWheatSprite")]
    [SerializeField] private Sprite passiveIconSprite;

    public GameObject ParticlesPrefab => particlesPrefab;
    public GameObject HitParticlesPrefab => hitParticlesPrefab;
    public float ParticlesDestroyDuration => particlesDestroyDuration;
    public float ResetBoostDuration => resetBoostDuration;
    public float HitParticlesDestroyDuration => hitParticlesDestroyDuration;
    public Sprite ActiveSprite => activeSprite;
    public Sprite PassiveSprite => passiveSprite;
    public Sprite ActiveIconSprite => activeIconSprite;
    public Sprite PassiveIconSprite => passiveIconSprite;
}
