using Dreamteck.Splines;
using Lean.Pool;
using UnityEngine;

[RequireComponent(typeof(Turret))]
public class TurretShooter : MonoBehaviour
{
    [SerializeField] Turret turret;
    [SerializeField] Projectile projectilePrefab;
    [SerializeField] Transform firePoint;
    [Tooltip("Ýki örnek arasý en fazla mesafe (hücre boyutunun oraný)")]
    [SerializeField, Range(0.1f, 0.5f)] float sampleSpacing = 0.25f;
    GridContext gridContext;
    double lastPercent = -1;

    private void Awake() => turret = GetComponent<Turret>();

    public void Init(GridContext context) => gridContext = context;


    public void ResetSweep() => lastPercent = -1;

    public void Sweep(SplineFollower follower)
    {
        if (!follower.enabled || follower.spline == null)
        {
            lastPercent = 0;
            return;
        }

        SweepTo(follower, follower.result.percent);
    }

    public void SweepTo(SplineFollower follower, double toPercent)
    {
        SplineComputer spline = follower.spline;
        if (spline == null) return;

        double fromPercent = lastPercent < 0 ? toPercent : lastPercent;
        lastPercent = toPercent;

        Vector3 turretOffset = transform.position - follower.transform.position;
        Vector3 muzzleOffset = firePoint.position - transform.position;

        float distance = Vector3.Distance(spline.EvaluatePosition(fromPercent), spline.EvaluatePosition(toPercent));
        float maxStep = LevelManager.Instance.gridComponent.cellSize.x * sampleSpacing;
        int steps = Mathf.Max(1, Mathf.CeilToInt(distance / maxStep));

        for (int i = 1; i <= steps; i++)
        {
            if (turret.projectileMagazine <= 0) return;

            double percent = fromPercent + (toPercent - fromPercent) * i / steps;
            Vector3 position = spline.EvaluatePosition(percent) + turretOffset;
            TryShootAt(position, position + muzzleOffset);
        }
    }

    void TryShootAt(Vector3 turretPos, Vector3 muzzlePos)
    {
        Vector2Int gridPos = WorldToGrid(turretPos);
        GridSide side = GetGridSide(gridPos);
        if (side == GridSide.None) return; // Köþede veya grid içinde, ateþ etme

        Block target = FindTargetBlock(gridPos, side);
        if (target == null) return;
        if (target.blockColor != turret.turretSO.TurretColor) return;
        if (target.isShot) return;

        SpawnProjectile(muzzlePos, target);
    }

    void SpawnProjectile(Vector3 spawnPos, Block block)
    {
        turret.Shot();
        block.isShot = true;
        var bullet = LeanPool.Spawn(projectilePrefab, spawnPos, Quaternion.identity);
        bullet.Fire(block, block.transform.position, turret.turretSO.projectileSpeed);
    }

    #region Grid iþlemleri
    GridSide GetGridSide(Vector2Int gridPos)
    {
        bool onBottom = gridPos.y < 0;
        bool onTop = gridPos.y >= gridContext.height;
        bool onLeft = gridPos.x < 0;
        bool onRight = gridPos.x >= gridContext.width;

        // Köþedeyse None döndür, ateþ etme
        if ((onBottom || onTop) && (onLeft || onRight)) return GridSide.None;

        if (onBottom) return GridSide.Bottom;
        if (onTop) return GridSide.Top;
        if (onLeft) return GridSide.Left;
        if (onRight) return GridSide.Right;

        return GridSide.None; // Grid'in içinde, ateþ etme
    }

    Block FindTargetBlock(Vector2Int gridPos, GridSide side)
    {
        switch (side)
        {
            case GridSide.Bottom:
                // Turret'in X hizasýnda, aþaðýdan yukarý tara
                for (int y = 0; y < gridContext.height; y++)
                    if (gridContext.grid[gridPos.x, y] != null) return gridContext.grid[gridPos.x, y];
                break;

            case GridSide.Top:
                // Turret'in X hizasýnda, yukarýdan aþaðý tara
                for (int y = gridContext.height - 1; y >= 0; y--)
                    if (gridContext.grid[gridPos.x, y] != null) return gridContext.grid[gridPos.x, y];
                break;

            case GridSide.Left:
                // Turret'in Z hizasýnda, soldan saða tara
                for (int x = 0; x < gridContext.width; x++)
                    if (gridContext.grid[x, gridPos.y] != null) return gridContext.grid[x, gridPos.y];
                break;

            case GridSide.Right:
                // Turret'in Z hizasýnda, saðdan sola tara
                for (int x = gridContext.width - 1; x >= 0; x--)
                    if (gridContext.grid[x, gridPos.y] != null) return gridContext.grid[x, gridPos.y];
                break;
        }
        return null;
    }

    Vector2Int WorldToGrid(Vector3 worldPos)
    {
        Vector3Int cell = LevelManager.Instance.gridComponent.WorldToCell(worldPos);
        return new Vector2Int(cell.x, cell.z);
    }

    #endregion
}