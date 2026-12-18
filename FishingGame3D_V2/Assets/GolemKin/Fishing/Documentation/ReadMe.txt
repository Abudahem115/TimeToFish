
Simple Fishing - Asset Store Documentation

---

### Introduction
The **Simple Fishing** system is a lightweight, flexible fishing plugin for Unity, designed to bring engaging and realistic fishing mechanics to any game project. This system includes a variety of features, such as customizable bait and fish types, dynamic animations for fishing rod and bobber, stamina-based catching mechanics, and integrated audio feedback.

---

### Table of Contents
1. **Setup Instructions**
2. **Script Details and Key Components**
3. **Fish and Bait Customization**
4. **Fishing System States and Interactions**
5. **Audio Integration**
6. **Popup and UI Customization**
7. **Troubleshooting and FAQ**

---

### 1. Setup Instructions

1. **Importing the Asset**: 
   - Download and import the **Simple Fishing** package into your Unity project. 

2. **Scene Setup**:
   - Drag the `FishingSystem` prefab into your scene.
   - Set up necessary UI elements, such as fishing status text, progress images, and icon placeholders, by attaching the corresponding prefabs.

3. **Assign Data**:
   - Populate `FishData` and `BaitData` arrays in the inspector with your desired fish and bait types. The fish and bait types are defined as `ScriptableObjects`, which allows you to customize each entity’s properties.

---

### 2. Script Details and Key Components

- **FishingSystem**: The core script that manages fishing states and gameplay interactions. Key methods include:
  - `StartFishing()`: Initiates casting and sets bobber movement.
  - `FishBites()`: Activates when a fish bites; enables reeling actions.
  - `HandleTapReeling()`: Manages reeling actions, including line breaking conditions.
  - `CatchFish()`: Completes a successful catch and updates inventory.
  
- **FishBobbing**: Controls bobbing behavior of the fishing line on water, including circular movement when a fish is hooked.

- **FishingRodBob**: Manages rod movements during each state, including bending when a fish bites and shaking during reeling.

---

### 3. Fish and Bait Customization

**Custom Fish and Bait Types**:
- Create new `FishData` and `BaitData` by right-clicking in the Project window, selecting `Create`, and choosing `FishData` or `BaitData`.
- Assign properties such as:
  - **Bait Modifier**: Affects bite timing for various fish types.
  - **Fish Stamina**: Impacts how long a fish can resist before being reeled in.
  - **Rarity**: Affects the spawn rate and probability of each fish type.

---

### 4. Fishing System States and Interactions

The **Simple Fishing** system operates through the following states:
- **Casting**: Initiates casting animations for the rod and bobber.
- **Bobbing**: The bobber bobs lightly on the water’s surface, awaiting a fish.
- **Biting**: Triggers when a fish bites; displays prompt to reel in.
- **Reeling**: Player reels in the fish, with stamina decreasing over time.
- **Catch/Miss/Line Break**: Result of the reeling process. Players either catch the fish, miss if they are too slow, or experience a line break if reeling too fast.

---

### 5. Audio Integration

Customize audio feedback by adding your audio clips to specific events in the `FishingSystem` component:
- **Casting**: Plays when casting line.
- **Bite Alert**: Sounds when a fish bites.
- **Reeling**: Triggered during reeling.
- **Line Break**: Plays if the line snaps.
- **Catch**: Triggered upon successful catch.

---

### 6. Popup and UI Customization

- **PopupManager**: Manages popup notifications for various events, including “Fish Bitten”, “Line Broke”, and “Fish Caught”.
- **QTE Progress Bar**: Displays reeling progress, with customizable colors and settings in the inspector.

---

### 7. Troubleshooting and FAQ

- **The bobber doesn’t appear after casting**:
  - Ensure that the `FishingSystem` is active and has successfully initialized the bobbing state.

- **Audio clips do not play**:
  - Verify that audio clips are assigned in the inspector and that audio sources are configured correctly.

- **Line breaks too frequently**:
  - Adjust the `breakChance` variable to lower the probability of line breaks.

For further assistance, please refer to our support email or the online forum for updates and community help.

---

With the **Simple Fishing** system, you can create a highly engaging and dynamic fishing experience in your game. Happy fishing! 🎣

## Support
For support and feature requests, please reach out via:
- Email: support@golemkin.com
- Website: www.golemkin.com
- Documentation updates will be provided for free.

