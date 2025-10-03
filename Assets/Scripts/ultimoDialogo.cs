using System.Collections;
using TMPro;
using UnityEngine;

public class ultimoDialogo : MonoBehaviour
{
    [SerializeField] private GameObject Panel;
    [SerializeField] private TMP_Text Text;

    public bool dialogoStart;
    private int lIndex;
    private string[] dialogoActual;

    private void StartDialogo()
    {
        if (dialogoActual == null || dialogoActual.Length == 0) // Validación
        {
            Debug.LogError("No hay líneas de diálogo.");
            return;
        }

        dialogoStart = true;
        Panel.SetActive(true);
        Text.gameObject.SetActive(true);
        lIndex = 0;
        Time.timeScale = 0f; // Pausar el tiempo
        StartCoroutine(mostrarL());
    }

    private void NextDialogo()
    {
        lIndex++;
        if (lIndex < dialogoActual.Length)
        {
            StartCoroutine(mostrarL());
        }
        else
        {
            StartCoroutine(cerrarDialogo());
        }
    }

    private IEnumerator cerrarDialogo()
    {
        yield return new WaitForSecondsRealtime(1f); // Espera un momento antes de cerrar
        dialogoStart = false;
        Panel.SetActive(false);
        Text.gameObject.SetActive(false);
        Time.timeScale = 1f; // Reanudar el tiempo
    }

    public void iniciaDialogoNia(string[] nuevoDialogo)
    {
        if (!dialogoStart) // Solo inicia si no hay otro diálogo activo
        {
            dialogoActual = nuevoDialogo;
            StartDialogo();
        }
    }

    private IEnumerator mostrarL()
    {
        Text.text = string.Empty;
        foreach (char ch in dialogoActual[lIndex])
        {
            Text.text += ch;
            yield return new WaitForSecondsRealtime(0.05f);
        }
        yield return new WaitForSecondsRealtime(2f);
        NextDialogo();
    }

    /*private void OnBecameInvisible()
    {
        if (!dialogoStart) // Solo activar si no hay otro diálogo
        {
            string[] dialogoNia = {
                "Nia: ¡Oh no! Esto no lo tenía pensado"
            };
            iniciaDialogoNia(dialogoNia);
        }
    }*/
}
