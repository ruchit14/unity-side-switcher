using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ApplyItemElements : MonoBehaviour
{
    public SkinsSO SO;
    public Image img;
    public Button equipButton;
    public TMP_Text equipButtonText;

    public SpriteRenderer PlayerSR;

    private void Awake()
    {
        img.color = SO.skincolor;
    }

    public void Equip()
    {
        SaveAndLoadData.saveData.currentSkin = SO.index;
        SkinManager.Instance.ButtonStates();
        PlayerSR.color = SO.skincolor;
    }
}
