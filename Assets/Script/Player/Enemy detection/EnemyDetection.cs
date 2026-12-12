using System.Collections.Generic;
using System.Linq.Expressions;
using UnityEngine;

public class EnemyDetection : MonoBehaviour
{
    public PlayerCam cam;

    [Header("References")]
    public Camera mainCamera;
    public List<GameObject> enemy = new List<GameObject>();
    public GameObject detector;

    [SerializeField]
    LayerMask layermask;

    public int maxTargets;
    public float raycastLength;

    void Update()
    {
        if (cam.cameraState == PlayerCam.CameraState.Scope)
        {
            DetectEnemies();
        }
    }
    public void DetectEnemies()
    {
        if(Physics.Raycast(transform.position, transform.TransformDirection(Vector3.forward), out RaycastHit hitInfo, raycastLength, layermask))
        {
            Debug.Log("Hit");
            Debug.DrawRay(transform.position, transform.TransformDirection(Vector3.forward) * hitInfo.distance, Color.red);

            //if (Input.GetMouseButtonDown(0))
            //{

            //}
        }
        else
        {
            Debug.Log("Nothing");
            Debug.DrawRay(transform.position, transform.TransformDirection(Vector3.forward) * raycastLength, Color.green);
        }


        //if (detector.gameObject.CompareTag("Enemy"))
        //{
        //    if (Input.GetMouseButtonDown(0))
        //    {
        //        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        //        RaycastHit hit;

        //        if (Physics.Raycast(ray, out hit))
        //        {
        //            if (hit.collider.CompareTag("Enemy"))
        //            {
        //                Debug.Log("Selected Enemy: " + hit.collider.name);
        //            }
        //        }
        //    }
        //}
    }

    void MarkEnemy(GameObject enemy)
    {
        this.enemy.Add(enemy);
        // Apply visual effect on enemy (Target UI icon)
        // enemy.GetComponent<NahidaTarget>()?.ApplySeedOfSkandha();
    }
}
