using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FishingIconImage : MonoBehaviour
{
   public TextMeshProUGUI iconText;
   public Image iconImage;
   
   public void FillIcon(FishData fish)
   {
       if (iconImage != null)
           iconImage.sprite = fish.icon;

       if (iconText != null)
           iconText.text = fish.fishName;
   }
}
