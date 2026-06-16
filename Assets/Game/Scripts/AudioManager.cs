using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    [SerializeField] private AudioMixerGroup _mixer;
    
    [SerializeField] private AudioSource _coinAudioSound;
    [SerializeField] private AudioSource _shotAudioSound;
    [SerializeField] private AudioSource _leveUpAudioSound;

    [SerializeField] private AudioClip _coinAudioClip;
    [SerializeField] private AudioClip _shotAudioClip;
    [SerializeField] private AudioClip _levelUpAudioClip;

    [SerializeField] private Slider[] _sliders;

    private bool _enabled = true;

    private void Start()
    {
        for (int i = 0; i <_sliders.Length; i++)
            _sliders[i].value = 1f;
    }

    public void PlayCoinSound()
    {
        if (_coinAudioSound == null || _coinAudioClip == null) return;

            _coinAudioSound.PlayOneShot(_coinAudioClip);
    }

    public void PlayShotSound()
    {
        if (_shotAudioSound == null || _shotAudioClip == null) return;

            _shotAudioSound.PlayOneShot(_shotAudioClip);
    }

    public void PlayLevelUpSound()
    {
        if (_leveUpAudioSound == null || _levelUpAudioClip == null) return;

            _leveUpAudioSound.PlayOneShot(_levelUpAudioClip);
    }

    public void StopAllSounds()
    {
        if (_enabled)
        {
            _mixer.audioMixer.SetFloat("MasterVolume", -80);
            _enabled = false;
        }
        else
        {
            _mixer.audioMixer.SetFloat("MasterVolume", 0);
            _enabled = true;
        }
    }
   
    public void ChangeButtonsVolume(float volume)
    {
        _mixer.audioMixer.SetFloat("ButtonsVolume", Mathf.Lerp(-80, 0, volume));
    }

    public void ChangeBackgroundVolume(float volume)
    {
        _mixer.audioMixer.SetFloat("Background", Mathf.Lerp(-80, 0, volume));
    }

    public void ChangeMasterVolume(float volume)
    {
        _mixer.audioMixer.SetFloat("MasterVolume", Mathf.Lerp(-80, 0, volume));
    }
}