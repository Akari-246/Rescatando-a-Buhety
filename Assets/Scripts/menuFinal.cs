using UnityEngine;
using UnityEngine.SceneManagement;

public class menuFinal : MonoBehaviour
{
    public void Play()
    {
        //SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        SceneManager.LoadScene("InicMenu");
    }

    public void Quit()
    {
        Application.Quit();
    }
}
