using System;
using UnityEngine;

public class TurretSlotManager : MonoBehaviour
{
    public static TurretSlotManager Instance;

    public TurretSlot[] turretSlots;
    bool isCompacting = false;

    public event Action<bool> OnTurretPlaceChanged;
    bool wasAllFull;

    bool isActive = false;

    private void Awake()
    {
        Instance = this;

        for (int i = 0; i < turretSlots.Length; i++)
            turretSlots[i].OnFullChanged += HandleSlotChanged;
    }

    private void OnDisable()
    {
        for (int i = 0; i < turretSlots.Length; i++)
            turretSlots[i].OnFullChanged -= HandleSlotChanged;
    }

    public void Clear()
    {
        foreach (var item in turretSlots)
        {
            item.ClearState();
        }
    }

    public void Toggle()
    {
        isActive = !isActive;

        foreach (var slot in turretSlots)
        {
            slot.gameObject.SetActive(isActive);
        }
    }

    void HandleSlotChanged(bool _)
    {
        bool allFull = AreAllSlotsFull();

        if (allFull && !wasAllFull)
            PunchAllSlots();

        wasAllFull = allFull;
        OnTurretPlaceChanged?.Invoke(allFull);
    }

    bool AreAllSlotsFull()
    {
        for (int i = 0; i < turretSlots.Length; i++)
            if (!turretSlots[i].isFull) return false;

        for (int i = 0; i < turretSlots.Length; i++)
            turretSlots[i].ShowAndHideSlotParticle();

        return true;
    }

    void PunchAllSlots()
    {
        var ui = UIManager.Instance;
        for (int i = 0; i < turretSlots.Length; i++)
        {
            ui.PanelPunchAnimation(turretSlots[i].gameObject);
        }
    }

    public bool TryPlaceTurret(Turret turret)
    {
        if (isCompacting) return false;

        foreach (var slot in turretSlots)
        {
            if (!slot.isFull)
            {
                slot.Place(turret);
                return true;
            }
        }

        //Debug.Log("TurretManager Slotlar Dolu");
        GameEvent.TriggerLevelLose();
        return false;
    }

    public void CompactSlots()
    {
        isCompacting = true;

        int writeIndex = 0;

        for (int readIndex = 0; readIndex < turretSlots.Length; readIndex++)
        {
            if (!turretSlots[readIndex].isFull) continue;

            if (readIndex != writeIndex)
            {
                Turret t = turretSlots[readIndex].CurrentTurret;
                turretSlots[readIndex].ClearForCompact();
                turretSlots[writeIndex].Place(t, isCompacting: true);
            }

            writeIndex++;
        }

        isCompacting = false;
    }

    public TurretSlot GetSlotOf(Turret turret)
    {
        foreach (var slot in turretSlots)
        {
            if (slot.CurrentTurret == turret) return slot;
        }
        return null;
    }
}
