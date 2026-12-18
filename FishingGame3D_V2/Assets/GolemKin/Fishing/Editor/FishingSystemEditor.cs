using UnityEditor;
using UnityEngine;

namespace GolemKin.Fishing.Editor
{
    [CustomEditor(typeof(FishingSystem))]
    public class FishingSystemEditor : UnityEditor.Editor
    {
        private FishingSystem fishingSystem;

        private void OnEnable()
        {
            fishingSystem = (FishingSystem)target;
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            EditorGUILayout.LabelField("Fishing System Settings", EditorStyles.boldLabel);

            // Fishing Settings
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Fishing Settings", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(serializedObject.FindProperty("minBiteTime"), new GUIContent("Min Bite Time", "Minimum time before a fish bites."));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("maxBiteTime"), new GUIContent("Max Bite Time", "Maximum time before a fish bites."));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("reelTime"), new GUIContent("Reel Time", "Time taken to reel in the fish."));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("maxReelSpeed"), new GUIContent("Max Reel Speed", "Maximum speed for reeling without breaking the line."));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("breakChance"), new GUIContent("Line Break Chance", "Chance of line breaking if reeling too fast."));

            // Stamina Decay Settings
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Stamina Decay Settings", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(serializedObject.FindProperty("initialStaminaDecay"), new GUIContent("Initial Stamina Decay", "Base stamina decay rate."));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("staminaDecayMultiplier"), new GUIContent("Stamina Decay Multiplier", "Multiplier for stamina drain over time."));

            // Fish and Bait Data
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Fish and Bait Data", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(serializedObject.FindProperty("fishTypes"), new GUIContent("Fish Types"), true);
            EditorGUILayout.PropertyField(serializedObject.FindProperty("baits"), new GUIContent("Baits"), true);

            // UI Elements
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("UI Elements", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(serializedObject.FindProperty("fishingStatusText"), new GUIContent("Fishing Status Text"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("selectedBaitText"), new GUIContent("Selected Bait Text"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("qteProgressImage"), new GUIContent("QTE Progress Image"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("baitIconImage"), new GUIContent("Bait Icon Image"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("fishIconImage"), new GUIContent("Fish Icon Image"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("inventoryDisplay"), new GUIContent("Inventory Display"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("fishingRodBob"), new GUIContent("Fishing Rod Bob"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("fishBobbing"), new GUIContent("Fish Bobbing"));

            // Popup Manager
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Popup Manager", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(serializedObject.FindProperty("popupManager"), new GUIContent("Popup Manager"));

            // Audio Clips
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Audio Clips", EditorStyles.boldLabel);
            SerializedProperty castSoundProp = serializedObject.FindProperty("castSound");
            EditorGUILayout.PropertyField(castSoundProp, new GUIContent("Cast Sound"));
        
            SerializedProperty reelSoundProp = serializedObject.FindProperty("reelSound");
            EditorGUILayout.PropertyField(reelSoundProp, new GUIContent("Reel Sound"));

            SerializedProperty fishBiteSoundProp = serializedObject.FindProperty("fishBiteSound");
            EditorGUILayout.PropertyField(fishBiteSoundProp, new GUIContent("Fish Bite Sound"));

            SerializedProperty lineBreakSoundProp = serializedObject.FindProperty("lineBreakSound");
            EditorGUILayout.PropertyField(lineBreakSoundProp, new GUIContent("Line Break Sound"));

            SerializedProperty fishCaughtSoundProp = serializedObject.FindProperty("fishCaughtSound");
            EditorGUILayout.PropertyField(fishCaughtSoundProp, new GUIContent("Fish Caught Sound"));

            SerializedProperty fishMissedSoundProp = serializedObject.FindProperty("fishMissedSound");
            EditorGUILayout.PropertyField(fishMissedSoundProp, new GUIContent("Fish Missed Sound"));

            serializedObject.ApplyModifiedProperties();
        }
        
    }
}
