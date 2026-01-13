using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Rendering;
public class AudioManager : MonoBehaviour
{

    [System.Serializable]
    public class ClassIntroClip
    {
        public CardBase.CardClass characterClass;
        public AudioClip clip;
        [Range(0f, 1f)]
        public float volume;
    }
    [System.Serializable]
    public class SFXClip
    {
        public SFXType type;
        public AudioClip clip;
        [Range(0f, 1f)]
        public float volume = 1f;
    }


    public static AudioManager Instance;

    [Header("Audio Sources")]
    public AudioSource musicSource;
    public AudioSource sfxSource;

    [Header("Audio Clips")]
    public AudioClip clickSound;

    [Range(0f, 1f)] public float clickVolume = 0.5f;
    public AudioClip defaultMusic;

    [Range(0f, 1f)] public float defaultMusicOverrideVolume = 0.5f;
    public AudioClip battleMusic;

    [Range(0f, 1f)] public float battleMusicOverrideVolume = 0.1f;

    public AudioClip fireworks;

    [Header("Class Intro Clips (with volume)")]
    public ClassIntroClip[] classIntros;
    private Dictionary<CardBase.CardClass, ClassIntroClip> classIntroDict;

    [Header("General SFX Clips")]
    public SFXClip[] sfxClips;
    private Dictionary<SFXType, SFXClip> sfxDict;

    [Header("Default Volume Levels")]
    [Range(0f, 1f)] public float defaultMusicVolume = 0.5f;
    [Range(0f, 1f)] public float defaultSFXVolume = 0.5f;

    private void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            BuildClassIntroLibrary();
            BuildSFXLibrary();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        PlayMusic(defaultMusic);
    }

    private void Update()
    {
        musicSource.volume = GetCurrentMusicVolume();
    }

    private float GetCurrentMusicVolume()
    {
        if (musicSource.clip == battleMusic)
            return battleMusicOverrideVolume;
        else if (musicSource.clip == defaultMusic)
            return defaultMusicOverrideVolume;
        else
            return defaultMusicVolume;
    }



    // Play SFX
    public void PlayClickSound()
    {
        sfxSource.PlayOneShot(clickSound, clickVolume);
    }

    public void PlaySFX(SFXType type)
    {
        if (sfxDict.TryGetValue(type, out var sfx))
        {
            if (sfx.clip != null)
            {
                sfxSource.PlayOneShot(sfx.clip, sfx.volume);
            }
        }
        else
        {
            Debug.LogWarning($"No SFX clip for type: {type}");
        }
    }


    // Play music
    public void PlayMusic(AudioClip music)
    {
        if (musicSource.clip == music)
            return;

        if (musicSource.clip == battleMusic)
        {
            musicSource.volume = battleMusicOverrideVolume;
        }
        else
        {
            musicSource.volume = defaultMusicOverrideVolume;
        }

        musicSource.Stop();
        musicSource.clip = music;
        musicSource.Play();
    }

    private void BuildClassIntroLibrary()
    {
        classIntroDict = new Dictionary<CardBase.CardClass, ClassIntroClip>();
        foreach (var intro in classIntros)
        {
            if (!classIntroDict.ContainsKey(intro.characterClass))
            {
                classIntroDict.Add(intro.characterClass, intro);
            }
        }
    }
    private void BuildSFXLibrary()
    {
        sfxDict = new Dictionary<SFXType, SFXClip>();
        foreach (var sfx in sfxClips)
        {
            if (!sfxDict.ContainsKey(sfx.type))
            {
                sfxDict.Add(sfx.type, sfx);
            }
            else
            {
                Debug.LogWarning($"Duplicate SFX type: {sfx.type}");
            }
        }
    }




    public void PlayIntro(CardBase.CardClass characterClass)
    {
        if (classIntroDict.TryGetValue(characterClass, out ClassIntroClip intro))
        {
            if (intro.clip != null)
                sfxSource.PlayOneShot(intro.clip, intro.volume);
        }
        else
        {
            Debug.LogWarning($"No intro clip for class: {characterClass}");
        }
    }


}

public enum SFXType
{
    Summon,
    DeathExplosion,
    PlayerHealed,
    Enrage,
    ShieldDepleted,
    PlayerDamage,
    MonsterDamage,
    Fizzle,
    ShieldApplied,
    Nerf,
    Buff,
    Death,
    Fireworks,
    AttackDeclared,
    Pigeon,
    Assassin,
    SpellBuff,
    Absorbed,
    DrawsModified,
    // Add more as needed
}