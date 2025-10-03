using UnityEngine;

public class enemigos : MonoBehaviour
{
    //public Transform roxy;
    public Animator animator;
    public int daño;

    [SerializeField]private Transform suelo;
    [SerializeField] private float vel;
    [SerializeField] private float distancia;
    [SerializeField] private bool movDcha;    
    [SerializeField] private float intervaloSalto = 4f;
    [SerializeField] private float fSalto = 7f;
    [SerializeField] private LayerMask capaSuelo;

    private Rigidbody2D rb;
    private float tiempoSalto;
    private bool enSuelo;
    private bool salta = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        tiempoSalto = Time.time + intervaloSalto;
    }

    void FixedUpdate()
    {
        RaycastHit2D infoSuelo = Physics2D.Raycast(suelo.position, Vector2.down, distancia, capaSuelo);
        enSuelo = infoSuelo.collider != null;
        rb.linearVelocity = new Vector2(vel, rb.linearVelocity.y);
        //if (infoSuelo.collider == null ) {
        if (enSuelo && salta) { 
            salta = false;
        }
        if (!salta)
        {
            rb.linearVelocity = new Vector2(vel, rb.linearVelocity.y);
        }
        if (!enSuelo) 
        {
            gira();
        }
        if (enSuelo && Time.time >= tiempoSalto) //salto automatico
        {
            salto();
        }
    }
    void gira()
    {
        movDcha = !movDcha;
        transform.localScale = new Vector3(transform.localScale.x * -1,1,1);
        vel *= -1; //multiplicandolo
    }
    void salto()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, fSalto);
        tiempoSalto = Time.time + intervaloSalto; //para prox salto
        salta = true;
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(suelo.transform.position, suelo.transform.position + Vector3.down * distancia);
    }
    private void OnCollisionEnter2D(Collision2D colision)
    {//es necesario crear en otro script el metodo RecibirDaño para que roxy lo reciba
        if (colision.gameObject.CompareTag("Player"))
        {
            colision.gameObject.GetComponent<muerte>().RecibirDaño(daño);
        }
    }
}
