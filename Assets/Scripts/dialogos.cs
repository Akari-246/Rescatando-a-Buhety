using System.Collections;
using TMPro;
using UnityEngine;

public class dialogos : MonoBehaviour
{
    //[SerializeField] private AudioClip npc;
    //[SerializeField] private AudioClip roxy;

    [SerializeField] private GameObject aviso; 
    [SerializeField, TextArea(3, 6)] private string[] dialogueLines;
    [SerializeField] private GameObject Panel;
    [SerializeField] private TMP_Text Text;
    [SerializeField] private AudioClip[] dialogAudio;
    //[SerializeField] private float typingTime;

    private AudioSource audioSource;
    private bool rango;
    public bool dialogoStart;
    //private bool dialogoFin;
    private int lIndex;

    /*void Start()
    {
        audios = GetComponent<AudioSource>();
        audios.clip = npc;
    }*/

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if(audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    void Update()
    {
        if (rango && Input.GetKeyDown(KeyCode.Return) /*|| Input.GetKeyDown(KeyCode.Space)*/)
        {
            if (!dialogoStart)
            {
                StartDialogo();
            }
            else if(Text.text == dialogueLines[lIndex])
            {
                NextDialogo();
            }
            else
            {
                StopAllCoroutines();
                Text.text = dialogueLines[lIndex];
                if(lIndex < dialogAudio.Length && dialogAudio[lIndex] != null)
                {
                    audioSource.Stop(); //si se salta el dialogo parar audio
                }
            }
        }/*
        else if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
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
        }*/
    }
    
    private void StartDialogo()
    {
        if (dialogueLines.Length == 0) //si no hay diálogos
        {
            Debug.LogError("No hay líneas de diálogo.", this);
            return;
        }
        dialogoStart = true;
        Panel.SetActive(true);
        aviso.SetActive(false);
        Text.gameObject.SetActive(true);
        lIndex = 0;
        Time.timeScale = 0f;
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
            Panel.SetActive(false);
            Text.gameObject.SetActive(false);
            aviso.SetActive(true);
            Time.timeScale = 1f;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision) //para mostrar y desactivar la marquita
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            rango = true;
            aviso.SetActive(true);
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            rango = false;
            aviso.SetActive(false);
        }
    }

    public void iniciaDialogoNia(string[] nuevoDialogo)
    {
        dialogueLines = nuevoDialogo;
        StartDialogo();
    }

    private IEnumerator mostrarL()
    {
        //typing = true;
        Text.text = string.Empty;
        if (lIndex < dialogAudio.Length && dialogAudio[lIndex] != null)
        {
            audioSource.clip = dialogAudio[lIndex];
            audioSource.Play();
        }
        foreach (char ch in dialogueLines[lIndex])
        {
            Text.text += ch;
            //audios.Play();
            yield return new WaitForSecondsRealtime(0.05f);
        }
    }
}