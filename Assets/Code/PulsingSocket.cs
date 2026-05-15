using UnityEngine;

public class PulsingSocket : MonoBehaviour
{
    [SerializeField]
    private Transform socketTransform;

    [SerializeField]
    private Mesh socketMesh;

    [SerializeField]
    private Material socketMaterial;

    [SerializeField]
    private Vector3 visualScale = Vector3.one;

    [SerializeField]
    private Vector3 overrideBoundsSize = new Vector3(50f, 50f, 50f);

    private GameObject visualObject;
    private MeshRenderer visualRenderer;

    private void Awake()
    {
        if (socketTransform == null)
        {
            socketTransform = transform;
        }

        CreateVisual();
    }

    private void LateUpdate()
    {
        if (visualObject == null)
        {
            return;
        }

        visualObject.transform.SetPositionAndRotation(
            socketTransform.position,
            socketTransform.rotation
        );
        visualObject.transform.localScale = visualScale;
    }

    private void CreateVisual()
    {
        if (socketMesh == null || socketMaterial == null)
        {
            Debug.LogWarning("PulsingSocket requires a mesh and a material.", this);
            return;
        }

        visualObject = new GameObject("PulsingSocketVisual");
        visualObject.transform.SetParent(null, false);

        MeshFilter meshFilter = visualObject.AddComponent<MeshFilter>();
        meshFilter.sharedMesh = Instantiate(socketMesh);
        meshFilter.sharedMesh.bounds = new Bounds(Vector3.zero, overrideBoundsSize);

        visualRenderer = visualObject.AddComponent<MeshRenderer>();
        visualRenderer.sharedMaterial = socketMaterial;
        visualRenderer.allowOcclusionWhenDynamic = false;
        visualRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        visualRenderer.receiveShadows = false;

        PulsingMaterial pulsing = visualObject.AddComponent<PulsingMaterial>();
        pulsing.enabled = true;

        DontDestroyOnLoad(visualObject);
    }

    private void OnDestroy()
    {
        if (visualObject != null)
        {
            Destroy(visualObject);
        }
    }
}
