using UnityEngine;

public class DungeonKey : MonoBehaviour
{
    public bool IsCollected { get; private set; }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerHealth>() == null)
        {
            return;
        }

        IsCollected = true;
        gameObject.SetActive(false);
    }
}