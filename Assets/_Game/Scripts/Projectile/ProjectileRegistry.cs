using Lean.Pool;
using System.Collections.Generic;

public static class ProjectileRegistry
{
    static readonly List<Projectile> active = new();

    public static void Register(Projectile bullet) => active.Add(bullet);
    public static void Unregister(Projectile bullet) => active.Remove(bullet);

    public static void DespawnAll()
    {
        for (int i = active.Count - 1; i >= 0; i--)
            LeanPool.Despawn(active[i]);
    }
}