using UnityEngine;

public class Coin : MonoBehaviour
{
    
    public static int coins = 0;
    void OnTriggerEnter2D(Collider2D other)
   
{
    
    if (other.CompareTag("Player"))
{
    coins++;
    Debug.Log("Монет собрано: " + coins);
    Destroy(gameObject);
}
}

    // Update is called once per frame
    void Update()
    {
        
    }
}
