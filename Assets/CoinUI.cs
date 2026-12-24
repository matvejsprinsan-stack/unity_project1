using UnityEngine;
using TMPro;

public class CoinUI : MonoBehaviour
{
    public TMP_Text coinsText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
     Coin.coins = 0;
     coinsText.text = "Coins: " + Coin.coins;   
    }

    // Update is called once per frame
    void Update()
    {

        coinsText.text = "Coins: " + Coin.coins;
      
    }
}
