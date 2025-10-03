using UnityEngine;
using UnityEngine.SceneManagement;

public class limite : MonoBehaviour
{
    //public Canvas gameOverCanvas;
    private Rigidbody2D rb;

    /*private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }*/

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Debug.Log("Activando menu de muerte...");
            gameObject.SetActive(false);
            string currentSceneName = SceneManager.GetActiveScene().name;
            SceneManager.LoadScene(currentSceneName);
            //collision.GetComponent<muerte>().Morir();
            //gameOverCanvas.gameObject.SetActive(true);
            {
                //gameOverCanvas.gameObject.SetActive(true);
            }
        }
    }
}
