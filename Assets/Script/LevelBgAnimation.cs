using UnityEngine;

public class LevelBgAnimation : MonoBehaviour
{

    private MeshRenderer meshRenderer;
    private Material cachedMaterial;

    public float animationSpeed = 0.15f;

    private void Awake()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        if (meshRenderer != null)
        {
            cachedMaterial = meshRenderer.material;
        }
    }

    private void Update()
    {
        if (cachedMaterial == null) return;
        cachedMaterial.mainTextureOffset += new Vector2(0, animationSpeed * Time.deltaTime);
    }

    private void OnDestroy()
    {
        if (cachedMaterial != null)
        {
            Destroy(cachedMaterial);
        }
    }


}
