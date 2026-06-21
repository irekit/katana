using UnityEngine;

public class parallax : MonoBehaviour
{
    private GameObject playe;
    [SerializeField] float parallax_mult;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playe = GameObject.FindGameObjectWithTag("MainCamera");
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = new Vector3(playe.transform.position.x * parallax_mult, transform.position.y, 0);
    }
}
