using UnityEngine;
using UnityEngine.UI;
public class buttonprice : MonoBehaviour
{
    [SerializeField] int price;
    GameObject player;
    [SerializeField] bool col;
    [SerializeField] SpriteRenderer katana;
    [SerializeField] Color colo;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
    }
    public void Buyed()
    {
        player.GetComponent<controller>().coins_num -= price;
        if (col)
        {
            katana.color = colo;
        }
    }
    // Update is called once per frame
    void Update()
    {
        if(player.GetComponent<controller>().coins_num < price)
        {
            GetComponent<Button>().interactable = false;
        }
        else
        {
            GetComponent<Button>().interactable = true;
        }
    }
}
