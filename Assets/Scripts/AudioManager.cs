using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] private Player player;
    [SerializeField] private AudioClip deathAudio;
    [SerializeField] private AudioClip jumpAudio;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private GameManager gameManager;

    private void OnEnable()
    {
        player.OnJump += PlayJumpSound;
        gameManager.OnLose += PlayDeathSound;
    }

    private void OnDisable()
    {
        player.OnJump -= PlayJumpSound;
        gameManager.OnLose -= PlayDeathSound;
    }

    private void PlayJumpSound()
    {
        sfxSource.PlayOneShot(jumpAudio);
    }

    private void PlayDeathSound()
    {
        sfxSource.PlayOneShot(deathAudio);
    }
}
