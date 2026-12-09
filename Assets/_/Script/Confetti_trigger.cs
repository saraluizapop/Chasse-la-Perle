using UnityEngine;

public class ConfettiTrigger : MonoBehaviour
{
    public ParticleSystem confettiParticles;
    public AudioSource audioSource;
    public AudioClip confettiSound;

    private bool hasTriggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggered) return;

        if (other.CompareTag("Player") || other.transform.root.CompareTag("Player"))
        {
            hasTriggered = true;

            if (confettiParticles != null)
            {
                confettiParticles.Play();
            }

            if (audioSource != null && confettiSound != null)
            {
                audioSource.PlayOneShot(confettiSound);
            }
        }
    }
}
