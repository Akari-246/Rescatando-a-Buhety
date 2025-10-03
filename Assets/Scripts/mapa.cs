using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public GameObject suelo;
    public Renderer fondo;
    public List<GameObject> suelos;
    public float vel = 2;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    //int anchoPantalla = Mathf.CeilToInt(Camera.main.orthographicSize * 2 * Screen.width / Screen.height);
    //int cantidadSuelos = anchoPantalla + 20;
        //creando el mapa
        for (int i = 0; i < 100; i++)
        {
            suelos.Add(Instantiate(suelo, new Vector2(-10 + i, -3), Quaternion.identity));
        }        
    }

    void Update()
    {
        //para el fondo
        fondo.material.mainTextureOffset = fondo.material.mainTextureOffset + new Vector2(0.015f, 0) * Time.deltaTime;

        //moviendo el mapa
        for (int i = 0; i < suelos.Count; i++)
        {
            if (suelos[i].transform.position.x <= -10)
            {
                suelos[i].transform.position = new Vector3(10, -3, 0);
            }
            suelos[i].transform.position = suelos[i].transform.position + new Vector3(-1, 0, 0) * Time.deltaTime /* vel*/;
        }
    }
}
