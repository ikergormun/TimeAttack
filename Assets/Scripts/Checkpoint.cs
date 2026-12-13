using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [SerializeField] float bonusTime = 15f;
    [SerializeField] bool isFinal;
    [SerializeField] Color activeColor = Color.green;

    bool activated;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (activated || !GameManager.Instance.IsPlaying) return;
        if (!other.TryGetComponent<PlayerController>(out _)) return;

        activated = true;
        if (TryGetComponent(out SpriteRenderer sr)) sr.color = activeColor;

        if (isFinal) GameManager.Instance.Win();
        else GameManager.Instance.ReachCheckpoint(transform.position, bonusTime);
    }
}
