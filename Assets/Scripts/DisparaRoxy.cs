using System.Runtime.CompilerServices;
using UnityEngine;

public class DisparaRoxy : MonoBehaviour
{
    [SerializeField] private Transform puntoDispara;
    [SerializeField] private GameObject bolaPrefab;
   

    private void Update()
    {
        if (Input.GetKey(KeyCode.Q)) //disparar
        {
            disparar();
        }
    }
    private void disparar()
    {
        GameObject bola = Instantiate(bolaPrefab, puntoDispara.position, Quaternion.identity);
        bola bolita = bola.GetComponent<bola>();
        //Instantiate(bola, controlador.position, controlador.rotation);
        float direcX = transform.localScale.x > 0 ? 1 : -1;
        bolita.inicia(new Vector2(direcX,0));
    }
}

