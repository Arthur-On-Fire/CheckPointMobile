using UnityEngine;
using UnityEngine.SceneManagement;

public class Door : MonoBehaviour
{

    private SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        sr.color = Color.red;
    }

    void Update()
    {
        if (GameManager.instance.hasKey)
        {
            sr.color = Color.green;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (GameManager.instance.hasKey)
            {
                GameManager.instance.EndGame();
            }
            else
            {
                Debug.Log("Precisa da chave!");
            }
        }
  }
}


