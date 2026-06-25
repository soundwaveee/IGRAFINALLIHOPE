using UnityEngine;

public class FinisherZone : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (GameManager.Instance != null && GameManager.Instance.AllChestsCollected)
            {

                GameManager.Instance.FinishGame();
            }
            else
            {

                Debug.Log("Соберите все 3 сундука, чтобы завершить игру!");

            }
        }
    }
}