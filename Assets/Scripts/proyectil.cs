using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class proyectil : MonoBehaviour
{
    [SerializeField] private float vel;
    [SerializeField] private int daño;
    private Rigidbody2D rb;

    public void Update()
    {
        transform.Translate(Time.deltaTime * vel * Vector2.right);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && collision.TryGetComponent(out vida vida))
        {
            vida.daño(daño);
            Destroy(gameObject);
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    /*void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Destroy(gameObject, tiempoVida); // Destruir despu�s de un tiempo
    }*/

    /*public void Lanzar(Vector2 objetivo)
    {
        Vector2 direccion = (objetivo - (Vector2)transform.position).normalized;
        rb.linearVelocity = direccion * velocidad;
    }
        private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name); // Reiniciar nivel
        }

        Destroy(gameObject); // Destruir proyectil al chocar con cualquier cosa
    }*/
}