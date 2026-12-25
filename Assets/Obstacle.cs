using UnityEngine;

public class Obstacle : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
   private void OnCollisionEnter2D(Collision2D collision)
{
   if (collision.gameObject.CompareTag("Player"))
{
 Time.timeScale = 0f;
 gameOverText.SetActive(true);
 
}
}
  public GameObject gameOverText;
}
