using UnityEngine;

public class plataforma : MonoBehaviour
{
    /*public GameObject[] puntos;
    public float platVel = 2;
    private int puntosIndex = 0;*/

    public GameObject objeto;
    public Transform start;
    public Transform end;
    public float vel;
    private Vector3 mover;

    void Start()
    {
        mover = end.position;
    }
    void Update()
    {
        objeto.transform.position = Vector3.MoveTowards(objeto.transform.position, mover,vel*Time.deltaTime);
        if(objeto.transform.position == end.position)
        {
            mover = start.position;
        }
        if (objeto.transform.position == start.position)
        {
            mover = end.position;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.gameObject.transform.SetParent(transform);
        }
    }

    /// por tema de que el objeto solo puede estar subido a la plataforma si es su hijo los siguientes metodos lo que
    /// hacen es convertir al objeto en hijo de la plataforma si lo toca y desactivarlo si no lo toca
    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.gameObject.transform.SetParent(null);
        }
    }
}
