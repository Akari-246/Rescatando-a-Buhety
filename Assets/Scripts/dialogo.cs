using System.Collections;
using TMPro;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using static UnityEngine.Rendering.DebugUI;

public class dialogo : MonoBehaviour
{
    [SerializeField, TextArea(3, 10)] private string[] dialogueLines;
    [SerializeField] private GameObject Panel;
    [SerializeField] private TMP_Text Text;

    private bool dialogoStart;
    private bool dialogoFin;
    private int lIndex;
    private bool typing;

    void Update()
    {
        if (!dialogoStart && !dialogoFin)
        {
            StartDialogo();
        }
        else if(Input.GetKeyDown(KeyCode.Return) /*|| Input.GetKeyDown(KeyCode.Space)*/)
        {
            if (typing)
            {
                StopAllCoroutines();
                Text.text = dialogueLines[lIndex];
                typing = false;
            }
            else
            {
                NextDialogo();
            }
        }
    }

    private void StartDialogo()
    {
        dialogoStart = true;
        Panel.SetActive(true);
        lIndex = 0;
        StartCoroutine(mostrarL());
    }
    private void NextDialogo()
    {
        lIndex++;
        if (lIndex < dialogueLines.Length)
        {
            StartCoroutine(mostrarL());
        }
        else
        {
            dialogoStart = false;
            dialogoFin = true;
            //Panel.SetActive(false);
            Text.gameObject.SetActive(false);
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
            //yield return new WaitForSeconds(1f);
        }
    }
    private IEnumerator mostrarL()
    {
        typing = true;
        Text.text = string.Empty;
        foreach(char ch in dialogueLines[lIndex])
        {
            Text.text += ch;
            yield return new WaitForSeconds(0.10f);
        }
        typing = false;
    }
}