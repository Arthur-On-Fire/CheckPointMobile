using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{

        public static GameManager instance;

        public int score = 0;
        public TextMeshProUGUI scoreText;

        public bool hasKey = false;

        public GameObject keyUI;

        public GameObject endPanel; // NOVO
        public TextMeshProUGUI finalScoreText; // NOVO

        void Awake()
        {
            instance = this;
        }

        public void AddScore(int amount)
        {
            score += amount;
            scoreText.text = "Moedas: " + score;
        }

        public void CollectKey()
        {
            hasKey = true;
            keyUI.SetActive(true);
        }

        public void EndGame()
        {
            endPanel.SetActive(true);
            finalScoreText.text = "Moedas coletadas: " + score;

            Time.timeScale = 0f;
        }

    void Start()
    {
        Time.timeScale = 1f;
    }

}


    
