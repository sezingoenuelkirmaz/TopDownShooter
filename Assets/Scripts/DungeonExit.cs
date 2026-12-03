using UnityEngine;

public class DungeonExit : MonoBehaviour
{
    [SerializeField] private DungeonKey key;
    [SerializeField] private GameObject winPanel;

    public bool HasWon { get; private set; }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (HasWon || key == null || !key.IsCollected)
        {
            return;
        }

        PlayerHealth player = other.GetComponentInParent<PlayerHealth>();
        if (player == null || player.IsDead)
        {
            return;
        }

        HasWon = true;
        Debug.Log("YOU WIN!");

        if (winPanel != null)
        {
            winPanel.SetActive(true);
        }
    }
}