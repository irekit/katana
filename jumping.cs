using UnityEngine;

public class jumping : MonoBehaviour
{
    Rigidbody2D rb;
    [SerializeField] GameObject particles;
    void Start()
    {
        InvokeRepeating(nameof(Jump), 0, 2f);
        rb = GetComponent<Rigidbody2D>();
    }
    void Jump()
    {
        if (!particles.activeSelf)
        {
            rb.AddForce(Vector2.up * 700);
            rb.AddForce(Vector2.right * UnityEngine.Random.Range(-5, 5));
        }
    }
}
