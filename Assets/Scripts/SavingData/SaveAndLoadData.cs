using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SaveAndLoadData : MonoBehaviour
{
    public static SaveData saveData;
    // Start is called before the first frame update
    private void Awake()
    {
        saveData = SaveManager.Load();
        DontDestroyOnLoad(gameObject);
    }

    private void OnApplicationQuit()
    {
        SaveManager.Save(saveData);
    }
}
