using System.Collections;
using UnityEngine;

public class disparar : MonoBehaviour
{
    public Transform controlador;
    public float distanciaL;
    public LayerMask capa;
    public bool jugadorRango;
    public float tiemoEntreProy;
    public float tiemoUltimoProy;
    public GameObject proyectil;
    public float tiempoEsperaProy;
    public Animator animator;

    //private Transform player;

    private void Update()
    {
        jugadorRango = Physics2D.Raycast(controlador.position, transform.right, distanciaL, capa );
        if (jugadorRango)
        {
            if(Time.time > tiemoEntreProy + tiemoUltimoProy)
            {
                tiemoUltimoProy = Time.time;
                animator.SetTrigger("disparar");
                Invoke(nameof(Disparar), tiempoEsperaProy);
            }
        }
    }

    private void Disparar()
    {
        Instantiate(proyectil, controlador.position, controlador.rotation);
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.magenta;
        Gizmos.DrawLine(controlador.position, controlador.position + transform.right * distanciaL);
    }
    /*IEnumerator DispararPeriodicamente()
    {
        while (true)
        {
            yield return new WaitForSeconds(tiempoEntreDisparos);
            Disparar();
        }
    }
        private void Disparar()
    {
        if (player == null) return; // Si el jugador no existe, no disparar

        GameObject proyectil = Instantiate(proyectilPrefab, puntoDisparo.position, Quaternion.identity);
        proyectil scriptProyectil = proyectil.GetComponent<proyectil>();

        if (scriptProyectil != null)
        {
            scriptProyectil.Lanzar(player.position);
        }
    }*/
}
