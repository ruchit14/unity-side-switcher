using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSkin : MonoBehaviour
{
    public SkinsSO[] skins;
    public void ApplySkin()
    {
        GetComponent<SpriteRenderer>().color = skins[SaveAndLoadData.saveData.currentSkin].skincolor;
    }
}
