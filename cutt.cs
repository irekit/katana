using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
public class cutt : MonoBehaviour
{
    public GameObject txt;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    IEnumerator Start()
    {
        txt.SetActive(false);
        yield return new WaitForSeconds(4);
        txt.SetActive(true);
        yield return new WaitForSeconds(4);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}
