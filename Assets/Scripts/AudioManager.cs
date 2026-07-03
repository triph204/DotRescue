using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    public AudioSource die;
    public AudioSource move;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            return;
        }
        else
        {
            Destroy(gameObject);
        }
    }

   
    public void PlaySound(AudioSource audio)
    {
        audio.Stop();
        audio.Play();
    }
}
