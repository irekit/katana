using UnityEngine;
using UnityEngine.SceneManagement;
public class nexttrigg : MonoBehaviour
{
    //trigger next scene
    public void Trigg()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}
