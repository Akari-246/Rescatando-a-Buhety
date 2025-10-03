using UnityEngine;

public class camControl : MonoBehaviour
{
    public Transform objetivo;
    public float velCam = 0.025f;
    public Vector3 desplazamiento;

    // Update is called once per frame
    private void LateUpdate()
    {
        Vector3 posDeseada = objetivo.position + desplazamiento;
        Vector3 posSuave = Vector3.Lerp(transform.position, posDeseada, velCam); //lerp = interpolacion entre 2 posiciones

        transform.position = posSuave;
    }
}
