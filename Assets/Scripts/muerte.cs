using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class muerte : MonoBehaviour
{
    public int vidaMaxima = 2;
    private int vidaActual;
    //public Image barraDeVida; // Referencia a la barra de vida en la UI

    public void RecibirDaño(int daño)
    {
        //vidaActual -= daño;
        //vidaActual = Mathf.Clamp(vidaActual, 0, vidaMaxima); // Asegurar que la vida no sea menor a 0
        //ActualizarBarraDeVida();

        if (vidaActual <= 0)
        {
            Morir();
            //RestartScene();
        }
    }

    /*void RestartScene()
    {
        string currentSceneName = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(currentSceneName);
    }*/
    public void Morir()
    {
        Debug.Log("El jugador ha muerto");
        gameObject.SetActive(false);
        string escena = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(escena);
    }

    internal void RecibirDaño(float daño)
    {
        throw new NotImplementedException();
    }
}