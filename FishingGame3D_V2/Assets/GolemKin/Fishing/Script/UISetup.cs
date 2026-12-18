#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public static class UISetup
{
    [MenuItem("Fishing/Setup Game UI")]
    static void SetupGameUI()
    {
        GameObject canvasObj = GameObject.Find("FishingSystem/Fishing/Canvas");
        if (canvasObj == null)
        {
            Debug.LogError("[UISetup] Canvas not found at path: FishingSystem/Fishing/Canvas");
            return;
        }

        GameUIManager uiManager = Object.FindFirstObjectByType<GameUIManager>();
        if (uiManager == null)
        {
            Debug.LogError("[UISetup] GameUIManager component not found in scene.");
            return;
        }

        Transform canvasT = canvasObj.transform;

        // --- Cleanup existing elements before recreating ---
        string[] elementsToClean = { "ProgressText", "TimerText", "QuitButton", "GoalCompletePanel" };
        foreach (string elementName in elementsToClean)
        {
            Transform existing = canvasT.Find(elementName);
            if (existing != null)
                Undo.DestroyObjectImmediate(existing.gameObject);
        }

        // --- ProgressText ---
        TextMeshProUGUI progressText = CreateTMPText(canvasT, "ProgressText", 36);
        RectTransform progressRect = progressText.rectTransform;
        progressRect.anchorMin = new Vector2(0f, 1f);
        progressRect.anchorMax = new Vector2(0f, 1f);
        progressRect.pivot    = new Vector2(0f, 1f);
        progressRect.anchoredPosition = new Vector2(20f, -160f);
        progressRect.sizeDelta = new Vector2(400f, 50f);
        progressText.text = "🐟 จับได้: 0/5 ตัว";

        // --- TimerText (below ProgressText) ---
        TextMeshProUGUI timerText = CreateTMPText(canvasT, "TimerText", 36);
        RectTransform timerRect = timerText.rectTransform;
        timerRect.anchorMin = new Vector2(0f, 1f);
        timerRect.anchorMax = new Vector2(0f, 1f);
        timerRect.pivot    = new Vector2(0f, 1f);
        timerRect.anchoredPosition = new Vector2(20f, -210f);
        timerRect.sizeDelta = new Vector2(400f, 50f);
        timerText.text = "⏱️ 00:00";

        // --- QuitButton (Canvas level, top-right) ---
        Button quitButton = CreateButton(canvasT, "QuitButton", "Quit");
        RectTransform quitCanvasRect = quitButton.GetComponent<RectTransform>();
        quitCanvasRect.anchorMin = new Vector2(1f, 1f);
        quitCanvasRect.anchorMax = new Vector2(1f, 1f);
        quitCanvasRect.pivot     = new Vector2(1f, 1f);
        quitCanvasRect.anchoredPosition = new Vector2(-20f, -20f);
        quitCanvasRect.sizeDelta = new Vector2(120f, 50f);
        QuitGame quitGame = Object.FindFirstObjectByType<QuitGame>();
        if (quitGame != null)
            quitButton.onClick.AddListener(quitGame.ExitGame);

        // --- GoalCompletePanel ---
        GameObject panel = new GameObject("GoalCompletePanel", typeof(RectTransform), typeof(Image));
        Undo.RegisterCreatedObjectUndo(panel, "Create GoalCompletePanel");
        panel.transform.SetParent(canvasT, false);
        Image panelImage = panel.GetComponent<Image>();
        panelImage.color = new Color(0f, 0f, 0f, 0.75f);
        RectTransform panelRect = panel.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.5f, 0.5f);
        panelRect.anchorMax = new Vector2(0.5f, 0.5f);
        panelRect.pivot     = new Vector2(0.5f, 0.5f);
        panelRect.anchoredPosition = Vector2.zero;
        panelRect.sizeDelta = new Vector2(620f, 420f);

        // --- GoalCompleteText (inside panel) ---
        TextMeshProUGUI goalCompleteText = CreateTMPText(panel.transform, "GoalCompleteText", 48);
        RectTransform goalTextRect = goalCompleteText.rectTransform;
        goalTextRect.anchorMin = new Vector2(0f, 0.5f);
        goalTextRect.anchorMax = new Vector2(1f, 1f);
        goalTextRect.offsetMin = new Vector2(20f, 10f);
        goalTextRect.offsetMax = new Vector2(-20f, -20f);
        goalCompleteText.alignment = TextAlignmentOptions.Center;
        goalCompleteText.text = "🎉 ยอดเยี่ยม!\nจับปลาได้ 5 ตัว\nเวลาที่ใช้ 00:00 นาที";

        // --- PlayAgainButton (inside panel) ---
        Button playAgainButton = CreateButton(panel.transform, "PlayAgainButton", "เล่นอีกครั้ง");
        RectTransform playAgainRect = playAgainButton.GetComponent<RectTransform>();
        playAgainRect.anchorMin = new Vector2(0.05f, 0.08f);
        playAgainRect.anchorMax = new Vector2(0.47f, 0.35f);
        playAgainRect.offsetMin = Vector2.zero;
        playAgainRect.offsetMax = Vector2.zero;

        // --- QuitButton (inside panel) ---
        Button panelQuitButton = CreateButton(panel.transform, "QuitButton", "Quit");
        RectTransform panelQuitRect = panelQuitButton.GetComponent<RectTransform>();
        panelQuitRect.anchorMin = new Vector2(0.53f, 0.08f);
        panelQuitRect.anchorMax = new Vector2(0.95f, 0.35f);
        panelQuitRect.offsetMin = Vector2.zero;
        panelQuitRect.offsetMax = Vector2.zero;
        panelQuitButton.onClick.AddListener(uiManager.OnQuitClicked);

        // GoalCompletePanel starts inactive
        panel.SetActive(false);

        // --- Assign all references to GameUIManager ---
        SerializedObject so = new SerializedObject(uiManager);
        so.FindProperty("progressText").objectReferenceValue    = progressText;
        so.FindProperty("timerText").objectReferenceValue       = timerText;
        so.FindProperty("goalCompletePanel").objectReferenceValue = panel;
        so.FindProperty("goalCompleteText").objectReferenceValue = goalCompleteText;
        so.FindProperty("playAgainButton").objectReferenceValue  = playAgainButton;
        so.FindProperty("quitButton").objectReferenceValue       = panelQuitButton;
        so.ApplyModifiedProperties();

        EditorUtility.SetDirty(uiManager);
        EditorSceneManager.MarkSceneDirty(uiManager.gameObject.scene);

        Debug.Log("[UISetup] UI created and assigned to GameUIManager successfully.");
    }

    static TextMeshProUGUI CreateTMPText(Transform parent, string name, int fontSize)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        Undo.RegisterCreatedObjectUndo(go, $"Create {name}");
        go.transform.SetParent(parent, false);
        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.fontSize = fontSize;
        tmp.color = Color.white;
        return tmp;
    }

    static Button CreateButton(Transform parent, string name, string label)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        Undo.RegisterCreatedObjectUndo(go, $"Create {name}");
        go.transform.SetParent(parent, false);
        go.GetComponent<Image>().color = new Color(0.15f, 0.15f, 0.15f, 1f);

        GameObject textGo = new GameObject("Text", typeof(RectTransform));
        textGo.transform.SetParent(go.transform, false);
        TextMeshProUGUI tmp = textGo.AddComponent<TextMeshProUGUI>();
        tmp.text = label;
        tmp.fontSize = 28;
        tmp.color = Color.white;
        tmp.alignment = TextAlignmentOptions.Center;
        RectTransform textRect = textGo.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        return go.GetComponent<Button>();
    }
}
#endif
