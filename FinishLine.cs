using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishLine : MonoBehaviour
{
    public GameObject finishPanel; // panel UI untuk restart

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void QuitToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void NextLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Debug.Log("Player mencapai finish!");

            // pause movement player
            collision.GetComponent<Rigidbody2D>().velocity = Vector2.zero;

            if (collision.GetComponent<Player>() != null)
                collision.GetComponent<Player>().enabled = false;

            // tampilkan UI finish
            finishPanel.SetActive(true);
        }
    }
}
