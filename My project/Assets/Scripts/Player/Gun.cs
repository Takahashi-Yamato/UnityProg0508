using UnityEngine;

public class Gun: MonoBehaviour
{

    public float speed = 30f;
    public int damage = 1;//ãÖÇÃÉ_ÉÅ

    void Start()
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        rb.linearVelocity = transform.forward * speed;

        rb.freezeRotation = true;

        Destroy(gameObject, 3f);
    }
    void OnCollisionEnter(Collision col)
    {
        
        if (col.gameObject.CompareTag("Enemy"))
        {
            Enemy enemy = col.gameObject.GetComponent<Enemy>();

            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }
            // Enemy2.cs
            Enemy2 enemy2 =
                col.gameObject.GetComponent<Enemy2>();

            if (enemy2 != null)
            {
                enemy2.TakeDamage(damage);
            }
            Destroy(gameObject);
        }
    }
}