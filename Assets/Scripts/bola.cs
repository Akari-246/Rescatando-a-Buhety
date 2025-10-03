using UnityEngine;

public class bola : MonoBehaviour
{
    [SerializeField] private float vel;
    [SerializeField] private float daño;
    private Vector2 direc;

    public void inicia(Vector2 dir)
    {
        direc = dir;
    }
    private void Update()
    {
        transform.Translate(direc * vel * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("enemy"))
        {
            other.GetComponent<nia>().RecibeDanio(Vector2.right, 1);
            Destroy(gameObject);
        }
    }
}
