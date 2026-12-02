using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Detects and tracks targets within the gunship's firing arc and range.
/// Uses spherical and conical detection for realistic engagement ranges.
/// </summary>
public class TargetDetection : MonoBehaviour
{
    [Header("Detection Settings")]
    [Tooltip("Maximum detection range in units")]
    public float maxDetectionRange = 2000f;

    [Tooltip("Minimum detection range in units")]
    public float minDetectionRange = 200f;

    [Tooltip("Vertical field of view angle (degrees)")]
    public float verticalFOV = 60f;

    [Tooltip("Horizontal field of view angle (degrees)")]
    public float horizontalFOV = 120f;

    [Tooltip("Layer mask for what counts as targets")]
    public LayerMask targetLayers;

    [Tooltip("Detection cooldown between scans in seconds")]
    public float detectionCooldown = 0.1f;

    [Header("Target Prioritization")]
    [Tooltip("Whether to prioritize highest threat first")]
    public bool prioritizeByThreat = true;

    [Tooltip("Maximum number of simultaneous targets")]
    public int maxTargets = 10;

    private float lastDetectionTime;
    private List<DetectedTarget> activeTargets = new List<DetectedTarget>();

    [System.Serializable]
    public class DetectedTarget
    {
        public GameObject targetObject;
        public Vector3 targetPosition;
        public Vector3 targetDirection;
        public float distance;
        public float threatLevel;
        public float angleFromCenter;
    }

    void Update()
    {
        // Run detection on cooldown
        if (Time.time >= lastDetectionTime + detectionCooldown)
        {
            DetectTargets();
            lastDetectionTime = Time.time;
        }

        // Update active targets
        UpdateTargetList();
    }

    void DetectTargets()
    {
        activeTargets.Clear();

        // Sphere overlap for initial detection
        Collider[] colliders = Physics.OverlapSphere(transform.position, maxDetectionRange, targetLayers);

        foreach (Collider collider in colliders)
        {
            GameObject target = collider.gameObject;
            float distance = Vector3.Distance(transform.position, target.transform.position);

            // Skip if too close or too far
            if (distance < minDetectionRange || distance > maxDetectionRange)
                continue;

            // Calculate direction and angle from gunship forward
            Vector3 toTarget = (target.transform.position - transform.position).normalized;
            float angle = Vector3.Angle(transform.forward, toTarget);

            // Check if target is within horizontal and vertical FOV
            // Convert FOV angles to half-angles for cone check
            float halfHFOV = horizontalFOV * 0.5f;
            float halfVFOV = verticalFOV * 0.5f;

            // Project target direction onto horizontal and vertical planes
            Vector3 horizontalProj = new Vector3(toTarget.x, 0, toTarget.z).normalized;
            Vector3 gunshipForwardHorizontal = new Vector3(transform.forward.x, 0, transform.forward.z).normalized;

            float horizontalAngle = Vector3.Angle(gunshipForwardHorizontal, horizontalProj);
            float verticalAngle = Mathf.Abs(Vector3.Dot(toTarget, transform.up));

            // Check if within both horizontal and vertical bounds
            if (horizontalAngle <= halfHFOV && verticalAngle <= Mathf.Tan(halfVFOV * Mathf.Deg2Rad))
            {
                float threat = CalculateThreat(target, distance);
                activeTargets.Add(new DetectedTarget
                {
                    targetObject = target,
                    targetPosition = target.transform.position,
                    targetDirection = toTarget,
                    distance = distance,
                    threatLevel = threat,
                    angleFromCenter = angle
                });
            }
        }

        // Sort by threat level if enabled
        if (prioritizeByThreat)
        {
            activeTargets.Sort((a, b) => b.threatLevel.CompareTo(a.threatLevel));
        }

        // Limit to max targets
        if (activeTargets.Count > maxTargets)
        {
            activeTargets.RemoveAt(maxTargets);
        }
    }

    void UpdateTargetList()
    {
        // Remove targets that are no longer valid (destroyed or out of range)
        for (int i = activeTargets.Count - 1; i >= 0; i--)
        {
            if (activeTargets[i].targetObject == null ||
                Vector3.Distance(transform.position, activeTargets[i].targetObject.transform.position) > maxDetectionRange)
            {
                activeTargets.RemoveAt(i);
            }
        }
    }

    /// <summary>
    /// Calculate threat level based on target type, distance, and velocity
    /// </summary>
    private float CalculateThreat(GameObject target, float distance)
    {
        float threat = 1f;

        // Distance factor - closer targets are bigger threat
        threat *= Mathf.Clamp01(1f - (distance / maxDetectionRange));

        // Could add target type, velocity, etc. here
        return threat;
    }

    /// <summary>
    /// Get the best target to engage (highest threat within arc)
    /// </summary>
    public DetectedTarget GetBestTarget()
    {
        if (activeTargets.Count > 0)
        {
            return activeTargets[0];
        }
        return null;
    }

    /// <summary>
    /// Get all currently detected targets
    /// </summary>
    public List<DetectedTarget> GetAllTargets()
    {
        return activeTargets;
    }

    /// <summary>
    /// Draw gizmos for visual debugging
    /// </summary>
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0f, 0f, 0.1f);
        Gizmos.matrix = Matrix4x4.TRS(transform.position, transform.rotation, Vector3.one);

        // Draw detection range sphere
        Gizmos.DrawWireSphere(Vector3.zero, maxDetectionRange);

        // Draw conical FOV
        Vector3 forward = transform.forward * maxDetectionRange;
        Gizmos.DrawRay(Vector3.zero, forward);
    }
}