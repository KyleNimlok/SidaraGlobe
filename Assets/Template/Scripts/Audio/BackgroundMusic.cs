using Nimlok.AudioManager;
using UnityEngine;

public class BackgroundMusic : MonoBehaviour
{
  [SerializeField] private bool disableMusic;
  [SerializeField] private AudioData menuMusic;
  [SerializeField] private AudioData gameMusic;

  private void Start()
  {
    TriggerMenuMusic();
  }

  public void TriggerGameMusic()
  {
    if (disableMusic)
      return;
    
    AudioManager.instance.PlayClip( AudioMixerTypes.Music, gameMusic);
  }

  public void StopMusic()
  {
    AudioManager.instance.StopClip(AudioMixerTypes.Music);
  }
  
  public void TriggerMenuMusic()
  {
    if (disableMusic)
      return;
    
    AudioManager.instance.PlayClip( AudioMixerTypes.Music, menuMusic);
  }

  public void FadeMusic()
  {
    if (disableMusic)
      return;
    
    AudioManager.instance.FadeOutChannel(AudioMixerTypes.Music, 0.5f);
  }
}
