using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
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

    public AudioSource die;
    public AudioSource move;




    public void PlaySound(AudioSource audio)
    {
        audio.Stop();
        audio.Play();
    }
}
