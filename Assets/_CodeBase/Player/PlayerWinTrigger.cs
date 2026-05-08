using UnityEngine;

public class PlayerWinTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        Debug.Log("Player reached win zone!");

        EventBus.Instance.OnPlayerWon?.Invoke();

        Destroy(other.gameObject);
    }
}