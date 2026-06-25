using UnityEngine;

public class Chest : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {

        if (other.CompareTag("Player"))
        {

            GameManager.Instance.CollectChest();

            Destroy(gameObject);
        }
    }
}