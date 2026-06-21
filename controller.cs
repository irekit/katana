using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections;
using System.Collections.Generic;
public class controller : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        init_pos = transform.position;
        coins = GameObject.FindGameObjectsWithTag("coin");
        enemies = GameObject.FindGameObjectsWithTag("enemy");
        enems = new Vector3[enemies.Length];
        for(int i = 0; i < enemies.Length; i++)
        {
            enems[i] = enemies[i].transform.position;
        }
        attack.SetActive(false);
        loc_x = attack.transform.localPosition.x;
        anim = GetComponent<Animator>();
        sourc = GetComponent<AudioSource>();
    }
    int dir = 0;
    Rigidbody2D rb;
    const float forc = 150;
    const float max_accel = 7.5f;
    const float jumpForce = 20;
    float grt = 0;
    [SerializeField] private SpriteRenderer katanarend;
    //initial player position
    Vector3 init_pos;
    bool grounded = false;
    GameObject[] coins;
    [SerializeField] GameObject cam;
    [SerializeField] GameObject attack;
    Vector3[] enems;
    GameObject[] enemies;
    //attack's localposition x
    float loc_x;
    float smoth;
    float att_false = 0;
    int right = 0;
    int init_right = 0;
    float health = 100;
    public int coins_num = 0;
    float katana_tim = 0;
    public float dmg = 20f;
    public float reload_time = 0.3f;
    public float hit_dmg = 20f;
    [SerializeField]Image healthbar;
    [SerializeField] TMP_Text txt;
    AudioSource sourc;
    Animator anim;
    [SerializeField] SpriteRenderer katana;
    // Update is called once per frame
    public void Heal(float amount)
    {
        health += amount;
        if (health > 100) health = 100;
    }
    public void SetDmg(float dm)
    {
        dmg = dm;
    }
    public void SetReload(float rl)
    {
        reload_time = rl;
    }
    public void SetHit(float ht)
    {
        hit_dmg = ht;
    }
    void Update()
    {
        if(katana_tim > 0)
        {
            katana_tim -= Time.deltaTime;
        }
        healthbar.fillAmount = health / 100f;
        txt.text = coins_num.ToString();
        if(att_false > 0)
        {
            att_false -= Time.deltaTime;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0.1f);
            if (att_false <= 0)
            {
                attack.SetActive(false);
            }

            anim.SetInteger("dir", right);
        }
        else
        {

            anim.SetInteger("dir", dir);
        }
        if (smoth < dir * 6 - 1)
        {
            smoth += 10 * Time.deltaTime;
        }
        if(smoth > dir * 6 + 1)
        {
            smoth -= 10*Time.deltaTime;
        }
        cam.transform.position = new Vector3(Mathf.Clamp(cam.transform.position.x, transform.position.x - 1 + smoth, transform.position.x + 1 + smoth), cam.transform.position.y, cam.transform.position.z);
        if (Keyboard.current.rightArrowKey.isPressed || Keyboard.current.dKey.isPressed)
        {
            dir = 1;
            right = 1;
            attack.transform.localPosition = new Vector3(loc_x, attack.transform.localPosition.y, 0);
            GetComponent<SpriteRenderer>().flipX = false;
            katanarend.flipX = true;
        }
        else if (Keyboard.current.leftArrowKey.isPressed || Keyboard.current.aKey.isPressed)
        {
            dir = -1;
            right = -1;
            attack.transform.localPosition = new Vector3(-loc_x, attack.transform.localPosition.y, 0);
            GetComponent<SpriteRenderer>().flipX = true;
            katanarend.flipX = false;
        }
        else
        {
            dir = 0;
        }
        if ((Keyboard.current.rightArrowKey.isPressed && Keyboard.current.leftArrowKey.isPressed) || (Keyboard.current.aKey.isPressed && Keyboard.current.dKey.isPressed))
        {
            dir = 0;
        }
        Vector3 downed = transform.position;
        downed.y -= 1.01f;
        downed.x -= 0.4f;
        RaycastHit2D groun = Physics2D.Raycast(downed, Vector2.right, 0.8f);
        if (groun.collider != null)
        {
            grounded = true;
            grt = 0.13f;
        }
        else
        {
            //grt = ground timer
            grt -= Time.deltaTime;
            if (grt <= 0)
            {
                grounded = false;
            }
        }
        //jumping
        if (grounded && (Keyboard.current.upArrowKey.wasPressedThisFrame || Keyboard.current.wKey.wasPressedThisFrame))
        {
            grounded = false;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x * 0.9f, jumpForce);
        }
        if ((Keyboard.current.spaceKey.wasPressedThisFrame) && katana_tim <= 0)
        {
            katana_tim = reload_time;
            attack.SetActive(true);
            att_false = 0.2f;
            init_right = right;
            rb.linearVelocity = new Vector2(init_right * 2, 0.1f);
        }
        anim.SetBool("ground", grounded);
    }
    void FixedUpdate()
    {
        //movement logic
        if (Mathf.Abs(rb.linearVelocity.x) <= max_accel)
        {
            rb.AddForce(Vector2.right * dir * forc);

        }
        if (grounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x * 0.9f, Mathf.Clamp(rb.linearVelocity.y, -15, 5000));
        }
        else
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x * 0.98f, Mathf.Clamp(rb.linearVelocity.y, -15, 5000));
        }
           
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Respawn"))
        {
            Respawn();
        }
        if (collision.gameObject.CompareTag("enemy"))
        {
            Rigidbody2D rbe = collision.gameObject.GetComponent<Rigidbody2D>();
            health -= hit_dmg;
            if(collision.gameObject.transform.position.x < transform.position.x)
            {
                rbe.AddForce(Vector2.left * 150);
                rb.AddForce(new Vector2(1000, 500));
            }
            else
            {
                rbe.AddForce(Vector2.right * 150);
                rb.AddForce(new Vector2(-1000, 500));
            }

            if (health <= 0)
            {
                Respawn();
            }
        }
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Respawn"))
        {
            Respawn();
        }
        if (collision.gameObject.CompareTag("coin"))
        {
            coins_num++;
            sourc.Play();
            collision.gameObject.SetActive(false);
        }
    }
    void Respawn()
    {
        health = 100;
        coins_num = 0;
        dmg = 20f;
        reload_time = 0.3f;
        hit_dmg = 20f;
        katana.color = Color.white;
        transform.position = init_pos;
        rb.linearVelocity = Vector2.zero;
        for(int i = 0; i < coins.Length; i++)
        {
            coins[i].SetActive(true);
        }
        for(int i = 0; i < enemies.Length; i++)
        {
            enemies[i].tag = "enemy";
            enemies[i].SetActive(true);
            enemies[i].transform.position = enems[i];
            enemies[i].GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
            enemies[i].transform.rotation = enemies[i].GetComponent<enemyscript>().rot;
            enemies[i].GetComponent<Rigidbody2D>().angularVelocity = 0;
            enemies[i].GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezeRotation;
            enemies[i].GetComponent<enemyscript>().health = 100;
            enemies[i].GetComponent<enemyscript>().particles.SetActive(false);
        }
        StartCoroutine(SetZeroNext());
    }
    IEnumerator SetZeroNext()
    {
        yield return null;
        rb.linearVelocity = Vector2.zero;
    }
}
