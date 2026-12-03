
// MIT License
// Copyright (c) Millaceedee (https://github.com/Millaceedee)

using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
public class PenetratorDeformer : MonoBehaviour
{
    [Header("Torus Target  🎯")]
    public Collider target;

    [Header("Torus Geometry  🍩")]
    public float majorRadius = 1.0f;
    public float tubeRadius = 0.32f;

    [Header("Straightening  📐")]
    [Range(0f, 1f)]
    public float straighteningStrength = 0.8f;

    [Min(0.01f)]
    public float influenceRadius = 0.15f;

    [Header("Response  ⚡")]
    [Min(0.1f)]
    public float responseSpeed = 5f;

    [Header("Collider  🔄")]
    public bool updateCollider = false;
    public MeshCollider meshCollider;

    [Min(0.01f)]
    public float colliderUpdateInterval = 0.05f;

    private Mesh mesh;
    private Vector3[] originalVertices;
    private Vector3[] deformedVertices;

    private float currentStraightening;
    private float nextColliderUpdate;

    private void Awake()
    {
        mesh = GetComponent<MeshFilter>().mesh;
        mesh.MarkDynamic();

        originalVertices = mesh.vertices;
        deformedVertices = new Vector3[originalVertices.Length];

        // Automatically find the MeshCollider if one is attached.
        if (meshCollider == null)
            meshCollider = GetComponent<MeshCollider>();
    }

    private void Update()
    {
        float desiredStraightening = 0f;

        if (target != null)
        {
            // Calculate the distance between the banana and the torus surface.
            float distance = CalculateTorusDistance();

            if (distance < influenceRadius)
            {
                // Calculate a smooth contact value based on the distance.
                float contact = 1f - Mathf.SmoothStep(
                    0f,
                    influenceRadius,
                    distance
                );

                desiredStraightening =
                    contact * straighteningStrength;
            }
        }

        // Smoothly interpolate the deformation response over time.
        float blend = 1f - Mathf.Exp(
            -responseSpeed * Time.deltaTime
        );

        currentStraightening = Mathf.Lerp(
            currentStraightening,
            desiredStraightening,
            blend
        );

        // Deform the banana mesh.
        for (int i = 0; i < originalVertices.Length; i++)
        {
            Vector3 original = originalVertices[i];

            // The original banana is curved along its local Y axis.
            // Set the Y coordinate to zero to straighten the geometry.
            Vector3 straightened = new Vector3(
                original.x,
                0f,
                original.z
            );

            // Blend between the original and straightened vertex positions.
            deformedVertices[i] = Vector3.Lerp(
                original,
                straightened,
                currentStraightening
            );
        }

        // Apply the updated vertices to the mesh.
        mesh.vertices = deformedVertices;

        // Recalculate mesh normals and bounds after deformation.
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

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
        meshCollider.sharedMesh = mesh;
    }

    private float CalculateTorusDistance()
    {
        Transform torusTransform = target.transform;

        float minimumDistance = float.MaxValue;

        // Account for uniform torus scaling.
        float scale = Mathf.Abs(
            torusTransform.lossyScale.x
        );

        if (scale < 0.0001f)
            return minimumDistance;

        for (int i = 0; i < originalVertices.Length; i++)
        {
            // Transform the banana vertex into world space.
            Vector3 worldVertex = transform.TransformPoint(
                originalVertices[i]
            );

            // Convert the vertex into torus local space.
            Vector3 p = torusTransform.InverseTransformPoint(
                worldVertex
            );

            // Calculate the radial distance from the torus center.
            float radialDistance = Mathf.Sqrt(
                p.x * p.x + p.y * p.y
            );

            // Calculate the distance from the torus tube center.
            float tubeDistance = Mathf.Sqrt(
                Mathf.Pow(radialDistance - majorRadius, 2f)
                + p.z * p.z
            );

            // Calculate the signed distance to the torus surface.
            float signedDistance = tubeDistance - tubeRadius;

            // Treat positions inside the torus tube as contact.
            float surfaceDistance = Mathf.Max(
                0f,
                signedDistance
            ) * scale;

            minimumDistance = Mathf.Min(
                minimumDistance,
                surfaceDistance
            );

            // Stop searching once actual contact is detected.
            if (minimumDistance <= 0.0001f)
                break;
        }

        return minimumDistance;
    }

    private void OnDestroy()
    {
        // Remove the reference to the runtime mesh before destroying it.
        if (meshCollider != null &&
            meshCollider.sharedMesh == mesh)
        {
            meshCollider.sharedMesh = null;
        }

        // Destroy the runtime mesh instance.
        if (mesh != null)
            Destroy(mesh);
    }
}