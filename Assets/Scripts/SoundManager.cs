using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;

    [SerializeField] AudioClip mainMusic, battleMusic, deathMusic;
    public AudioSource srce;

    void Awake()
    {
        if (instance == null) instance = this;

        srce = GetComponent<AudioSource>();
        srce.clip = mainMusic;
        srce.Play();
    }

    public void PlayClip(AudioSource source, AudioClip clip, float vol = 0.8f, float ptch = 1)
    {
        source.volume = vol;
        source.pitch = ptch;
        source.clip = clip;
        source.Play();
    }

    public void SwitchMusic(string phase)
    {
        if (phase == "main") srce.clip = mainMusic;
        else if (phase == "battle") srce.clip = battleMusic;
        else if (phase == "death") srce.clip = deathMusic;
        else Debug.LogError("Wrong string used");

        srce.Play();
    }
}
