using UnityEngine;

public class nia : MonoBehaviour
{
    public Transform jugador;
    public float detectionRadio = 0.5f;
    public float vel = 2f;
    public int vida = 5;

    private Rigidbody2D rb;
    private Vector2 movement;
    private bool enMovimiento;
    private bool recibeDanio;
    private Animator animator;
    private bool playerVivo;

    public ultimoDialogo dialogos;

    [SerializeField] private Collider2D ataqColl;

    private void Start()
    {
        playerVivo = true;
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        if(playerVivo)
        {
            Movimiento();
        }        
        animator.SetBool("enMovimiento", enMovimiento);
        animator.SetBool("danio", recibeDanio);
    }

    private void Movimiento()
    {
        float distToPlayer = Vector2.Distance(transform.position, jugador.position);

        if (distToPlayer < detectionRadio)
        {
            Vector2 direc = (jugador.position - transform.position).normalized;
            if (direc.x < 0)
            {
                transform.localScale = new Vector3(-1, 1, 1);
            }
            if (direc.x > 0)
            {
                transform.localScale = new Vector3(1, 1, 1);
            }
            movement = new Vector2(direc.x, 0);
            enMovimiento = true;
        }
        else
        {
            movement = Vector2.zero;
            enMovimiento = false;
        }
        if (!recibeDanio)
            rb.MovePosition(rb.position + movement * vel * Time.deltaTime);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Vector2 direcDanio = new Vector2(transform.position.x, 0);
            collision.gameObject.GetComponent<PlayerMove>().RecibeDanio(direcDanio, 1);
            playerVivo = !collision.gameObject.GetComponent<PlayerMove>().muerto;
            if (!playerVivo)
            {
                enMovimiento = false;
            }
        }
    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("bola"))
        {
            Vector2 direcDanio = new Vector2(collision.gameObject.transform.position.x, 0);
            RecibeDanio(direcDanio, 1);
        } else if (collision.CompareTag("Player") && ataqColl.enabled) //hace daño si el ataque está activo
        {
            Vector2 direcDanio = new Vector2(transform.position.x, 0);
            collision.gameObject.GetComponent<PlayerMove>().RecibeDanio(direcDanio, 1);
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
                animator.SetTrigger("Muerte");
                Destroy(gameObject);
            } else
            {
                Vector2 rebote = new Vector2(transform.position.x - transform.position.x, 0.5f).normalized;
                rb.AddForce(rebote * 6f, ForceMode2D.Impulse);
            }
            
        }
    }
    public void desactivaDanio()
    {
        recibeDanio = false;
        rb.linearVelocity = Vector2.zero;
    }
     public void ActivarAtaque()
    {
        if (ataqColl != null)
        {
            ataqColl.enabled = true;
        }
    }

    public void DesactivarAtaque()
    {
        if (ataqColl != null)
        {
            ataqColl.enabled = false;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRadio);
    }

    private void OnBecameInvisible() //para que no detecte que no este visible en camara
    {
        if (!dialogos.dialogoStart)
        {
            string[] dialogoNia = {
            "Nia: ¡Oh no! No tenía pensado caerme",
            "Nia: ¿Por qué yo? ¿Por qué tengo que ser tan torpe? Se suponía que no debía de pasar esto",
            "Nia: Esta vez te has salido con la tuya, Roxy.",
            "Nia: ¡Ahh! ¡Qué daño!",
            "Roxy: ...",
            "Roxy: Pues nada, eso fue todo, supongo. Iré a por Buhety."
            };

            dialogos.iniciaDialogoNia(dialogoNia); // Llamar al diálogo

        }
    }
}
