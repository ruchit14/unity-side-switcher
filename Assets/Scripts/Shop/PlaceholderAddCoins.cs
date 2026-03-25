using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlaceholderAddCoins : MonoBehaviour
{

    private void Update()
    {
        UpdateCoins();
    }

    void UpdateCoins()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            CoinsManager.AddCoins(100);
        }
    }
}
