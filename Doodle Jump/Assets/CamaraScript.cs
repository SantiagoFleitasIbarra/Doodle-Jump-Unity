using UnityEngine;

public class CamaraScript : MonoBehaviour
{
    public Transform PosicionDoodler;
    void Update()
    {
        if (PosicionDoodler != null)
        {
            if (PosicionDoodler.position.y > transform.position.y)
            {
                Vector3 newPosition = new Vector3(transform.position.x, PosicionDoodler.position.y, transform.position.z);
                transform.position = newPosition;
            }
        }
    }
}
