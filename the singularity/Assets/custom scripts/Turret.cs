using UnityEngine;

public class Turret : MonoBehaviour
{
    [Header("Detection")]
    public float DetectionRange = 15f;
    public float FieldOfView = 90f;
    public LayerMask BlockingLayers;

    [Header("Rotation")]
    public Transform RotatingHead;
    public float RotationSpeed = 5f;

    [Header("Shooting")]
    public Transform FirePoint;
    public GameObject ProjectilePrefab;
    public float FireRate = 0.3f;

    private Transform _player;
    private float _fireTimer;
    private bool _canSeePlayer;

    public GameObject goal;
    public GameObject whole_turret;

    void Start()
    {
        _player = GameObject.FindGameObjectWithTag("Player").transform;
        goal.SetActive(false);
    }

    void Update()
    {
        _canSeePlayer = CheckLineOfSight();

        if (_canSeePlayer)
        {
            TrackPlayer();
            _fireTimer -= Time.deltaTime;
            if (_fireTimer <= 0f)
            {
                Shoot();
                _fireTimer = FireRate;
            }
        }
    }

    bool CheckLineOfSight()
    {
        if (_player == null) return false;

        Vector3 dirToPlayer = _player.position - RotatingHead.position;
        float distToPlayer = dirToPlayer.magnitude;

        // check range
        if (distToPlayer > DetectionRange) return false;

        // check field of view
        float angle = Vector3.Angle(RotatingHead.forward, dirToPlayer);
        if (angle > FieldOfView * 0.5f) return false;

        // check line of sight
        if (Physics.Raycast(RotatingHead.position, dirToPlayer.normalized,
            out RaycastHit hit, distToPlayer, BlockingLayers))
        {
            return hit.collider.CompareTag("Player");
        }

        return true;
    }

    void TrackPlayer()
    {
        Vector3 dirToPlayer = _player.position - RotatingHead.position;
        Quaternion targetRotation = Quaternion.LookRotation(dirToPlayer);

        RotatingHead.rotation = Quaternion.Slerp(
            RotatingHead.rotation,
            targetRotation,
            Time.deltaTime * RotationSpeed
        );
    }

    void Shoot()
    {
        GameObject shot = Instantiate(ProjectilePrefab, FirePoint.position, FirePoint.rotation);
        shot.SetActive(true);
    }

    // visualize detection range in editor
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, DetectionRange);
    }


    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("weapon"))
        {
            goal.SetActive(true);
            Destroy(whole_turret);


        }
    }
}