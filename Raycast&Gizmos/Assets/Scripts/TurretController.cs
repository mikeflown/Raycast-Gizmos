using UnityEngine;
using UnityEngine.InputSystem;

public class TurretController : MonoBehaviour
{
    public Transform barrel;
    public GameObject projectilePrefab;
    public float shootSpeed = 30f;
    public float rotationSpeed = 15f;
    public float maxRayDistance = 150f;
    public Color highlightColor = Color.red;
    private Camera mainCamera;
    private Renderer highlightedRenderer;
    private Color originalColor;
    private Vector3 currentAimDirection = Vector3.forward;
    private Vector3 gizmoEndPoint;
    void Start()
    {
        mainCamera = Camera.main;
        if (mainCamera == null)
            mainCamera = FindAnyObjectByType<Camera>();
    }
    void Update()
    {
        HandleAiming();
        HandleHighlight();
        HandleShooting();
    }
    void HandleAiming()
    {
        if (mainCamera == null || barrel == null) return;
        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray camRay = mainCamera.ScreenPointToRay(mousePos);
        Vector3 targetPoint;
        if (Physics.Raycast(camRay, out RaycastHit hit, maxRayDistance))
        {
            targetPoint = hit.point;
        }
        else
        {
            targetPoint = camRay.GetPoint(80f);
        }
        currentAimDirection = (targetPoint - barrel.position).normalized;
        if (currentAimDirection == Vector3.zero)
            currentAimDirection = barrel.forward;
        Quaternion targetRot = Quaternion.LookRotation(currentAimDirection);
        barrel.rotation = Quaternion.Slerp(barrel.rotation, targetRot, rotationSpeed * Time.deltaTime);
    }
    void HandleHighlight()
    {
        if (highlightedRenderer != null)
        {
            highlightedRenderer.material.color = originalColor;
            highlightedRenderer = null;
        }
        if (barrel == null) return;
        if (Physics.Raycast(barrel.position, currentAimDirection, out RaycastHit hit, maxRayDistance))
        {
            gizmoEndPoint = hit.point;
            if (hit.collider.CompareTag("WallCube"))
            {
                highlightedRenderer = hit.collider.GetComponent<Renderer>();
                if (highlightedRenderer != null)
                {
                    originalColor = highlightedRenderer.material.color;
                    highlightedRenderer.material.color = highlightColor;
                }
            }
        }
        else
        {
            gizmoEndPoint = barrel.position + currentAimDirection * maxRayDistance;
        }
    }
    void HandleShooting()
    {
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            Shoot();
        }
    }
    void Shoot()
    {
        if (projectilePrefab == null || barrel == null) return;
        Vector3 spawnPos = barrel.position + currentAimDirection * 1.2f;
        GameObject proj = Instantiate(projectilePrefab, spawnPos, Quaternion.LookRotation(currentAimDirection));
        proj.transform.localScale = Vector3.one * 0.6f;
        Rigidbody rb = proj.GetComponent<Rigidbody>();
        if (rb != null)
            rb.linearVelocity = currentAimDirection * shootSpeed;
    }
    void OnDrawGizmos()
    {
        if (barrel != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(barrel.position, gizmoEndPoint);
            Gizmos.color = Color.yellow;
            Gizmos.DrawSphere(gizmoEndPoint, 0.25f);
        }
    }
}