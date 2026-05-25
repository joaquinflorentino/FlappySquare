using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [SerializeField] private AudioClip jumpSound;
    [SerializeField] private AudioClip hitSound;
    [SerializeField] private AudioClip pointSound;
    [SerializeField] private AudioClip pauseSound;
    [SerializeField] private AudioClip resumeSound;
    private AudioSource audioSource;

    void Awake() {
        if (Instance == null) {
            Instance = this;
        }
        else {
            Destroy(gameObject);
        }
        audioSource = GetComponent<AudioSource>();
    }
    
    public void PlayJump() => audioSource.PlayOneShot(jumpSound);
    public void PlayHit() => audioSource.PlayOneShot(hitSound);
    public void PlayPoint() => audioSource.PlayOneShot(pointSound);
    public void PlayPause() => audioSource.PlayOneShot(pauseSound);
    public void PlayResume() => audioSource.PlayOneShot(resumeSound);
}
