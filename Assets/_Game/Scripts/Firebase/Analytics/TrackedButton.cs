using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class TrackedButton : MonoBehaviour
{
    [SerializeField] private string buttonId;
    [SerializeField] private string screen;

    private void Awake()
    {
        GetComponent<Button>().onClick.AddListener(
            () => Analytics.Service.LogButtonClick(buttonId, screen));
    }
}