using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicManager : MonoBehaviour
{
    public AudioClip mainMenuMusic;
    public AudioClip gameMusic;
    public AudioClip winMusic;

    private AudioSource audioSource;

    private void Awake()
    {
        // Singleton pattern så vi kun har én MusicManager
        if (FindObjectsOfType<MusicManager>().Length > 1)
        {
            Destroy(gameObject);
            return;
        }

        DontDestroyOnLoad(gameObject);
        audioSource = GetComponent<AudioSource>();

        // Lyt efter sceneskift
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        switch (scene.name)
        {
            case "MainMenu":
                PlayMusic(mainMenuMusic);
                break;

            case "Game":
                PlayMusic(gameMusic);
                break;

            case "WinScreen":
                PlayMusic(winMusic);
                break;
        }
    }

    private void PlayMusic(AudioClip clip)
    {
        if (audioSource.clip == clip) return; // Already playing – undgå restart

        audioSource.clip = clip;
        audioSource.loop = true;
        audioSource.Play();
    }
}
