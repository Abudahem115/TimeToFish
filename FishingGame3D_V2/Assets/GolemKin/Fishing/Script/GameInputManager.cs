using UnityEngine;
using System.Collections.Generic;

public enum FishingAction
{
    StartFishing,
    Reel
}

[System.Serializable]
public class InputBinding
{
    public FishingAction action;
    public List<KeyCode> keys = new List<KeyCode>();
    public bool allowMouse = false;
    public int mouseButton = 0; // 0=ซ้าย, 1=ขวา, 2=กลาง
}

public class GameInputManager : MonoBehaviour
{
    public static GameInputManager Instance { get; private set; }
    
    public List<InputBinding> bindings = new List<InputBinding>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public bool IsActionDown(FishingAction action)
    {
        foreach (var b in bindings)
        {
            if (b.action != action) continue;
            foreach (var key in b.keys)
                if (Input.GetKeyDown(key)) return true;
            if (b.allowMouse && Input.GetMouseButtonDown(b.mouseButton)) return true;
        }
        return false;
    }

    public bool IsActionPressed(FishingAction action)
    {
        foreach (var b in bindings)
        {
            if (b.action != action) continue;
            foreach (var key in b.keys)
                if (Input.GetKey(key)) return true;
            if (b.allowMouse && Input.GetMouseButton(b.mouseButton)) return true;
        }
        return false;
    }
}