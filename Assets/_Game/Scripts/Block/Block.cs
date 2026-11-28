using DG.Tweening;
using Lean.Pool;
using System;
using UnityEngine;

public class Block : MonoBehaviour, IPoolable
{
    public static event Action<Block> OnBlockDestroyed;

    public TileType blockColor;
    public int sessionId;
    public bool isShot = false;
    public int ring;

    public int gridX;
    public int gridZ;

    [SerializeField, Range(0, 1)] float punchForce = 0.2f;
    bool isDestroying;
    Vector3 baseScale;

    private void Awake() => baseScale = transform.localScale;

    public void DestroyBlock()
    {
        if (isDestroying) return;
        if (sessionId != LevelManager.Instance.SessionId) return;
        isDestroying = true;

        transform.DOPunchScale(Vector3.one * punchForce, GameTags.Animation.DOTWEEN_BLOCK_DEAD_DURATION).SetEase(Ease.InBack).OnComplete(() =>
        {
            OnBlockDestroyed?.Invoke(this);
            LeanPool.Despawn(gameObject);
        }).SetLink(gameObject, LinkBehaviour.KillOnDestroy).SetUpdate(true);
    }

    public void OnSpawn()
    {
        transform.localScale = baseScale;
        isShot = false;
        isDestroying = false;
        sessionId = LevelManager.Instance.SessionId;
    }

    public void OnDespawn()
    {
        transform.DOKill();
        isShot = false;
        isDestroying = false;
    }
}
