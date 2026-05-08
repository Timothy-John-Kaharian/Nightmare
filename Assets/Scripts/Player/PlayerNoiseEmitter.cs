using UnityEngine;

public class PlayerNoiseEmitter : MonoBehaviour
{
    public Transform noiseOrigin;
    public float walkNoiseRadius = 4f;
    public float sprintNoiseRadius = 8f;

    private PlayerMovement movement;
    private Vector3 lastPosition;

    private void Awake()
    {
        movement = GetComponent<PlayerMovement>();
        if (noiseOrigin == null)
            noiseOrigin = transform;
    }

    private void Start()
    {
        lastPosition = transform.position;
    }

    private void Update()
    {
        if (movement == null)
            return;

        bool isMoving = (transform.position - lastPosition).sqrMagnitude > 0.0001f;
        bool crouching = movement.IsCrouching;
        bool sprinting = movement.IsSprinting;

        if (isMoving)
        {
            if (crouching)
            {
                // No sound sent while crouching.
            }
            else
            {
                float noiseRadius = sprinting ? sprintNoiseRadius : walkNoiseRadius;
                if (MonsterAI.Instance != null)
                    MonsterAI.Instance.HeardNoise(noiseOrigin.position, noiseRadius);
            }
        }

        lastPosition = transform.position;
    }
}