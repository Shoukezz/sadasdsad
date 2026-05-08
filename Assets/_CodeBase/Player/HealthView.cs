using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class HealthView : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI hp;

    public void Initialize(Health health)
    {
        if (EventBus.Instance == null) return;

        EventBus.Instance.OnHealthChanged += Show;
        Show(health.HealthPonits);
    }
    public void Show(int health)
    {
        hp.text = "HP: " + health.ToString();
    }

    private void OnDestroy()
    {
        if (EventBus.Instance == null) return;

        EventBus.Instance.OnHealthChanged -= Show;
    }
}
