using UnityEngine;
using System.Collections.Generic;

// Optimizes menu map rendering by culling objects based on distance from camera
// Supports sphere-based or chunk-based rendering systems

public class MenuMapRenderer : MonoBehaviour
{
    [Header("Render Settings")]
    public float renderDistance = 50f;
    public LayerMask cullingMask = -1;
    public bool useSphereRendering = true;
    
    [Header("Chunk Settings")]
    public int chunkSize = 10;
    public int chunksAroundCamera = 3;
    
    private Camera menuCamera;
    private List<GameObject> renderableObjects = new List<GameObject>();
    private Dictionary<Vector2Int, List<GameObject>> chunkMap = new Dictionary<Vector2Int, List<GameObject>>();
    
    void Start()
    {
        menuCamera = GetComponent<Camera>();
        if (menuCamera == null)
        {
            menuCamera = Camera.main;
        }
        
        FindRenderableObjects();
        
        if (!useSphereRendering)
        {
            CreateChunkMap();
        }
    }
    
    void Update()
    {
        if (useSphereRendering)
        {
            UpdateSphereRendering();
        }
        else
        {
            UpdateChunkRendering();
        }
    }
    
    void FindRenderableObjects()
    {
        Renderer[] allRenderers = FindObjectsByType<Renderer>(FindObjectsSortMode.None);
        
        foreach (Renderer renderer in allRenderers)
        {
            int objLayer = 1 << renderer.gameObject.layer;
            if ((cullingMask.value & objLayer) != 0)
            {
                renderableObjects.Add(renderer.gameObject);
            }
        }
    }
    
    void UpdateSphereRendering()
    {
        Vector3 cameraPos = menuCamera.transform.position;
        
        foreach (GameObject obj in renderableObjects)
        {
            if (obj == null) continue;
            
            float distance = Vector3.Distance(cameraPos, obj.transform.position);
            bool shouldRender = distance <= renderDistance;
            
            Renderer renderer = obj.GetComponent<Renderer>();
            if (renderer != null && renderer.enabled != shouldRender)
            {
                renderer.enabled = shouldRender;
            }
        }
    }
    
    void CreateChunkMap()
    {
        chunkMap.Clear();
        
        foreach (GameObject obj in renderableObjects)
        {
            Vector2Int chunkCoord = GetChunkCoordinate(obj.transform.position);
            
            if (!chunkMap.ContainsKey(chunkCoord))
            {
                chunkMap[chunkCoord] = new List<GameObject>();
            }
            
            chunkMap[chunkCoord].Add(obj);
        }
    }
    
    void UpdateChunkRendering()
    {
        Vector3 cameraPos = menuCamera.transform.position;
        Vector2Int cameraChunk = GetChunkCoordinate(cameraPos);
        
        // Disable all objects
        foreach (GameObject obj in renderableObjects)
        {
            if (obj != null)
            {
                Renderer renderer = obj.GetComponent<Renderer>();
                if (renderer != null)
                {
                    renderer.enabled = false;
                }
            }
        }
        
        // Enable objects in visible chunks
        for (int x = -chunksAroundCamera; x <= chunksAroundCamera; x++)
        {
            for (int z = -chunksAroundCamera; z <= chunksAroundCamera; z++)
            {
                Vector2Int chunkCoord = cameraChunk + new Vector2Int(x, z);
                
                if (chunkMap.ContainsKey(chunkCoord))
                {
                    foreach (GameObject obj in chunkMap[chunkCoord])
                    {
                        if (obj != null)
                        {
                            Renderer renderer = obj.GetComponent<Renderer>();
                            if (renderer != null)
                            {
                                renderer.enabled = true;
                            }
                        }
                    }
                }
            }
        }
    }
    
    Vector2Int GetChunkCoordinate(Vector3 worldPos)
    {
        int x = Mathf.FloorToInt(worldPos.x / chunkSize);
        int z = Mathf.FloorToInt(worldPos.z / chunkSize);
        return new Vector2Int(x, z);
    }
    
    void OnDrawGizmosSelected()
    {
        if (menuCamera != null)
        {
            Gizmos.color = Color.green;
            if (useSphereRendering)
            {
                Gizmos.DrawWireSphere(menuCamera.transform.position, renderDistance);
            }
            else
            {
                Vector3 center = menuCamera.transform.position;
                float size = chunksAroundCamera * chunkSize * 2;
                Gizmos.DrawWireCube(center, new Vector3(size, 0, size));
            }
        }
    }
}