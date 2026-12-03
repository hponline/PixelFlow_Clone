using TMPro;
using UnityEngine;

public enum TurretUnlockState
{
    Unlocked,
    Locked
}
public class TurretMaterial : MonoBehaviour
{
    [SerializeField] Turret turret;
    [SerializeField] TurretUnlockState currentState;

    [SerializeField] Material defaultMaterial;
    [SerializeField] Renderer targetMaterial;
    [SerializeField] Material lockedMaterial;
    [SerializeField] TextMeshPro defaultTxt;
    [SerializeField] TextMeshPro targetTxt;
    //[SerializeField] Outline outline;

    [SerializeField] GameObject visualObj;

    private void OnEnable()
    {
        defaultMaterial = visualObj.GetComponent<Renderer>().sharedMaterial;
    }

    public void SetState(TurretUnlockState state)
    {
        currentState = state;
        UpdateVisual();
    }

    void UpdateVisual()
    {
        switch (currentState)
        {
            case TurretUnlockState.Unlocked:
                targetMaterial.sharedMaterial = defaultMaterial;
                defaultTxt.SetText("{0}", turret.projectileMagazine);
                break;
            case TurretUnlockState.Locked:
                targetMaterial.sharedMaterial = lockedMaterial;
                defaultTxt.SetText("?");
                break;
            default:
                break;
        }
    }

    public void TurretLock()
    {
        SetState(TurretUnlockState.Locked);        
        //outline.enabled = true;
    }

    public void TurretUnlock()
    {
        SetState(TurretUnlockState.Unlocked);
        //outline.enabled = false;
    }
}
