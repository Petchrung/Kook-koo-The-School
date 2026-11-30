
using System.Collections;
using UnityEngine;

public class JumpScare : MonoBehaviour
{
    public GameObject JumpScareimg;
    public AudioSource audioSource;

    private bool isPlayed = false;

    void Start()
    {
        JumpScareimg.SetActive(false);
    }

    public void PlayJumpScare()
    {
        if (isPlayed) return;

        isPlayed = true;

        JumpScareimg.SetActive(true);

        if (audioSource != null)
        {
            audioSource.Play();
        }

        StartCoroutine(DisableImg());
    }

    IEnumerator DisableImg()
    {
        yield return new WaitForSecondsRealtime(2f);

        JumpScareimg.SetActive(false);
    }
}
