using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class TurretLinkVisual : MonoBehaviour
{
    private LineRenderer lr;
    private TurretLink link;

    [SerializeField] Vector3 offset = new Vector3(0, 0.2f, 0);

    Vector3 _lastA, _lastB;

    private void Awake()
    {
        lr = GetComponent<LineRenderer>();
        link = GetComponent<TurretLink>();
        lr.positionCount = 2;
        lr.enabled = false;
    }

    private void OnEnable()
    {
        link.OnLinkChanged += HandleLinkChanged;
        _lastA = _lastB = new Vector3(float.NaN, float.NaN, float.NaN);
    }
    private void OnDisable() => link.OnLinkChanged -= HandleLinkChanged;

    private void HandleLinkChanged(bool hasLink)
    {
        lr.enabled = hasLink;
    }

    private void LateUpdate()
    {
        var other = link.LinkedTurret;
        if (!lr.enabled || other.LinkedTurret == null) return;
        Vector3 a = transform.position + offset;
        Vector3 b = other.transform.position + offset;

        if ((a - _lastA).sqrMagnitude < 1e-6f && (b - _lastB).sqrMagnitude < 1e-6f) return;
        _lastA = a;
        _lastB = b;
        lr.SetPosition(0, a);
        lr.SetPosition(1, b);

    }
}