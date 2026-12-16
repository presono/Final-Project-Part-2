using System.Collections;
using UnityEngine;

public class PooledAutoReturn : MonoBehaviour, IPoolable
{
    [SerializeField] private float lifetime = 2f;

    private Coroutine returnRoutine;
    private ParticleSystem cachedParticles;

    // cache particle system reference
    private void Awake()
    {
        cachedParticles = GetComponent<ParticleSystem>();
    }

    // start lifetime timer on spawn
    public void OnSpawnFromPool()
    {
        if (cachedParticles != null)
        {
            cachedParticles.Clear();
            cachedParticles.Play();
        }

        if (returnRoutine != null)
            StopCoroutine(returnRoutine);

        returnRoutine = StartCoroutine(AutoReturnCoroutine());
    }

    // stop timer when returned
    public void OnReturnToPool()
    {
        if (returnRoutine != null)
        {
            StopCoroutine(returnRoutine);
            returnRoutine = null;
        }
    }

    // start timer when object is enabled
    private void OnEnable()
    {
        if (returnRoutine == null)
            returnRoutine = StartCoroutine(AutoReturnCoroutine());
    }

    // stop timer when object is disabled
    private IEnumerator AutoReturnCoroutine()
    {
        yield return new WaitForSeconds(lifetime);
        returnRoutine = null;

        if (ObjectPooler.Instance != null)
            ObjectPooler.Instance.ReturnToPool(gameObject);
        else
            Destroy(gameObject);
    }
}