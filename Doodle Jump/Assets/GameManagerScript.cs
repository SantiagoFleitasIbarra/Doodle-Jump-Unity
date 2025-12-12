using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManagerScript : MonoBehaviour
{
    public Canvas PerdisteCanvas;
    public void GameOver()
    {
        Debug.Log("Game Over");
        PerdisteCanvas.gameObject.SetActive(true);
    }

    public void RecargarJuego()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
