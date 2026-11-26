using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float lifetime = 4f;
    void Start()
    {
        Destroy(gameObject, lifetime);
    }
    void OnCollisionEnter(Collision collision)
    {
        Destroy(gameObject);
    }
}
