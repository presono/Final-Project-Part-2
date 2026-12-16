public interface IPoolable
{
    // reset state when retrieved
    void OnSpawnFromPool();

    // cleanup state before returning
    void OnReturnToPool();
}