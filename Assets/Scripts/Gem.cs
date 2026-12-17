using UnityEngine;

// Collectible crystal: spins through its frames, floats up and down and gives points
[RequireComponent(typeof(SpriteRenderer), typeof(CircleCollider2D))]
public class Gem : MonoBehaviour
{
    public static int InScene; // how many gems the level started with

    public Sprite[] frames;
    public float framesPerSecond = 8f;
    public float bobHeight = 0.08f;
    public float bobSpeed = 3f;

    SpriteRenderer sr;
    Vector3 basePos;
    float offset;

    void Awake()
    {
        InScene++;
        sr = GetComponent<SpriteRenderer>();
        GetComponent<CircleCollider2D>().isTrigger = true;
        basePos = transform.position;
        offset = basePos.x; // gems don't all move in sync
    }

    void OnDestroy() { InScene--; }

    void Update()
    {
        float t = Time.time + offset;
        transform.position = basePos + Vector3.up * Mathf.Sin(t * bobSpeed) * bobHeight;
        if (frames != null && frames.Length > 0)
            sr.sprite = frames[Mathf.FloorToInt(t * framesPerSecond) % frames.Length];
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController>() == null) return;
        if (GameManager.Instance != null) GameManager.Instance.CollectGem();
        Destroy(gameObject);
    }
}
