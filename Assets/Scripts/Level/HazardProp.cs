using UnityEngine;
using System.Collections;

public class HazardProp : MonoBehaviour
{
    private AudioSource audioSource;
    private bool hasTriggered;
    public float rearmDelay = 0.1f;
    public float noiseHearingRadius = 10f;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        hasTriggered = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        // If player touches this hazard, play sound (monster can hear it!)
        if (other.CompareTag("Player") && !hasTriggered)
        {
            hasTriggered = true;
            audioSource.Play();
            Debug.Log("Glass hazard disturbed - monster heard it!");

            if (MonsterAI.Instance != null)
                MonsterAI.Instance.HeardNoise(transform.position, noiseHearingRadius);

            StartCoroutine(RearmAfterSound());
        }
    }

    private void OnTriggerExit(Collider other)
    {
        // If the player steps off and back on, the hazard can trigger again.
        if (other.CompareTag("Player") && !audioSource.isPlaying)
            hasTriggered = false;
    }

    private IEnumerator RearmAfterSound()
    {
        // Wait for the clip to finish, then add a tiny cooldown before rearming.
        while (audioSource.isPlaying)
            yield return null;

        yield return new WaitForSeconds(rearmDelay);
        hasTriggered = false;
    }
}