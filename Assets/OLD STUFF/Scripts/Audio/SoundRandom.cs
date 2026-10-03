using UnityEngine;

[CreateAssetMenu(fileName = "defaultSoundRandom", menuName = "Wrappers/Sound (Random From List)")]
public class SoundRandom : Sound
{
    [Tooltip("Audio clips. When this sound is played, clips from this list and the below list will be combined into a pool and a random sound will be chosen from the pool to be played.")]
    [SerializeField] AudioClip[] rawClips;
    [SerializeField] SoundSingle[] sounds;

    public override AudioClip GetClip(out float volRatio)
    {

        int total = rawClips.Length + sounds.Length;
        int select = Random.Range(0, total);

        bool isRawClip = select < rawClips.Length;

        float v = 1;

        AudioClip c;

        if (!isRawClip)
        {
            SoundSingle s = sounds[select - rawClips.Length];
            c = s.GetClip(out volRatio);

        } else
        {
            c = rawClips[select];
            volRatio = 1f;
        }

        return c;
    }
}
