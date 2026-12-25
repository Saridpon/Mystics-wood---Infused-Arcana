
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class PlayerFootstepAudio : MonoBehaviour
{
    [Header("Movement Detection")]
    [SerializeField] private Rigidbody rb;
    [SerializeField] private float velocityThreshold = 0.1f;

    [Header("Footstep Audio")]
    [SerializeField] private AudioClip walkingSound;

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        audioSource.clip = walkingSound;
        audioSource.loop = true;
        audioSource.playOnAwake = false;
    }

    private void Update()
    {
        // Ignore vertical velocity (jumping/falling)
        Vector3 horizontalVelocity = new Vector3(
            rb.linearVelocity.x,
            0f,
            rb.linearVelocity.z
        );

        bool isWalking = horizontalVelocity.magnitude > velocityThreshold;

        if (isWalking && !audioSource.isPlaying)
        {
            audioSource.Play();
        }
        else if (!isWalking && audioSource.isPlaying)
        {
            audioSource.Stop();
        }
    }
}
