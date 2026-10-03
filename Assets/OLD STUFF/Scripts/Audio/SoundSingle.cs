using UnityEngine;

[CreateAssetMenu(fileName = "defaultSound", menuName = "Wrappers/Sound (Single)")]
public class SoundSingle : Sound
{
    [SerializeField] public AudioClip clip;
    [SerializeField] public float volumeMultiplier = 1;

    public override AudioClip GetClip(out float volMultiplier)
    {
        volMultiplier = volumeMultiplier;
        return clip;
    }

}
