using UnityEngine;

public class MusicPlayer : MonoBehaviour
{
    [SerializeField] private AudioClip levelMusic;

    private void Start()
    {
        if (SoundManager.instance == null)
        {
            // Load and create SoundManager from Resources folder
            GameObject soundManager = Instantiate(Resources.Load<GameObject>("SoundManager"));
            Debug.Log("SoundManager created from Resources!");
        }

        SoundManager.instance.PlayMusic(levelMusic);
    }
}