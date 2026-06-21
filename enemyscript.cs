using UnityEngine;

public class enemyscript : MonoBehaviour
{
    public float health = 100;
    Rigidbody2D rb;
    public Quaternion rot;
    public GameObject particles;
    private GameObject playe;
    private AudioSource sourc;
    void Start()
    {
        sourc = GetComponent<AudioSource>();
        rb = GetComponent<Rigidbody2D>();
        rot = transform.rotation;
        particles.SetActive(false);
        playe = GameObject.FindGameObjectWithTag("Player");
    }
    void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("Respawn"))
        {
            if (!particles.activeSelf)
            {
                playe.GetComponent<controller>().coins_num += 3;
                sourc.Play();
            }
            rb.AddForce(Vector2.up * 300);
            rb.constraints = RigidbodyConstraints2D.None;
            rb.AddTorque(30);
            gameObject.tag = "Untagged";
            particles.SetActive(true);
        }
    }
    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.gameObject.CompareTag("damageenemy"))
        {
            health -= playe.GetComponent<controller>().dmg;
            if(health <= 0)
            {
                if (!particles.activeSelf)
                {
                    playe.GetComponent<controller>().coins_num += 3;
                    sourc.Play();
                }
                rb.AddForce(Vector2.up * 300);
                rb.constraints = RigidbodyConstraints2D.None;
                rb.AddTorque(30);
                gameObject.tag = "Untagged";
                particles.SetActive(true);
            }
            if(col.gameObject.transform.position.x < transform.position.x)
            {
                rb.AddForce(Vector2.right * 200);
                playe.GetComponent<Rigidbody2D>().AddForce(new Vector2(-200, 1));
            }
            else
            {
                rb.AddForce(Vector2.left * 200);
                playe.GetComponent<Rigidbody2D>().AddForce(new Vector2(200, 1));
            }
            
        }
        if (col.gameObject.CompareTag("Respawn"))
        {
            if (!particles.activeSelf)
            {
                playe.GetComponent<controller>().coins_num += 3;
                sourc.Play();
            }
            rb.AddForce(Vector2.up * 300);
            rb.constraints = RigidbodyConstraints2D.None;
            rb.AddTorque(30);
            gameObject.tag = "Untagged";
            particles.SetActive(true);
        }
    }
}
