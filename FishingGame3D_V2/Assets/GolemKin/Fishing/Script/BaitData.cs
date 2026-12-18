using UnityEngine;

[CreateAssetMenu(fileName = "NewBait", menuName = "Fishing/Bait Data")]
public class BaitData : ScriptableObject
{
    public string baitName;
    public float rarityModifier;  // Adjusts likelihood of rare fish
    public float biteModifier;    // Modifies bite speed (lower = faster)
    public Sprite icon;           // Icon to display for the bait
}