using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class AnimalMovement : MonoBehaviour
{
    [SerializeField] private float animalMoveSpeed = 1.5f;
    [SerializeField] private float waitTime = 1.5f;
    [SerializeField] private float margin = 0.3f;

    private Rigidbody2D rb;
    private Vector2 min, max, waypoint;
    private bool hasBounds;
    private bool isWaiting;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void SetBounds(Bounds b)
    {
        min = new Vector2(b.min.x + margin, b.min.y + margin);
        max = new Vector2(b.max.x - margin, b.max.y - margin);

        if (min.x > max.x) min.x = max.x = b.center.x;
        if (min.y > max.y) min.y = max.y = b.center.y;

        hasBounds = true;
        StopAllCoroutines();
        isWaiting = false;
        waypoint = RandomPoint();
    }

    private void FixedUpdate()
    {
        if (!hasBounds || isWaiting) return;

        Vector2 next = Vector2.MoveTowards(rb.position, waypoint, animalMoveSpeed * Time.fixedDeltaTime);
        rb.MovePosition(next);

        if (Vector2.Distance(next, waypoint) < 0.05f)
            StartCoroutine(WaitThenPickNext());
    }

    private IEnumerator WaitThenPickNext()
    {
        isWaiting = true;
        yield return new WaitForSeconds(waitTime);
        waypoint = RandomPoint();
        isWaiting = false;
    }

    private Vector2 RandomPoint()
    {
        return new Vector2(Random.Range(min.x, max.x), Random.Range(min.y, max.y));
    }
}