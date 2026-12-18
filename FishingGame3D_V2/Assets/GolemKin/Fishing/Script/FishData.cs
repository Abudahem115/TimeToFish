using UnityEngine;

[CreateAssetMenu(fileName = "NewFish", menuName = "Fishing/Fish Data")]
public class FishData : ScriptableObject
{
    public string fishName;
    public float rarity;          // Higher values mean the fish is rarer
    public float stamina;         // 0 to 1, higher means harder to reel in
    public Sprite icon;           // Icon to display for the fish
    public GameObject prefab;     // Prefab to spawn for the fish
}