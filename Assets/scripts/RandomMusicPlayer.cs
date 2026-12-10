using UnityEngine;

public class RandomMusicPlayer : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip[] musicTracks;
    public bool playOnStart = true;
    public bool autoPlayNext = true;
    private int lastIndex = -1;

    void Start()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        if (playOnStart && musicTracks.Length > 0)
        {
            PlayRandomTrack();
        }
    }

    void Update()
    {
        if (autoPlayNext && !audioSource.isPlaying && musicTracks.Length > 0 && audioSource.clip != null)
        {
            PlayRandomTrack();
        }
    }

    public void PlayRandomTrack()
    {

        int randomIndex = Random.Range(0, musicTracks.Length);
        if (musicTracks.Length > 1)
        {
            while (randomIndex == lastIndex)
            {
                randomIndex = Random.Range(0, musicTracks.Length);
            }
        }

        lastIndex = randomIndex;
        audioSource.clip = musicTracks[randomIndex];
        audioSource.Play();
    }
}