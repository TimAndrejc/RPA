using UnityEngine;

public class TeaBoxScript : MonoBehaviour
{
    public Transform lidPivot;      // Pivot of the lid
    public float openAngle = -90f;  // Rotation amount around Z
    public float speed = 2f;

    private bool isTeapotNearby = false;
    private float currentAngle = 0f;
    public bool isBoxOpen;

    private Quaternion closedRotation;

    void Start()
    {
        // Store the lid's starting local rotation
        closedRotation = lidPivot.localRotation;
    }

    void Update()
    {
        float targetAngle = isTeapotNearby ? openAngle : 0f;
        currentAngle = Mathf.Lerp(currentAngle, targetAngle, Time.deltaTime * speed);

        // Rotate RELATIVE to the original rotation
        lidPivot.localRotation =
            closedRotation * Quaternion.Euler(0f, 0f, currentAngle);

        // Mark open when close to target
        isBoxOpen = Mathf.Abs(currentAngle - openAngle) < 5f;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("TeaPot"))
            isTeapotNearby = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("TeaPot"))
            isTeapotNearby = false;
    }
}
