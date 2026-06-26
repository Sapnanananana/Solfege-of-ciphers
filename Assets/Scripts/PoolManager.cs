using UnityEngine;

public class PoolManager : MonoBehaviour
{
    public static PoolManager Instance { get; private set; }


    [SerializeField] private int floatingTextPoolSize = 10;
    private ObjectPool<FloatingText> floatingTextPool;
    [SerializeField] private FloatingText floatingTextPrefab;
    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this); return; }
        Instance = this;
    }

    private void Start()
    {
        CreatePools();
    }

    private void CreatePools()
    {
        floatingTextPool = new ObjectPool<FloatingText>(floatingTextPrefab, this.transform);
        floatingTextPool.Populate(floatingTextPoolSize);
    }
    public FloatingText GetFloatingText()
    {
        return floatingTextPool.GetPooledObject();
    }
}