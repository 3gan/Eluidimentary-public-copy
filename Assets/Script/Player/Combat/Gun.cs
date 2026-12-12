using UnityEngine;
using UnityEngine.Events;

public class Gun : MonoBehaviour
{
    [Header("Gun Stats")]
    public float damage;
    public float range;
    public float impactForce;
    public float fireRate;
    public bool Automatic;

    [Header("References")]
    public Camera cam;
    public GameObject impactEffect;

    [Header("Particle System")]
    public ParticleSystem muzzleFlash;

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Shoot();
        }
    }

    void Shoot()
    {
        muzzleFlash.Play();
        RaycastHit hit;

        if (Physics.Raycast(cam.transform.position, cam.transform.forward, out hit, range))
        {
            Debug.Log(hit.transform.name);

            Enemy enemy = hit.transform.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }

            if(hit.rigidbody != null)
            {
                hit.rigidbody.AddForce(-hit.normal * impactForce);
            }

            // When a bullet hits an object, it should produce some kind of bullet hole frag effect
            //GameObject impact = Instantiate(impactEffect, hit.point, Quaternion.LookRotation(hit.normal));
            //Destroy(impact, 1);
        }
    }
}
