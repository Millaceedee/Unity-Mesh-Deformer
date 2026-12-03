
// MIT License
// Copyright (c) Millaceedee (https://github.com/Millaceedee)

using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
public class MeshDeformer : MonoBehaviour
{
    [Header("Target  🎯")]
    public Collider penetrator;

    [Header("Deformation  🫧")]
    [Min(0.01f)]
    public float influenceRadius = 0.45f;

    [Min(0f)]
    public float maxDisplacement = 0.22f;

    [Header("Response  ⚡")]
    [Min(0.1f)]
    public float responseSpeed = 8f;

    [Header("Collider  🔄")]
    public bool updateCollider = true;
    public MeshCollider meshCollider;

    [Min(0.01f)]
    public float colliderUpdateInterval = 0.05f;

    private Mesh deformingMesh;
    private Vector3[] originalVertices;
    private Vector3[] currentVertices;
    private Vector3[] targetVertices;

    private float nextColliderUpdate;

    private void Awake()
    {
        MeshFilter filter = GetComponent<MeshFilter>();

        deformingMesh = filter.mesh;
        deformingMesh.MarkDynamic();

        originalVertices = deformingMesh.vertices;
        currentVertices = (Vector3[])originalVertices.Clone();
        targetVertices = new Vector3[originalVertices.Length];

        // Automatically find the MeshCollider if one is attached.
        if (meshCollider == null)
            meshCollider = GetComponent<MeshCollider>();
    }

    private void Update()
    {
        // Calculate a frame-rate-independent interpolation factor.
        float blend = 1f - Mathf.Exp(
            -responseSpeed * Time.deltaTime);

        for (int i = 0; i < originalVertices.Length; i++)
        {
            // Start with the original vertex position.
            Vector3 target = originalVertices[i];

            if (penetrator != null)
            {
                // Transform the original vertex into world space.
                Vector3 worldVertex =
                    transform.TransformPoint(originalVertices[i]);

                // Find the closest point on the penetrator collider.
                // A CapsuleCollider is recommended for this calculation.
                Vector3 closest =
                    penetrator.ClosestPoint(worldVertex);

                Vector3 direction = worldVertex - closest;

                float distance = direction.magnitude;

                if (distance < influenceRadius)
                {
                    // Calculate a fallback direction when the distance is nearly zero.
                    if (direction.sqrMagnitude < 0.000001f)
                    {
                        direction =
                            worldVertex - penetrator.bounds.center;
                    }

                    if (direction.sqrMagnitude < 0.000001f)
                        direction = Vector3.up;

                    direction.Normalize();

                    // Calculate the deformation falloff based on distance.
                    float falloff = 1f - Mathf.SmoothStep(
                        0f, influenceRadius, distance);

                    // Calculate the displacement in world space.
                    Vector3 worldOffset =
                        direction * maxDisplacement * falloff;

                    // Convert the world-space displacement into local space.
                    Vector3 localOffset =
                        transform.InverseTransformVector(worldOffset);

                    // Apply the displacement to the target vertex.
                    target += localOffset;
                }
            }

            targetVertices[i] = target;

            // Smoothly interpolate the current vertex toward its target position.
            currentVertices[i] = Vector3.Lerp(
                currentVertices[i],
                targetVertices[i],
                blend);
        }

        // Apply the updated vertices to the deforming mesh.
        deformingMesh.vertices = currentVertices;

        // Recalculate mesh normals and bounds after deformation.
        deformingMesh.RecalculateNormals();
        deformingMesh.RecalculateBounds();

        // Update the MeshCollider to follow the deformed geometry.
        UpdateMeshCollider();
    }

    private void UpdateMeshCollider()
    {
        // Skip collider updates if disabled or no MeshCollider is assigned.
        if (!updateCollider || meshCollider == null)
            return;

        // Limit collider updates to the configured interval.
        if (Time.time < nextColliderUpdate)
            return;

        nextColliderUpdate = Time.time +
            Mathf.Max(0.01f, colliderUpdateInterval);

        // Clear the previous mesh reference before assigning the updated mesh.
        // This forces Unity to rebuild the collider geometry.
        meshCollider.sharedMesh = null;
        meshCollider.sharedMesh = deformingMesh;
    }

    private void OnDestroy()
    {
        // Remove the reference to the runtime mesh before destroying it.
        if (meshCollider != null &&
            meshCollider.sharedMesh == deformingMesh)
        {
            meshCollider.sharedMesh = null;
        }

        // Destroy the runtime mesh instance.
        if (deformingMesh != null)
        {
            Destroy(deformingMesh);
        }
    }
}