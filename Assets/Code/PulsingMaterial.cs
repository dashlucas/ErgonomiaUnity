using UnityEngine;

public class PulsingMaterial : MonoBehaviour
{
    [SerializeField]
    private Renderer[] targetRenderers;

    [SerializeField]
    private string colorProperty = "_EmissionColor";

    [SerializeField]
    private Color minColor = Color.black;

    [SerializeField]
    private Color maxColor = Color.white;

    [SerializeField]
    private float pulseSpeed = 2f;

    private MaterialPropertyBlock propertyBlock;

    private void Awake()
    {
        if (propertyBlock == null)
        {
            propertyBlock = new MaterialPropertyBlock();
        }

        if (targetRenderers == null || targetRenderers.Length == 0)
        {
            targetRenderers = GetComponentsInChildren<Renderer>(true);
        }
    }

    private void OnEnable()
    {
        if (propertyBlock == null)
        {
            propertyBlock = new MaterialPropertyBlock();
        }
    }

    private void Update()
    {
        float t = (Mathf.Sin(Time.unscaledTime * pulseSpeed) + 1f) * 0.5f;
        Color currentColor = Color.Lerp(minColor, maxColor, t);

        if (targetRenderers == null || targetRenderers.Length == 0)
        {
            return;
        }

        if (propertyBlock == null)
        {
            propertyBlock = new MaterialPropertyBlock();
        }

        for (int i = 0; i < targetRenderers.Length; i++)
        {
            Renderer renderer = targetRenderers[i];
            if (renderer == null)
            {
                continue;
            }

            renderer.GetPropertyBlock(propertyBlock);
            propertyBlock.SetColor(colorProperty, currentColor);
            renderer.SetPropertyBlock(propertyBlock);
        }
    }
}
