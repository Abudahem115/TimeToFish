using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace GolemKin.Fishing
{
    public class InventoryDisplay : MonoBehaviour
    {
        [Header("Inventory Settings")]
        [SerializeField] private GameObject fishIconPrefab; // Prefab for each fish icon
        [SerializeField] private Transform inventoryGrid;   // Grid container for displaying inventory

        // Method to update the inventory UI with fish icons
        public void UpdateInventoryUI(List<FishData> catchInventory)
        {
            // Clear existing icons
            foreach (Transform child in inventoryGrid)
            {
                Destroy(child.gameObject);
            }

            // Populate grid with new fish icons
            foreach (var fish in catchInventory)
            {
                GameObject icon = Instantiate(fishIconPrefab, inventoryGrid);
                FishingIconImage iconScript = icon.GetComponent<FishingIconImage>();
                iconScript.FillIcon(fish);
            }
        }
    }
}