using System;
using System.Collections.Generic;
using UnityEngine;

public class VFXManager : MonoBehaviour
{
    [Serializable]
    public struct VFXEntry
    {
        public VFXType type;
        public GameObject prefab;
    }

    [SerializeField] private VFXEvent vfxEvent;
    [SerializeField] private List<VFXEntry> vfxLibrary = new();

    private readonly Dictionary<VFXType, GameObject> vfxLookup = new();

    // populate vfx type lookup table
    private void Awake()
    {
        foreach (var entry in vfxLibrary)
        {
            if (entry.prefab != null)
                vfxLookup[entry.type] = entry.prefab;
        }
    }

    // subscribe to vfx event
    private void OnEnable()
    {
        if (vfxEvent != null)
            vfxEvent.Raised += SpawnVFX;
    }

    // unsub from vfx event
    private void OnDisable()
    {
        if (vfxEvent != null)
            vfxEvent.Raised -= SpawnVFX;
    }

    // resolve prefab from type and spawn 
    public void SpawnVFX(VFXType type, Vector3 position, Quaternion rotation)
    {
        if (!vfxLookup.TryGetValue(type, out GameObject prefab) || prefab == null)
            return;

        if (ObjectPooler.Instance != null)
            ObjectPooler.Instance.Spawn(prefab, position, rotation);
        else
            Instantiate(prefab, position, rotation);
    }
}