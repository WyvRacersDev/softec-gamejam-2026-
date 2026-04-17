using UnityEngine;

public class rojectile : MonoBehaviour
{
    public float Speed = 20f;
    public float Damage = 10f;
    public float Lifetime = 5f;

    private Rigidbody _rb;

    void Start()
    {
        _rb = GetComponent<Rigidbody>();
        _rb.linearVelocity = transform.forward * Speed;
        Destroy(gameObject, Lifetime);
    }

    void OnCollisionEnter(Collision collision)
    {
        // damage player if hit
        PlayerHealth health = collision.gameObject.GetComponent<PlayerHealth>();
        if (health != null) health.TakeDamage(Damage);

    }
}