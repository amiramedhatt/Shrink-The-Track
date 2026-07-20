using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;
public class GameManager2 : MonoBehaviour
{
    public TextMeshProUGUI gameOverText;
    public Button RestartButton;
    public AudioSource gameover;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameOverText.gameObject.SetActive(false);
        RestartButton.gameObject.SetActive(false);
    }
   
    // Update is called once per frame
    void Update()
    {
        
    }
    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void GameOver()
    {
        gameOverText.gameObject.SetActive(true);
        RestartButton.gameObject.SetActive(true);
        gameover.Play();
        Time.timeScale=0;
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("lose"))
        {
            GameOver();
        }
    }
}
