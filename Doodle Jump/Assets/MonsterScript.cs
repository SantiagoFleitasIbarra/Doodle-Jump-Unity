using Unity.VisualScripting;
using UnityEngine;

public class MonsterScript : MonoBehaviour
{
    public PlataformaScript ReferenciaScript;
    public GameManagerScript gameManagerScript;
    public Rigidbody2D Doodler;
    private bool yaSaltado = false;
    private bool seMueveDerecha = true;
    private float rangoMovimiento = 0.5f;

    void Start()
    {
        Doodler = GameObject.FindWithTag("Player").GetComponent<Rigidbody2D>();
        ReferenciaScript = FindAnyObjectByType<PlataformaScript>();
        gameManagerScript = FindAnyObjectByType<GameManagerScript>();
    }

    void Update()
    {
        if (seMueveDerecha)
        {
            transform.Translate(Vector2.right * Time.deltaTime);
            if (transform.position.x >= rangoMovimiento)
            {
                seMueveDerecha = false;
            }
        }
        else
        {
            transform.Translate(Vector2.left * Time.deltaTime);
            if (transform.position.x <= -rangoMovimiento)
            {
                seMueveDerecha = true;
            }
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Player" && yaSaltado == false && collision.relativeVelocity.y <= 0f)
        {
            ReferenciaScript.SpawnPlataforma();
            ExtraBounce();
        }
    }

    void ExtraBounce()
    {
        Doodler.linearVelocity = new Vector2(Doodler.linearVelocity.x, 0);
        Doodler.AddForce(new Vector2(0, 10f), ForceMode2D.Impulse);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "Player")
        {
            this.enabled = false;
            gameManagerScript.GameOver();
            Destroy(gameObject);
        }
    }
}
