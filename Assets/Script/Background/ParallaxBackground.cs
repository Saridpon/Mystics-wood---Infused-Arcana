using UnityEngine;

public class ParallaxBackground : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;

    [SerializeField] private float parallaxX = 0.5f;
    [SerializeField] private float parallaxZ = 0.5f;

    private Vector3 startPosition;

    private void Start()
    {
        if (cameraTransform == null)
            cameraTransform = Camera.main.transform;

        startPosition = transform.position;
    }

    private void LateUpdate()
    {
        transform.position = new Vector3(
            startPosition.x + cameraTransform.position.x * parallaxX,
            startPosition.y,
            startPosition.z + cameraTransform.position.z * parallaxZ
        );
    }
}