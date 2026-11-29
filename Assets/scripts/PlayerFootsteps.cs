
using UnityEngine;

public class PlayerFootsteps : MonoBehaviour
{
    public AudioSource footstepSource;

    public AudioClip walkSound;
    public AudioClip runSound;

    public float walkVolume = 0.4f;
    public float runVolume = 0.5f;
    public float fadeSpeed = 2f;

    private float targetVolume;
    private AudioClip currentSound;

    void Update()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        bool isMoving =
            Mathf.Abs(h) > 0.1f ||
            Mathf.Abs(v) > 0.1f;

        bool isRunning =
            Input.GetKey(KeyCode.LeftShift);

        AudioClip selectedSound = null;

        if (isMoving)
        {
            selectedSound = isRunning ? runSound : walkSound;
            targetVolume = isRunning ? runVolume : walkVolume;
        }
        else
        {
            targetVolume = 0f;
        }

        if (selectedSound != null &&
            selectedSound != currentSound)
        {
            currentSound = selectedSound;
            footstepSource.clip = currentSound;
            footstepSource.loop = true;
            footstepSource.Play();
        }

        footstepSource.volume = Mathf.MoveTowards(
            footstepSource.volume,
            targetVolume,
            fadeSpeed * Time.deltaTime
        );

        if (!isMoving && footstepSource.volume <= 0.001f)
        {
            footstepSource.Stop();
            currentSound = null;
        }
    }
}
