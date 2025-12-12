using UnityEngine;

public class DoodlerScript : MonoBehaviour
{
    public Rigidbody2D Doodler;
    public Collider2D DoodlerCollider;
    public GameManagerScript GameManager;
    
    void OnTriggerEnter2D(Collider2D other)
    {
        Doodler.gravityScale = 5f;
        DoodlerCollider.enabled = false;
    }

    void Update()
    {
        float MovimientoDoodler = Input.GetAxis("Horizontal");
        Doodler.linearVelocity = new Vector2(MovimientoDoodler * 5f, Doodler.linearVelocity.y);
        ChequeoFueraPantalla();
    }

    void ChequeoFueraPantalla()
    {
        Vector3 posicionPantalla = Camera.main.WorldToViewportPoint(Doodler.position);
        if (posicionPantalla.y < 0)
        {
            Destroy(gameObject);
            GameManager.GameOver();
        }
    }
}
