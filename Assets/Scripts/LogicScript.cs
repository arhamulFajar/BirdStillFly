using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LogicScript : MonoBehaviour
{
   public int playerScore; // Score pemain
   public TextMeshProUGUI scoreText; // Text score
   public GameObject gameOverScreen;

   [ContextMenu("Add Score")] // Tambah score di inspektor
   public void addScore(int scoreToAdd) // Fungis tambah score dengan input interger scoreToAdd supaya bisa diubah nilainya secara fersetile
    {
        playerScore += scoreToAdd; // player score ditambah sesuai input scoreToAdd
        scoreText.text = playerScore.ToString(); // tampilkan score menjadi string di text score
    }
    public void restartGame() // Lakukan restart dengan menekan tombol restart
    { 
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); // Load scene yang sedang aktif saat ini (sekarang.name)
    }

    public void gameOver() // Fungsi game over
    {
        gameOverScreen.SetActive(true); // Tampilkan UI game over setelah kalah
    }
    
}
