using UnityEngine;

[CreateAssetMenu(fileName ="Skin", menuName ="Skin Scriptable Object")]
public class SkinsSO : ScriptableObject
{
    public int index;
    public int cost;
    public Color skincolor = Color.white;
}
