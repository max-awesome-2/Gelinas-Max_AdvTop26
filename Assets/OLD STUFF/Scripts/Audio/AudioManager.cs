using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System.Linq;
using UnityEngine.Audio;
using Unity.VisualScripting;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    // the string to retrieve audio files from
    public string rawAudioFileFolderName = "Audio/RawAudio";
    public string processedAudioFileFolderName = "Audio/ProcessedAudio";

    // basically,there's one folder for raw audio and one folder for Sound instances that have already been created
    // since it's cumbersome to make a new Sound instance for every single sound, the ones that need to have certain stuff manually edited (e.g. volume)
    // will have their own Sound instances made and placed in ProcessedAudio, while the rest of the files are taken straight from RawAudio and automatically processed into
    // Sound instances

    private AudioMixer masterMixer;

    public static AudioManager instance;

    [System.Serializable]
    public class NameSourcePair
    {
        public string sourceName;
        public AudioSource source;
    }

    [System.Serializable]
    public class NameSoundPair
    {
        public string soundName;
        public string sound;
    }

    public static List<NameSoundPair> allSounds;
    private Dictionary<string, Sound> soundDict;

    public class PlaySoundInfo
    {
        public string soundName;
        public float volumeRatio;
        public GameObject target;
        public float spatialBlend = 1;
        public float lifeTime = 1.5f;
        public string mixerGroup = "SFX";
        public float pitch = 100;
        public bool parent;

        public PlaySoundInfo(string soundName, float volumeRatio = 1, GameObject target = null, float spatialBlend = 1, float lifeTime = 1.5f, string mixerGroup = "SFX", float pitch = 100, bool parent = true)
        {
            this.soundName = soundName;
            this.volumeRatio = volumeRatio;
            this.target = target;
            this.spatialBlend = spatialBlend;
            this.lifeTime = lifeTime;
            this.mixerGroup = mixerGroup;
            this.pitch = pitch;
            this.parent = parent;
        }
    }

    private List<PlaySoundInfo> soundsToPlayInfo;
    private List<string> soundsThisFrame;

    private Spawner spawner;

    // audio player reserved for bgm tracks
    //public AudioSource musicPlayer;
    public List<NameSourcePair> loopPlayers;

    private Dictionary<string, AudioSource> loopPlayersDict;

    public void SetPooler()
    {
        spawner = Spawner.instance;
    }

    private void Awake()
    {

        instance = this;

        masterMixer = Resources.Load<AudioMixer>("Audio/MasterMixer");

    }

    // Start is called before the first frame update
    void Start()
    {
        spawner = Spawner.instance;

        soundsToPlayInfo = new List<PlaySoundInfo>();
        soundsThisFrame = new List<string>();

        soundDict = new Dictionary<string, Sound>();

        loopPlayersDict = new Dictionary<string, AudioSource>();

        foreach (NameSourcePair pair in loopPlayers)
        {
            loopPlayersDict.Add(pair.sourceName, pair.source);
        }

        Sound[] processedSounds = Resources.LoadAll<Sound>(processedAudioFileFolderName);

        foreach (Sound s in processedSounds)
        {
            if (!soundDict.ContainsKey(s.name))
            {
                soundDict.Add(s.name, s);
            }
        }

        AudioClip[] rawClips = Resources.LoadAll<AudioClip>(rawAudioFileFolderName);

        SoundSingle sn;
        foreach (AudioClip c in rawClips)
        {
            sn = (SoundSingle)ScriptableObject.CreateInstance("SoundSingle");
            sn.clip = c;
            sn.name = c.name;
            if (!soundDict.ContainsKey(sn.name))
            {
                soundDict.Add(sn.name, sn);
            }
        }

    }


    // Update is called once per frame
    public void SetTrackVolume(string floatName, float volumePercent)
    {
        // the value in the log has to be between 0 and 1
        masterMixer.SetFloat(floatName, Mathf.Log10(Mathf.Clamp(volumePercent / 100, 0.0001f, 1f)) * 20);
    }

    public static void PlaySound(string soundName, float volumeRatio = 1, GameObject target = null, float spatialBlend = 0, float lifeTime = 1.5f, string mixerGroup = "SFX", float pitch = 100, bool parent = true)
    {
        instance.RequestSound(new PlaySoundInfo(soundName, volumeRatio, target, spatialBlend, lifeTime, mixerGroup, pitch, parent));

    }

    public void RequestSound(PlaySoundInfo inf)
    {
        if (inf == null) return;
        if (!soundsThisFrame.Contains(inf.soundName))
        {
            soundsThisFrame.Add(inf.soundName);
            soundsToPlayInfo.Add(inf);
        }
    }




    public LTDescr FadeMusicOut(string source = "BGM", float fadeTime = 1f, string fadeInNew = "")
    {
        AudioSource musicPlayer = loopPlayersDict[source];
        LeanTween.cancel(musicPlayer.gameObject);
        return LeanTween.value(musicPlayer.volume, 0, fadeTime).setOnUpdate((float val) =>
        {
            musicPlayer.volume = val;
        });/*.setOnComplete(() =>
        {
            if (!fadeInNew.Equals(""))
            {
                Sound music = soundDict[fadeInNew];
                musicPlayer.volume = music.volume;
                musicPlayer.clip = music.clip;
                musicPlayer.Play();
            }
        });*/


    }

    public void FadeMusicIn(string source, float volume, float fadeTime = 1f)
    {
        AudioSource musicPlayer = loopPlayersDict[source];
        LeanTween.cancel(musicPlayer.gameObject);
        LeanTween.value(musicPlayer.volume, volume, fadeTime).setOnUpdate((float val) =>
        {
            musicPlayer.volume = val;
        });
    }

    public void StopMusic(string source = "BGM")
    {
        loopPlayersDict[source].Stop();
    }

    public void StopAllMusic()
    {
        foreach(string key in loopPlayersDict.Keys)
        {
            loopPlayersDict[key].Stop();
        }
    }

    public void PlayMusic(string trackName, float volRatio, string source = "BGM")
    {
        AudioSource musicPlayer = loopPlayersDict[source];

        if (!soundDict.ContainsKey(trackName))
        {
            Debug.LogError("Track not found!");
            return;
        }

        Sound sound = soundDict[trackName];
        musicPlayer.Stop();

        musicPlayer.clip = sound.GetClip(out float extraVolRatio);
        musicPlayer.volume = volRatio * extraVolRatio;
        //musicPlayer.outputAudioMixerGroup = masterMixer.FindMatchingGroups("BGM")[0];
        musicPlayer.loop = true;
        musicPlayer.Play();
    }


    public void PlaySoundLocal(PlaySoundInfo inf)
    {
        // instantiate a single audio source object and play the sound on it, parenting it to this object
        // if a target object is specified parent it to that object instead


        if (!soundDict.ContainsKey(inf.soundName))
        {
            Debug.LogError("Sound effect not found! Soundname: " + inf.soundName);
            return;
        }


        Sound sound = soundDict[inf.soundName];

        Transform soundParent = transform;
        if (inf.target != null && inf.parent)
            soundParent = inf.target.transform;

        GameObject obj = null;
     
        obj = spawner.GetFromPool("AudioSourceObject");
        obj.transform.position = soundParent.position;

        AudioClip soundClip = sound.GetClip(out float soundVolume);
        float clipLength = soundClip.length;
        obj.GetComponent<AudioSourceObject>().Init(clipLength);
        
        obj.transform.parent = soundParent;

        AudioSource source = obj.GetComponent<AudioSource>();

        source.clip = soundClip;
        source.volume = soundVolume * inf.volumeRatio;

        AudioMixerGroup a = masterMixer.FindMatchingGroups(inf.mixerGroup)[0];
        source.outputAudioMixerGroup = a;

        source.gameObject.name = sound.name;

        float sp = inf.target == null ? 0 : 1;

        source.spatialBlend = sp;

        if (inf.target != null)
        {
            source.rolloffMode = AudioRolloffMode.Linear;
            source.maxDistance = 20;
            source.minDistance = 5;
            obj.transform.position = inf.target.transform.position;
        }

        source.Play();

    }

    private void Update()
    {
        if (soundsToPlayInfo.Count > 0)
        {
            foreach (PlaySoundInfo inf in soundsToPlayInfo)
            {
                PlaySoundLocal(inf);
            }
            soundsToPlayInfo = new List<PlaySoundInfo>();
            soundsThisFrame = new List<string>();
        }


    }

    private float maxFDVol = -20, minFDVol = -60; // TODO: get this from options menu

    public void OnFocus(bool focus, float time)
    {
        LeanTween.cancel(gameObject);

        float startVol;
        masterMixer.GetFloat("FDSFXVolume", out startVol);

        LeanTween.value(gameObject, startVol, focus ? maxFDVol : minFDVol, time).setOnUpdate((float val) =>
        {
            masterMixer.SetFloat("FDSFXVolume", val);
        }).setOnComplete(() =>
        {
            if (!focus) masterMixer.SetFloat("FDSFXVolume", -80);
        });
    }
}
