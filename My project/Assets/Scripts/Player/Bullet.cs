using UnityEngine;
using UnityEngine.InputSystem;

public class Bullet: MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;

    public void OnFire(InputValue value)
    {
        if (value.isPressed)
        {
            Shoot();
        }
    }

    void Shoot()
    {
        Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
    }
}