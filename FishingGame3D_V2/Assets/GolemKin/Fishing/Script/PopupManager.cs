using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace GolemKin.Fishing
{
    public class PopupManager : MonoBehaviour
    {
        [Header("Popup Settings")]
        [SerializeField] private GameObject popupPrefab;      // Prefab for the popup
        [SerializeField] private Transform popupContainer;    // Parent container for popups
        [SerializeField] private Vector3 popupOffset = new Vector3(0, 50, 0); // Offset for popup position
        [SerializeField] private float popupDuration = 2f;    // Total duration of popup display
        [SerializeField] private float fadeDuration = 0.3f;   // Duration for fade in/out

        [Header("Popup Sprites")]
        [SerializeField] private Sprite fishBitingSprite;
        [SerializeField] private Sprite fishCaughtSprite;
        [SerializeField] private Sprite lineBreakSprite;
        [SerializeField] private Sprite missedFishSprite;

        public enum PopupType
        {
            FishBiting,
            FishCaught,
            LineBreak,
            MissedFish
        }

        public void ShowPopup(PopupType popupType)
        {
            // Instantiate popup from prefab
            GameObject popup = Instantiate(popupPrefab, popupContainer);
            Image popupImage = popup.GetComponentInChildren<Image>();
            CanvasGroup canvasGroup = popup.GetComponent<CanvasGroup>();

            // Set the appropriate sprite based on the popup type and native size
            switch (popupType)
            {
                case PopupType.FishBiting:
                    popupImage.sprite = fishBitingSprite;
                    break;
                case PopupType.FishCaught:
                    popupImage.sprite = fishCaughtSprite;
                    break;
                case PopupType.LineBreak:
                    popupImage.sprite = lineBreakSprite;
                    break;
                case PopupType.MissedFish:
                    popupImage.sprite = missedFishSprite;
                    break;
            }

            popupImage.SetNativeSize(); // Set image to its native size

            // Start popup lifecycle with tweening
            StartCoroutine(PopupLifecycle(popup, canvasGroup, popupImage.rectTransform));
        }

        private IEnumerator PopupLifecycle(GameObject popup, CanvasGroup canvasGroup, RectTransform popupRect)
        {
            // Position and scale popup
            popupRect.localPosition = Vector3.zero + popupOffset;
            popupRect.localScale = Vector3.zero; // Start scale at 0 for scaling animation
            canvasGroup.alpha = 0f; // Start alpha at 0 for fading in

            // Scale and fade in
            yield return StartCoroutine(ScaleAndFade(popupRect, canvasGroup, Vector3.one, 1f));

            // Wait for display duration minus fade time at the end
            yield return new WaitForSeconds(popupDuration - (fadeDuration * 2));

            // Scale and fade out
            yield return StartCoroutine(ScaleAndFade(popupRect, canvasGroup, Vector3.zero, 0f));

            // Destroy the popup after fading out
            Destroy(popup);
        }

        private IEnumerator ScaleAndFade(RectTransform rectTransform, CanvasGroup canvasGroup, Vector3 targetScale, float targetAlpha)
        {
            float elapsedTime = 0f;
            Vector3 initialScale = rectTransform.localScale;
            float initialAlpha = canvasGroup.alpha;

            while (elapsedTime < fadeDuration)
            {
                elapsedTime += Time.deltaTime;
                float progress = elapsedTime / fadeDuration;

                // Interpolate scale and alpha
                rectTransform.localScale = Vector3.Lerp(initialScale, targetScale, progress);
                canvasGroup.alpha = Mathf.Lerp(initialAlpha, targetAlpha, progress);

                yield return null;
            }

            // Ensure final values are set
            rectTransform.localScale = targetScale;
            canvasGroup.alpha = targetAlpha;
        }
    }
}
