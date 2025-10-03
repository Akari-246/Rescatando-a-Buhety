using UnityEngine;
using UnityEngine.SceneManagement;

public class nivel : MonoBehaviour
{   private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.transform.CompareTag("Player"))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }
}
