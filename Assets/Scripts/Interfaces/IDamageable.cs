using UnityEngine;

public interface IDamageable
{
    // incoming hit, feedback, and knockback force
    void TakeHit(float amount, Vector3 hitPoint, Vector3 hitNormal, float knockbackForce = 6f);
}