using UnityEngine;
using DG.Tweening;

public class PlayerCam : MonoBehaviour
{
    public TimeManager timeManager;

    [Header("References")]
    public Transform orientation;
    public Transform player;
    public Transform playerObj;
    public Rigidbody rb;

    public GameObject mainView;
    public GameObject scopeView;

    public float rotationSpeed;

    [Header("Camera Settings")]
    public CameraState cameraState;
    public Transform combatLookAt;
    public Transform camHolder;

    public float sensX;
    public float sensY;

    public enum CameraState
    {
        Main, Scope
    }
    private void Start()
    {
        // Makes cursor invisible
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        cameraState = CameraState.Main;
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(1))
        {
            if (cameraState == CameraState.Main)
            {
                SwitchCameraStyle(CameraState.Scope);
                timeManager.DoSlowMo();
            }
            else
            {
                SwitchCameraStyle(CameraState.Main);
                timeManager.NormalSpeed();
            }
        }

        if (Input.GetMouseButtonDown(0) && cameraState == CameraState.Main) DirectionLock();

        Vector3 viewDir = player.position - new Vector3(transform.position.x, player.position.y, transform.position.z);

        if (viewDir != Vector3.zero)
        {
            orientation.forward = viewDir.normalized;
        }

        if (cameraState == CameraState.Main)
        {
            float horizontalInput = Input.GetAxis("Horizontal");
            float verticalInput = Input.GetAxis("Vertical");

            Vector3 inputDir = orientation.forward * verticalInput + orientation.right * horizontalInput;

            if (inputDir != Vector3.zero)
            {
                playerObj.forward = Vector3.Slerp(playerObj.forward, inputDir.normalized, Time.deltaTime * rotationSpeed);
            }
        }
        else if (cameraState == CameraState.Scope)
        {
            DirectionLock();
        }
    }

    public void DoFov(float endValue)
    {
        GetComponent<Camera>().DOFieldOfView(endValue, 0.25f);
    }

    public void DoTilt(float zTilt)
    {
        transform.DOLocalRotate(new Vector3(0, 0, zTilt), 0.25f);
    }
    private void SwitchCameraStyle(CameraState state)
    {
        mainView.SetActive(false);
        scopeView.SetActive(false);

        if (state == CameraState.Main) mainView.SetActive(true);
        if (state == CameraState.Scope) scopeView.SetActive(true);

        cameraState = state;
    }

    public void DirectionLock()
    {
        Vector3 cameraDirection = transform.forward;
        cameraDirection.y = 0;

        if (cameraDirection != Vector3.zero)
        {
            playerObj.forward = Vector3.Slerp(playerObj.forward, cameraDirection, Time.deltaTime * rotationSpeed);
        }
    }
}

