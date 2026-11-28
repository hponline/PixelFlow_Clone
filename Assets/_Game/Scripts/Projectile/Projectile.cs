using DG.Tweening;
using Lean.Pool;
using UnityEngine;

public class Projectile : MonoBehaviour, IPoolable
{
    [SerializeField] TrailRenderer trailRenderer;
    Block target;
    int sessionId;
    Tween moveTween;

    private void OnEnable()
    {
        trailRenderer.Clear();
        trailRenderer.enabled = true;
    }
    private void OnDisable()
    {
        trailRenderer.Clear();
        trailRenderer.enabled = false;
    }

    public void Fire(Block target, Vector3 targetPos, float speed)
    {
        this.target = target;
        sessionId = LevelManager.Instance.SessionId;

        moveTween = transform
            .DOMove(targetPos, speed)
            .SetEase(Ease.Linear)
            .SetLink(gameObject, LinkBehaviour.KillOnDisable)
            .OnComplete(OnHit)
            .SetUpdate(true);
    }

    void OnHit()
    {
        bool valid = sessionId == LevelManager.Instance.SessionId
            && target != null 
            && target.gameObject.activeInHierarchy;
        if (valid) target.DestroyBlock();
        LeanPool.Despawn(gameObject);
    }

    public void OnDespawn()
    {
        ProjectileRegistry.Unregister(this);
        moveTween?.Kill();
        moveTween = null;
        target = null;
    }

    public void OnSpawn()
    {
        ProjectileRegistry.Register(this);
    }
}
