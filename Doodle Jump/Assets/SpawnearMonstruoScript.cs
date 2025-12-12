using UnityEngine;

public class SpawnearMonstruoScript : MonoBehaviour
{
    public GameObject MonstruoPrefab;
    private float frecuenciaAparicion = 6;
    private float temporizador = 0;
    private float variacionAltura = 10;
    public Transform posicionCamara;

    void Update()
    {
        if (temporizador < frecuenciaAparicion)
        {
            temporizador += Time.deltaTime;
        }
        else
        {
            SpawnMonstruo();
            temporizador = 0;
        }    
    }

    void SpawnMonstruo()
    {
        Vector3 posicionRandom = new Vector3(Random.Range(-6f, 6f), posicionCamara.position.y + variacionAltura, transform.position.z);
        Instantiate(MonstruoPrefab, posicionRandom, Quaternion.identity);
    }
}
