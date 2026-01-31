using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 构件对象池 - 复用构件对象，减少GC
/// </summary>
public class ComponentPool : MonoBehaviour
{
    public static ComponentPool Instance;

    [System.Serializable]
    public class PoolItem
    {
        public ComponentInteract componentPrefab; // 构件预制体
        public int poolSize; // 池大小
        public List<ComponentInteract> poolList; // 对象池列表
    }

    [Header("对象池配置")]
    public PoolItem[] poolItems;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        // 初始化对象池
        InitPool();
    }

    /// <summary>
    /// 初始化对象池
    /// </summary>
    private void InitPool()
    {
        foreach (var item in poolItems)
        {
            item.poolList = new List<ComponentInteract>();
            for (int i = 0; i < item.poolSize; i++)
            {
                ComponentInteract comp = Instantiate(item.componentPrefab, transform);
                comp.gameObject.SetActive(false);
                item.poolList.Add(comp);
            }
        }
    }

    /// <summary>
    /// 从对象池获取构件
    /// </summary>
    public ComponentInteract GetComponentFromPool(ComponentInteract.ComponentType compType)
    {
        foreach (var item in poolItems)
        {
            if (item.componentPrefab.componentType == compType)
            {
                // 查找未激活的构件
                foreach (var comp in item.poolList)
                {
                    if (!comp.gameObject.activeInHierarchy)
                    {
                        comp.gameObject.SetActive(true);
                        return comp;
                    }
                }

                // 池已满，创建新构件
                ComponentInteract newComp = Instantiate(item.componentPrefab, transform);
                item.poolList.Add(newComp);
                return newComp;
            }
        }

        return null;
    }

    /// <summary>
    /// 回收构件到对象池
    /// </summary>
    public void ReturnComponentToPool(ComponentInteract comp)
    {
        comp.gameObject.SetActive(false);
        comp.transform.SetParent(transform);
    }
}
