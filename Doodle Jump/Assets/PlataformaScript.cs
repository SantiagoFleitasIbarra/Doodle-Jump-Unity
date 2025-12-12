using UnityEngine;

public class PlataformaScript : MonoBehaviour
{
    public GameObject PlataformaPrefab;
    public Transform PosicionCamara;
    private float randomX;
    public Rigidbody2D Doodler;
    private bool yaSaltado = false;

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Player" && yaSaltado == false && collision.relativeVelocity.y <= 0f)
        {
            SpawnPlataforma();
            ExtraBounce();
        }
    }

    public void SpawnPlataforma()
    {
        yaSaltado = true;
        Vector3 currentPosition = PosicionCamara.position;
        randomX = Random.Range(-4f, 4f);
        Vector3 posicionNuevaPlataforma = new Vector3(randomX, currentPosition.y, 0);
        Instantiate(PlataformaPrefab, posicionNuevaPlataforma, Quaternion.identity);
    }

    public void ExtraBounce()
    {
        Doodler.linearVelocity = new Vector2(Doodler.linearVelocity.x, 0);
        Doodler.AddForce(new Vector2(0, 10f), ForceMode2D.Impulse);
    }
}
