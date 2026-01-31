using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// 场景性能优化 - LOD、距离剔除、批处理
/// </summary>
public class SceneOptimizer : MonoBehaviour
{
    [Header("优化设置")]
    public float cullingDistance = 50f; // 构件剔除距离
    public int maxBatchSize = 50; // 批处理最大数量
    [Tooltip("是否启用GPU实例化")]
    public bool enableGPUInstancing = true;
    [Tooltip("LOD切换距离")]
    public float[] lodDistances = new float[] { 30f, 50f, 100f };

    private ComponentInteract[] allComps;
    private Camera mainCamera;

    private void Start()
    {
        mainCamera = Camera.main;
        
        // 一次性获取所有组件
        allComps = FindObjectsOfType<ComponentInteract>();
        
        if (enableGPUInstancing)
        {
            EnableGPUInstancing();
        }
        
        SetupLODGroups();
        
        Debug.Log($"场景优化完成，处理了 {allComps.Length} 个构件");
    }

    private void Update()
    {
        // 距离剔除
        DistanceCulling();
    }

    /// <summary>
    /// 启用GPU实例化（通过材质）
    /// </summary>
    private void EnableGPUInstancing()
    {
        int enabledCount = 0;
        
        foreach (var comp in allComps)
        {
            MeshRenderer renderer = comp.GetComponent<MeshRenderer>();
            if (renderer != null)
            {
                // 正确的方式：通过材质启用GPU实例化
                Material[] materials = renderer.sharedMaterials;
                
                foreach (Material mat in materials)
                {
                    if (mat != null)
                    {
                        // 检查材质是否支持实例化
                        if (mat.shader.isSupported && mat.enableInstancing)
                        {
                            // 如果已经启用，跳过
                            continue;
                        }
                        
                        try
                        {
                            mat.enableInstancing = true;
                            enabledCount++;
                        }
                        catch (System.Exception e)
                        {
                            Debug.LogWarning($"材质 {mat.name} 不支持GPU实例化: {e.Message}");
                        }
                    }
                }
            }
        }
        
        Debug.Log($"已为 {enabledCount} 个材质启用GPU实例化");
    }

    /// <summary>
    /// 设置LOD组
    /// </summary>
    private void SetupLODGroups()
    {
        foreach (var comp in allComps)
        {
            MeshRenderer meshRenderer = comp.GetComponent<MeshRenderer>();
            if (meshRenderer == null)
            {
                continue;
            }

            // 跳过太小或太简单的对象
            Bounds bounds = meshRenderer.bounds;
            float size = bounds.size.magnitude;
            if (size < 1f) // 小于1米的物体不需要LOD
            {
                continue;
            }

            LODGroup lodGroup = comp.GetComponent<LODGroup>();
            if (lodGroup == null)
            {
                lodGroup = comp.gameObject.AddComponent<LODGroup>();
            }

            // 根据对象大小创建适当的LOD层级
            SetupLODForObject(lodGroup, meshRenderer, size);
        }
    }

    /// <summary>
    /// 为单个对象设置LOD
    /// </summary>
    private void SetupLODForObject(LODGroup lodGroup, MeshRenderer renderer, float objectSize)
    {
        // 根据对象大小决定LOD层级数量
        int lodCount = objectSize > 5f ? 3 : 2;
        
        LOD[] lods = new LOD[lodCount];
        
        // LOD0：最高细节（最近）
        lods[0] = new LOD(0.4f, new Renderer[] { renderer });
        
        if (lodCount >= 2)
        {
            // LOD1：中等细节
            // 注意：实际项目中这里应该使用简化版本的网格
            lods[1] = new LOD(0.1f, new Renderer[] { renderer });
        }
        
        if (lodCount >= 3)
        {
            // LOD2：最低细节（最远）
            lods[2] = new LOD(0.02f, new Renderer[] { renderer });
        }

        lodGroup.SetLODs(lods);
        lodGroup.RecalculateBounds();
        
        // 设置LOD淡入淡出
        lodGroup.fadeMode = LODFadeMode.CrossFade;
        lodGroup.animateCrossFading = true;
    }

    /// <summary>
    /// 距离剔除 - 隐藏远距离构件（优化版本）
    /// </summary>
    private void DistanceCulling()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
            if (mainCamera == null)
            {
                return;
            }
        }

        Vector3 playerPos = mainCamera.transform.position;
        
        // 使用简单的距离平方比较，避免开方运算
        float cullingDistanceSqr = cullingDistance * cullingDistance;
        
        foreach (var comp in allComps)
        {
            if (comp == null) continue;
            
            float distanceSqr = (comp.transform.position - playerPos).sqrMagnitude;
            bool shouldBeActive = distanceSqr <= cullingDistanceSqr;
            
            // 只有当状态改变时才设置，避免频繁的SetActive调用
            if (comp.gameObject.activeSelf != shouldBeActive)
            {
                comp.gameObject.SetActive(shouldBeActive);
            }
        }
    }

    /// <summary>
    /// 手动重新优化场景（可在编辑器调用）
    /// </summary>
    [ContextMenu("重新优化场景")]
    public void ReoptimizeScene()
    {
        allComps = FindObjectsOfType<ComponentInteract>();
        
        if (enableGPUInstancing)
        {
            EnableGPUInstancing();
        }
        
        SetupLODGroups();
        
        Debug.Log($"场景重新优化完成，处理了 {allComps.Length} 个构件");
    }

    /// <summary>
    /// 在编辑器中绘制距离剔除范围
    /// </summary>
    private void OnDrawGizmosSelected()
    {
        if (mainCamera == null && Camera.main != null)
        {
            mainCamera = Camera.main;
        }
        
        if (mainCamera != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(mainCamera.transform.position, cullingDistance);
        }
    }
}