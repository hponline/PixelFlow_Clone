using UnityEngine;
using Dreamteck.Splines;
using Lean.Pool;
using System;
using System.Collections.Generic;
using NaughtyAttributes;

public class TurretManager : MonoBehaviour
{
    public static TurretManager Instance;

    public event Action OnTurretSpeedChanged;

    [SerializeField] SplineComputer spline;

    [Header("Turret")]
    [SerializeField] float speed = 5f;
    [SerializeField] Turret[] turretPrefabs;
    [SerializeField] Transform turretContainer;
    [SerializeField] float boostedSpeed = 10f;
    [SerializeField, Range(0, 10)] int lowTurretThreshold = 5;

    [SerializeField] private int initialTurretCount;
    [SerializeField] private bool isSpeedBoosted;

    GridContext gridContext;

    [SerializeField] List<Turret> turretLocks = new();
    public List<GameObject> activeTurret = new();

    bool isActive = false;

    void Awake()
    {
        Instance = this;
    }
    private void OnEnable()
    {
        GameEvent.OnLevelChanged += OnHandleTurretLocks;
        GameEvent.OnLevelCompleted += ClearLocksTurretList;
        GameEvent.OnLevelChanged += HandleResetActiveTurret;

        Turret.OnTurretDestroyed += HandleTurretDestroyed;

    }
    private void OnDisable()
    {
        GameEvent.OnLevelChanged -= OnHandleTurretLocks;
        GameEvent.OnLevelCompleted -= ClearLocksTurretList;
        GameEvent.OnLevelChanged -= HandleResetActiveTurret;

        Turret.OnTurretDestroyed -= HandleTurretDestroyed;
    }

    private void Start()
    {
        TurretLocks();
        ResetActiveTurret();
    }

    void HandleResetActiveTurret(int value) => ResetActiveTurret();


    void ResetActiveTurret()
    {
        isSpeedBoosted = false;
        initialTurretCount = activeTurret.Count;
    }

    [Button]
    public void TurretSpeed()
    {
        OnTurretSpeedChanged?.Invoke();
    }

    public void Toggle()
    {
        isActive = !isActive;

        foreach (var slot in activeTurret)
        {
            slot.gameObject.SetActive(isActive);
        }
    }

    public Turret SpawnTurretWithAmmo(TileType color, int ammo, TurretUnlockState state)
    {
        Turret prefab = GetTurretPrefabByColor(color);
        Turret turret = LeanPool.Spawn(prefab, turretContainer);

        activeTurret.Add(turret.gameObject);

        turret.Init(gridContext, ammo, state);
        if (state == TurretUnlockState.Locked)
            turretLocks.Add(turret);

        turret.enabled = false;
        TurretInventory.Instance.AddTurret(turret.gameObject);
        return turret;
    }

    void OnHandleTurretLocks(int value)
    {
        TurretLocks();
    }

    void TurretLocks()
    {
        foreach (var turret in turretLocks)
        {
            turret.GetComponent<TurretMaterial>().TurretLock();
        }
    }

    public void ClearAllTurrets()
    {
        for (int i = activeTurret.Count - 1; i >= 0; i--)
        {
            var go = activeTurret[i];
            if (go == null) continue;

            if (go.TryGetComponent(out Turret t))
                t.ResetForRestart();

            go.transform.SetParent(turretContainer);
            LeanPool.Despawn(go);
        }

        activeTurret.Clear();
        turretLocks.Clear();
        TurretInventory.Instance.Clear();
        TurretSlotManager.Instance.Clear();
        isSpeedBoosted = false;
    }

    void RemoveActiveTurret(GameObject turret)
    {
        activeTurret.Remove(turret);
        CheckSpeedBoost();
    }

    void HandleTurretDestroyed(Turret turret)
    {
        RemoveActiveTurret(turret.gameObject);
    }

    void CheckSpeedBoost()
    {
        int currentTurret = initialTurretCount / lowTurretThreshold;
        if (!isSpeedBoosted && activeTurret.Count <= currentTurret)
        {
            //Debug.Log("boost");
            isSpeedBoosted = true;
            TurretSpeed();
        }
    }

    void ClearLocksTurretList()
    {
        turretLocks.Clear();
    }

    Turret GetTurretPrefabByColor(TileType color)
    {
        foreach (var prefab in turretPrefabs)
        {
            if (prefab.turretSO.TurretColor == color)
                return prefab;
        }

        Debug.Log($"Prefab bulunamadý: {color}");
        return turretPrefabs[0];
    }

    public void SetGridContext(GridContext context)
    {
        gridContext = context;
    }

    public Vector3 GetSplinePosition()
    {
        Vector3 splineStartPos = (Vector3)spline.GetPoint(0).position;
        return splineStartPos;
    }

    public void TurretSendToSpline(Turret turret, Action onComplete = null)
    {
        var plateManager = PlatePoolManager.Instance;
        if (!plateManager.TryGetPlate(out Plate plate))
        {
            //Debug.Log("Boþ plate yok");
            return;
        }
        turret.enabled = false;
        float currentSpeed = isSpeedBoosted ? boostedSpeed : speed;
        plate.Init(spline, currentSpeed, turret, plateManager, onComplete);
    }

    public bool HasFreePlates(int count)
    {
        return PlatePoolManager.Instance.AvailableCount >= count;
    }

}