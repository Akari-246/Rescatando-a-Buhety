using UnityEngine;

public class vida : MonoBehaviour
{
    public int cantVida;

    public void daño(int daño)
    {
        cantVida -= daño;
        if (cantVida <= 0)
        {
            Destroy(gameObject);
        }
    }
}