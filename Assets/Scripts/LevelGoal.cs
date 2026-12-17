using UnityEngine;

// Trigger on the portal at the end of the ruins
[RequireComponent(typeof(BoxCollider2D))]
public class LevelGoal : MonoBehaviour
{
    void Awake() { GetComponent<BoxCollider2D>().isTrigger = true; }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController>() == null) return;
        if (GameManager.Instance != null) GameManager.Instance.CompleteLevel();
    }
}
