using UnityEngine;
using UnityEngine.AI;

public class MonsterAI : MonoBehaviour
{
    public static MonsterAI Instance;

    // Public references (set in Inspector)
    public NavMeshAgent agent; // The pathfinding component that moves the monster
    public Transform[] patrolPoints; // Array of waypoints the monster walks between when idle

    // Hearing behavior settings
    public float investigateStopDistance = 1.2f; // How close to the sound point counts as "arrived"
    public float noiseForgetSeconds = 4f; // How long the monster keeps investigating before forgetting

    // Private state (runtime variables)
    private int patrolIndex; // Which patrol point the monster is heading to (0, 1, 2, ...)
    private bool investigating; // Is the monster currently moving toward a heard noise?
    private Vector3 heardNoisePosition; // Last position where the monster heard a sound
    private float heardNoiseTimer; // Counts down until the monster forgets the sound

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else if (Instance != this)
            Destroy(gameObject);
    }

    // Initialization: called once when the script first runs
    private void Start()
    {
        // Try to find NavMeshAgent if it's not already assigned in Inspector
        if (agent == null)
            agent = GetComponent<NavMeshAgent>();

        // Start by going to the first patrol point
        GoToNextPoint();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    // Main game loop - called every frame
    private void Update()
    {
        // Exit early if we don't have essential components
        if (agent == null)
            return;

        // If we heard something recently, investigate that position first.
        if (investigating)
        {
            heardNoiseTimer -= Time.deltaTime;
            agent.SetDestination(heardNoisePosition);

            float distanceToNoise = Vector3.Distance(transform.position, heardNoisePosition);
            if (distanceToNoise <= investigateStopDistance || heardNoiseTimer <= 0f)
            {
                investigating = false;
                GoToNextPoint();
            }

            return;
        }

        // PATROL MODE: Monster walks between waypoints until it hears something.
        if (!agent.pathPending && agent.remainingDistance < 0.4f)
        {
            GoToNextPoint();
        }
    }

    // Called by hazard props or other noise makers when a sound happens
    public void HeardNoise(Vector3 noisePosition, float hearingRadius)
    {
        if (agent == null)
            return;

        // Only react if the monster is actually close enough to hear the sound.
        float distanceToSound = Vector3.Distance(transform.position, noisePosition);
        if (distanceToSound > hearingRadius)
            return;

        heardNoisePosition = noisePosition;
        heardNoiseTimer = Mathf.Max(noiseForgetSeconds, hearingRadius * 0.5f);
        investigating = true;

        // Immediately head toward the sound source.
        agent.SetDestination(heardNoisePosition);
    }

    // Move to the next waypoint in the patrol list
    private void GoToNextPoint()
    {
        // Safety check: make sure we have patrol points to visit
        if (patrolPoints == null || patrolPoints.Length == 0 || agent == null)
            return;

        // Tell NavMeshAgent to walk to this waypoint
        agent.destination = patrolPoints[patrolIndex].position;

        // Move to next waypoint index, loop back to 0 when we reach the end
        // Example: if 3 waypoints, this loops: 0 -> 1 -> 2 -> 0 -> 1 -> 2 ...
        patrolIndex = (patrolIndex + 1) % patrolPoints.Length;
    }

    // Optional helper for footsteps or weaker sounds
    public void HeardFootstep(Vector3 footstepPosition)
    {
        HeardNoise(footstepPosition, 0.6f);
    }

    // Called when monster reaches attack distance
    private void PlayerDeath()
    {
        Debug.Log("Player caught"); // Placeholder for a future game-over event
    }
}