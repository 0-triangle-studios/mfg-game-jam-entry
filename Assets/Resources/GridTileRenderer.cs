using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class GridTileRenderer : MonoBehaviour
{
    Material _matInstance;

    public bool SwapYZ, SwapXZ;

    void OnValidate() { Start(); }
    void Start()
    {
        Renderer renderer = GetComponent<Renderer>();
        if (renderer == null) { return; }

        // Create the instance only once
        if (_matInstance == null || _matInstance != renderer.sharedMaterial)
        {
            _matInstance = new Material(renderer.sharedMaterial);
            renderer.material = _matInstance;
        }
        Vector3 scl = transform.localScale;
        if (SwapYZ) {
            scl = new Vector3(scl.x, scl.z, scl.y);
        }
        if (SwapXZ) {
            scl = new Vector3(scl.z, scl.y, scl.x);
        }
        _matInstance.mainTextureScale = scl;
    }
}   
