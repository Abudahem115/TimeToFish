using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace GolemKin.Fishing
{
    public class FishingSystem : MonoBehaviour
    {
        #region Fields

        [Header("Fishing Settings")]
        [SerializeField] private float minBiteTime = 2f;
        [SerializeField] private float maxBiteTime = 5f;
        [SerializeField] private float reelTime = 3f;
        [SerializeField] private float maxReelSpeed = 0.15f;
        [SerializeField] private float breakChance = 0.2f;

        [Header("Stamina Decay Settings")]
        [SerializeField] private float initialStaminaDecay = 0.02f;
        [SerializeField] private float staminaDecayMultiplier = 0.05f;

        [Header("Fish and Bait Data")]
        [SerializeField] private FishData[] fishTypes;
        [SerializeField] private BaitData[] baits;

        [Header("UI Elements")]
        [SerializeField] private TextMeshProUGUI fishingStatusText;
        [SerializeField] private TextMeshProUGUI selectedBaitText;
        [SerializeField] private Image qteProgressImage;
        [SerializeField] private Image baitIconImage;
        [SerializeField] private Image fishIconImage;
        [SerializeField] private InventoryDisplay inventoryDisplay;
        [SerializeField] private FishingRodBob fishingRodBob;
        [SerializeField] private FishBobbing fishBobbing;

        [Header("Popup Manager")]
        [SerializeField] private PopupManager popupManager;

        [Header("Audio Clips")]
        [SerializeField] private AudioClip castSound;
        [SerializeField] private AudioClip reelSound;
        [SerializeField] private AudioClip fishBiteSound;
        [SerializeField] private AudioClip lineBreakSound;
        [SerializeField] private AudioClip fishCaughtSound;
        [SerializeField] private AudioClip fishMissedSound;

        private AudioSource audioSource;

        private bool isFishing = false;
        private bool fishBiting = false;
        private bool reeling = false;
        private bool Caught = false;
        private FishData currentFish;
        private BaitData selectedBait;
        private float reelProgress = 0f;
        private float biteDelay;
        private float timeReeling = 0f;
        private List<FishData> catchInventory = new List<FishData>();
        private bool sessionStarted = false;

        #endregion

        #region Unity Methods

        private void Start()
        {
            Application.targetFrameRate = 60;
            audioSource = GetComponent<AudioSource>();
            ResetFishing();
            SelectBait(0);
        }

        private void Update()
        {
            HandleInput();
            if (reeling) HandleTapReeling();
        }

        #endregion

        #region Fishing Methods

        private void StartFishing()
        {
            sessionStarted = true;
            if (StatsManager.Instance != null) StatsManager.Instance.StartSession();
            if (GameUIManager.Instance != null) GameUIManager.Instance.StartSession();
            fishingStatusText.text = "Casting...";
            PlaySound(castSound);
            popupManager.ShowPopup(PopupManager.PopupType.FishBiting);
            isFishing = true;
            reeling = false;
            fishBiting = false;
            reelProgress = 0f;
            timeReeling = 0f;
            qteProgressImage.fillAmount = 0f;
            fishingRodBob.Cast();

            biteDelay = Random.Range(minBiteTime * selectedBait.biteModifier, maxBiteTime * selectedBait.biteModifier);
            fishBobbing.SetState(FishBobbing.FishState.Bobbing);
            StartCoroutine(BiteTimer());
        }

        private IEnumerator BiteTimer()
        {
            yield return new WaitForSeconds(biteDelay);
            if (isFishing) FishBites();
        }

        private void PlaySound(AudioClip clip)
        {
            if (clip != null) audioSource.PlayOneShot(clip);
        }

        private void FishBites()
        {
            fishingStatusText.text = "A fish is biting! Press your reel button to reel in!";
            PlaySound(fishBiteSound);
            popupManager.ShowPopup(PopupManager.PopupType.FishBiting);
            fishBiting = true;
            fishBobbing.SetState(FishBobbing.FishState.Biting);
            fishingRodBob.BigBob();
            fishingRodBob.StartShake();
            currentFish = GetRandomFishByBait(selectedBait);
            fishIconImage.enabled = false;
            StartCoroutine(ReelTimer());
        }

        private IEnumerator ReelTimer()
        {
            yield return new WaitForSeconds(reelTime);
            if (fishBiting && !reeling) MissedFish();
        }

        private void MissedFish()
        {
            reeling = false;
            if (StatsManager.Instance != null) StatsManager.Instance.RecordFishMissed();
            fishingStatusText.text = "The fish got away!";
            popupManager.ShowPopup(PopupManager.PopupType.MissedFish);
            fishingRodBob.StopShake();
            fishingRodBob.LineBreak();
            fishBobbing.ResetState();
            PlaySound(fishMissedSound);
            StartCoroutine(DelayedReset());
        }

        private bool LineBroke = false;
        private void HandleTapReeling()
        {
            if (Caught || LineBroke) return;

            // ใช้ GameInputManager แทน IsReelButtonPressed เดิม
            if (GameInputManager.Instance != null && GameInputManager.Instance.IsActionPressed(FishingAction.Reel))
            {
                if (StatsManager.Instance != null) StatsManager.Instance.RecordReelPress();
                timeReeling += 1f;
                float staminaDecayRate = initialStaminaDecay + (staminaDecayMultiplier * (timeReeling * 0.01f));
                float reelIncrement = 0.1f * (1f - Mathf.Max(0, currentFish.stamina - staminaDecayRate));

                Debug.Log($"Reel Increment: {reelIncrement}");
                PlaySound(reelSound);

                if (reelIncrement > maxReelSpeed && Random.value < breakChance)
                {
                    LineBreak();
                    return;
                }

                reelProgress += reelIncrement;
                qteProgressImage.fillAmount = reelProgress / reelTime;
                fishingRodBob.Bob();

                if (reelProgress >= reelTime) CatchFish();
            }
            else
            {
                reelProgress -= Time.deltaTime * currentFish.stamina;
                reelProgress = Mathf.Clamp(reelProgress, 0f, reelTime);
                qteProgressImage.fillAmount = reelProgress / reelTime;

                if (reelProgress <= 0 && reeling) MissedFish();
            }
        }

        private void LineBreak()
        {
            if (LineBroke) return;
            LineBroke = true;

            if (StatsManager.Instance != null) StatsManager.Instance.RecordLineBroken();
            fishingStatusText.text = "The line broke!";
            popupManager.ShowPopup(PopupManager.PopupType.LineBreak);
            fishingRodBob.StopShake();
            fishingRodBob.LineBreak();
            fishBobbing.ResetState();
            PlaySound(lineBreakSound);
            StartCoroutine(DelayedReset());
        }

        private void CatchFish()
        {
            if (Caught) return;
            Caught = true;

            if (StatsManager.Instance != null) StatsManager.Instance.RecordFishCaught();
            if (GoalManager.Instance != null) GoalManager.Instance.RecordFishCaught();
            fishingStatusText.text = $"You caught a {currentFish.fishName}!";
            popupManager.ShowPopup(PopupManager.PopupType.FishCaught);
            catchInventory.Add(currentFish);

            fishIconImage.sprite = currentFish.icon;
            fishIconImage.gameObject.SetActive(true);

            fishingRodBob.StopShake();
            fishBobbing.Jump(currentFish.prefab);
            StartCoroutine(ShowCatchIcon());
            inventoryDisplay.UpdateInventoryUI(catchInventory);
            StartCoroutine(DelayedReset());
            PlaySound(fishCaughtSound);
        }

        private IEnumerator ShowCatchIcon()
        {
            float duration = 0.3f;
            float time = 0f;
            fishIconImage.rectTransform.localScale = Vector3.zero;

            while (time < duration)
            {
                time += Time.deltaTime;
                float scale = Mathf.SmoothStep(0f, 1f, time / duration);
                fishIconImage.rectTransform.localScale = Vector3.one * scale;
                yield return null;
            }

            fishIconImage.rectTransform.localScale = Vector3.one;
            yield return new WaitForSeconds(1f);
            fishIconImage.gameObject.SetActive(false);
        }

        private IEnumerator DelayedReset()
        {
            yield return new WaitForSeconds(2f);
            ResetFishing();
        }

        private void ResetFishing()
        {
            if (sessionStarted && StatsManager.Instance != null) StatsManager.Instance.EndSession();
            if (GameUIManager.Instance != null) GameUIManager.Instance.isPlaying = false;
            sessionStarted = false;
            isFishing = false;
            Caught = false;
            fishBiting = false;
            reeling = false;
            reelProgress = 0f;
            qteProgressImage.fillAmount = 0f;
            fishingStatusText.text = "Press F to Start Fishing!";
            fishIconImage.enabled = false;
            fishBobbing.ResetState();
            fishBobbing.SetState(FishBobbing.FishState.Inactive);
            timeReeling = 0f;
            LineBroke = false;
        }

        #endregion

        #region Helper Methods

        private void HandleInput()
        {
            // ใช้ GameInputManager สำหรับ StartFishing และ Reel
            if (GameInputManager.Instance != null)
            {
                if (GameInputManager.Instance.IsActionDown(FishingAction.StartFishing) && !isFishing)
                    StartFishing();
                else if (fishBiting && GameInputManager.Instance.IsActionPressed(FishingAction.Reel))
                    StartReeling();
            }

            // SelectBait ยังใช้ Input เดิม
            if (Input.GetKeyDown(KeyCode.Alpha1)) SelectBait(0);
            if (Input.GetKeyDown(KeyCode.Alpha2)) SelectBait(1);
        }

        private void StartReeling()
        {
            fishingStatusText.text = $"Reeling in the {currentFish.fishName}!";
            fishBobbing.SetState(FishBobbing.FishState.Swimming);
            fishBiting = false;
            reeling = true;
            reelProgress = 0.4f;
        }

        private void SelectBait(int baitIndex)
        {
            selectedBait = baits[baitIndex];
            selectedBaitText.text = $"Bait: {selectedBait.baitName}";
            baitIconImage.sprite = selectedBait.icon;
            baitIconImage.enabled = true;
        }

        private FishData GetRandomFishByBait(BaitData bait)
        {
            float totalWeight = 0;
            foreach (var fish in fishTypes)
                totalWeight += fish.rarity * bait.rarityModifier;

            float randomValue = Random.Range(0, totalWeight);
            foreach (var fish in fishTypes)
            {
                randomValue -= fish.rarity * bait.rarityModifier;
                if (randomValue <= 0) return fish;
            }
            return fishTypes[0];
        }

        public void NextBait()
        {
            int index = System.Array.IndexOf(baits, selectedBait);
            index = (index + 1) % baits.Length;
            SelectBait(index);
        }

        public void PreviousBait()
        {
            int index = System.Array.IndexOf(baits, selectedBait);
            index = (index - 1 + baits.Length) % baits.Length;
            SelectBait(index);
        }

        #endregion
    }
}
