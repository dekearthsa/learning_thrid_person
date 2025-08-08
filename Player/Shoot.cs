using System;
using UnityEngine;

public class Shoot : MonoBehaviour
{
    [SerializeField] public Camera mainCamera;
    [SerializeField] public Transform aim;
    // [SerializeField] public Transform gunPoint;
    [SerializeField] public GameObject bulletPrefab;
    [SerializeField] public float maxRayDistance = 100;
    [SerializeField] public float rayX = 0.5f;
    [SerializeField] public float rayY = 0.5f;
    [SerializeField] public float rayZ = 0f;
    [SerializeField] private float bulletSpeed = 20f;
     private float REF_BULLET_SPEED = 30f;
    void Start()
    {

    }

    void Update()
    {
        ControlShoot();
    }

    private void ControlShoot()
    {
        Ray rayCam = mainCamera.ViewportPointToRay(new Vector3(rayX, rayY, rayZ));
        Vector3 currentMainCameraRotaion = mainCamera.gameObject.transform.localEulerAngles;
        aim.transform.localRotation = Quaternion.AngleAxis(currentMainCameraRotaion.x, Vector3.right);
        Ray rayGun = new Ray(aim.position, aim.forward);
        Debug.DrawRay(rayGun.origin, rayGun.direction * maxRayDistance, Color.red);
        Debug.DrawRay(rayCam.origin, rayCam.direction * maxRayDistance, Color.blue);
        Vector3 shootDirection = rayGun.direction;

        if (Physics.Raycast(rayCam, out RaycastHit hitCam, maxRayDistance))
        {
            shootDirection = (hitCam.point - aim.position).normalized;
            float angleX = Quaternion.LookRotation(shootDirection).eulerAngles.x;

            aim.transform.localRotation = Quaternion.AngleAxis(angleX, Vector3.right);
            Debug.DrawRay(aim.position, shootDirection * maxRayDistance, Color.green);
        }



        if (Input.GetKeyUp(KeyCode.Mouse0))
        {

            Ray finalRay = new Ray(aim.position, aim.forward);
            GameObject newBullet = Instantiate(bulletPrefab, aim.position, Quaternion.LookRotation(aim.forward));
            Rigidbody rbNewBullet = newBullet.GetComponent<Rigidbody>();

            if (Physics.Raycast(finalRay, out RaycastHit hit, maxRayDistance))
            {
                rbNewBullet.mass = REF_BULLET_SPEED / bulletSpeed;
                if (hit.collider.name != null)
                {
                    Debug.Log("Here");
                    rbNewBullet.linearVelocity = (hitCam.point - aim.position).normalized * bulletSpeed;
                }
                Debug.Log("Object hit " + hit.collider.name);
            }
            rbNewBullet.linearVelocity = shootDirection * bulletSpeed;
            Destroy(newBullet, 3);
        }

        

    }
}
