using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerMove : MonoBehaviour
{
    public float vel = 5f;
    public float fSalto = 6f;
    public float fRebote = 6f;
    public float lRaycast = 0.1f;
    public LayerMask capaSuelo;
    public int vida = 3;

    private bool enSuelo;
    private Rigidbody2D rb;
    private bool atacando;
    private bool recibeDanio;
    public bool muerto;
    public Animator animator;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (!muerto)
        {
            if (!atacando)
            {
                Movimiento();
                RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, lRaycast, capaSuelo);
                enSuelo = hit.collider != null; //para que colisione con el suelo

                if (enSuelo && Input.GetKeyDown(KeyCode.Space))
                {
                    rb.AddForce(new Vector2(0f, fSalto), ForceMode2D.Impulse);
                }
            }

            if (Input.GetKeyDown(KeyCode.Q) && !atacando && enSuelo)
            {
                Atacando();
            }
            
        }   
        animator.SetBool("ensuelo", enSuelo);
        animator.SetBool("atacando", atacando);
        animator.SetBool("recibeDanio", recibeDanio);
    }
    public void Movimiento()
    {
        float velX = Input.GetAxis("Horizontal") * Time.deltaTime * vel;

        animator.SetFloat("move", velX * vel);
        if (velX < 0)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }
        else if (velX > 0)
        {
            transform.localScale = new Vector3(1, 1, 1);
        }
        Vector3 posicion = transform.position;
        if (!recibeDanio)
        {
            transform.position = new Vector3(velX + posicion.x, posicion.y, posicion.z);
        }
    }

    public void RecibeDanio(Vector2 direc, int cantDanio)
    {
        if (!recibeDanio)
        {
            recibeDanio = true;
            vida -= cantDanio;
            if (vida <= 0)
            {
                muerto = true;
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
            if (!muerto)
            {
                Vector2 rebote = new Vector2(transform.position.x - transform.position.x, 0.5f).normalized;
                rb.AddForce(rebote * fRebote, ForceMode2D.Impulse);
            }
            
        }
    }
    public void desactivaDanio()
    {
        recibeDanio = false;
        rb.linearVelocity = Vector2.zero;
    }
    public void Atacando()
    {
        atacando = true;
    }
    public void desactivaAtaque()
    {
        atacando = false;
    }
    private void OnDrawGizmos() //para que dibuje figuras imaginarias y asi sepa de donde nace el vector y hacia donde va
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, transform.position + Vector3.down * lRaycast);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "platMovil")
        {
            transform.parent = collision.transform;
        }
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "platMovil")
        {
            if (collision.transform !=null && collision.gameObject.activeInHierarchy) { 
                transform.SetParent(null);
            }
        }
    }
}
