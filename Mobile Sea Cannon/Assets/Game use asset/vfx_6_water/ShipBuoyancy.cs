
using UnityEngine;

public class ShipBuoyancy : MonoBehaviour
{
    [Header("References")]
    [SerializeField] WaterWaveSurface water;

    [Header("Buoyancy Points")]
    [SerializeField] Transform frontLeft;
    [SerializeField] Transform frontRight;
    [SerializeField] Transform backLeft;
    [SerializeField] Transform backRight;

    [Header("Settings")]
    [SerializeField] float floatOffset = 0.5f;
    [SerializeField] float positionSmoothness = 3f;
    [SerializeField] float rotationSmoothness = 3f;

    float verticalVelocity;

    void Update()
    {
        UpdateBuoyancy();
    }

    void UpdateBuoyancy()
    {
        // Sample water height at each point
        Vector3 FL = water.GetWaterPoint(frontLeft.position);
        Vector3 FR = water.GetWaterPoint(frontRight.position);
        Vector3 BL = water.GetWaterPoint(backLeft.position);
        Vector3 BR = water.GetWaterPoint(backRight.position);

        // Calculate average water height
        float averageHeight =
            (FL.y + FR.y + BL.y + BR.y) / 4f;

        float targetY = averageHeight + floatOffset;

        // Move ship vertically
        float newY = Mathf.SmoothDamp(
            transform.position.y,
            targetY,
            ref verticalVelocity,
            1f / positionSmoothness
        );

        transform.position = new Vector3(
            transform.position.x,
            newY,
            transform.position.z
        );

        // Calculate forward and right directions
        Vector3 frontCenter = (FL + FR) / 2f;
        Vector3 backCenter = (BL + BR) / 2f;

        Vector3 leftCenter = (FL + BL) / 2f;
        Vector3 rightCenter = (FR + BR) / 2f;

        Vector3 forward = frontCenter - backCenter;
        Vector3 right = rightCenter - leftCenter;

        // Calculate water surface normal
        Vector3 normal = Vector3.Cross(
            forward.normalized,
            right.normalized
        ).normalized;

        // Rotate ship to follow water surface
        Quaternion targetRotation =
            Quaternion.LookRotation(forward, normal);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            rotationSmoothness * Time.deltaTime
        );
    }
}
