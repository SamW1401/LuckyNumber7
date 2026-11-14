using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] AudioSource musicSource;
    [SerializeField] AudioSource SFXSource;

    public AudioClip BGM;
    public AudioClip bell;
    public AudioClip drink;
    public AudioClip glassBreak;
    public AudioClip buy;
    public AudioClip spin;

    private void Start()
    {
        musicSource.clip = BGM;
        musicSource.Play();
    }

     public void PlaySFX(AudioClip clip)
    {
        SFXSource.PlayOneShot(clip);
    }
}
