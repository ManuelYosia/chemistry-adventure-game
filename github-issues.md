# GitHub Issues — Dialogue, Task & Timer System

---

## Issue #1 — Create DialogueData ScriptableObject

### Description
Create a new `DialogueData` ScriptableObject that stores sequential dialogue lines for NPC conversations. This is the data foundation for the entire dialogue system — every professor interaction references a `DialogueData` asset.

### Task List
- [ ] Create `DialogueData.cs` in `Assets/_Game_/_Scripts/`
- [ ] Add fields: `speakerName` (string), `speakerPortrait` (Sprite), `lines` (string array with TextArea attribute)
- [ ] Add `CreateAssetMenu` attribute with menu path `Scriptable Objects/DialogueData`
- [ ] Verify asset can be created via `Right-click → Create → Scriptable Objects → DialogueData` in Unity Editor

### Goals
- A reusable data container for dialogue that can be assigned to any NPC or level
- Dialogue content is fully editable from the Inspector without touching code

---

## Issue #2 — Update LevelData with Dialogue and Timer Configuration

### Description
Extend the existing `LevelData` ScriptableObject to include references to intro/completion dialogues and timer configuration fields. This connects each level to its dialogue content and timer rules.

### Task List
- [ ] Add `introDialogue` field (type `DialogueData`) — the professor's task explanation dialogue
- [ ] Add `completionDialogue` field (type `DialogueData`) — the professor's congratulation dialogue
- [ ] Add `timerDuration` field (float, default 300f) — countdown duration in seconds
- [ ] Add `wrongPenalty` field (float, default 20f) — seconds deducted for wrong compound
- [ ] Add `bonusTime` field (float, default 60f) — seconds added for article/bonus puzzle
- [ ] Verify existing `LevelData` assets still load correctly after modification (no data loss)

### Goals
- Each level's dialogue and timer behavior is fully configurable from the Inspector
- Default values match the project design spec (5 min timer, -20s penalty, +60s bonus)

---

## Issue #3 — Implement Dialogue System (DialogueManager + DialogueUI)

### Description
Build the core dialogue playback system. `DialogueManager` handles sequencing and state, while `DialogueUI` handles the visual presentation with a typewriter text effect. All dialogue auto-plays when triggered — the player clicks to advance through lines.

### Task List
- [ ] Create `DialogueManager.cs` as a scene-level singleton
- [ ] Implement `StartDialogue(DialogueData data, System.Action onComplete)` method
- [ ] Implement `AdvanceLine()` method — complete typewriter if mid-reveal, else show next line
- [ ] Implement `IsDialogueActive` property
- [ ] Add C# events: `onDialogueStart`, `onDialogueEnd`
- [ ] Freeze player movement on dialogue start, unfreeze on dialogue end
- [ ] Create `DialogueUI.cs` for visual presentation
- [ ] Implement typewriter text effect (character-by-character reveal at configurable speed)
- [ ] Show/hide dialogue panel based on `DialogueManager` events
- [ ] Display speaker name, portrait, and current dialogue line
- [ ] Add continue indicator (▼ arrow with pulse animation)
- [ ] Handle click input to call `DialogueManager.AdvanceLine()`
- [ ] Design and build `DialoguePanel` prefab in Unity Editor (anchored bottom of screen)

### Goals
- Dialogue plays line-by-line with a polished typewriter effect
- Player movement is frozen while dialogue is active
- The system fires events that other systems (timer, etc.) can subscribe to
- Panel hides automatically after the last line

---

## Issue #4 — Add Player Movement Freeze During Dialogue

### Description
Modify `PlayerMovement.cs` to support freezing/unfreezing player movement. When a dialogue box is active, the player must not be able to move. The `DialogueManager` will call `SetFrozen(true/false)`.

### Task List
- [ ] Add `private bool isFrozen` field to `PlayerMovement.cs`
- [ ] Add `public void SetFrozen(bool frozen)` method
- [ ] When frozen: set velocity to zero, skip input reading in `Update()`
- [ ] When unfrozen: resume normal input reading
- [ ] Verify player stops immediately when frozen (no slide/drift)

### Goals
- Player cannot move while any dialogue box is active
- Movement resumes cleanly after dialogue ends with no side effects

---

## Issue #5 — Implement Task State Manager

### Description
Create `TaskManager.cs` — a lightweight state tracker that tracks whether the player has received their task from the professor and whether they've completed it. Other systems (combiner, timer, save result) subscribe to its events.

### Task List
- [ ] Create `TaskManager.cs` as a scene-level singleton
- [ ] Define `TaskState` enum: `None`, `Active`, `Completed`
- [ ] Implement `CurrentState` property
- [ ] Implement `CurrentLevelData` property (set when task assigned)
- [ ] Implement `AssignTask(LevelData level)` method — transitions state from `None` to `Active`
- [ ] Implement `CompleteTask()` method — transitions state from `Active` to `Completed`
- [ ] Add C# events: `onTaskAssigned`, `onTaskCompleted`
- [ ] Prevent invalid state transitions (e.g., can't complete a task that hasn't been assigned)

### Goals
- Single source of truth for "what phase is the player in" within a level
- Clean event-based hooks for timer, combiner, and save systems to subscribe to

---

## Issue #6 — Implement NPC Auto-Trigger Interaction

### Description
Create `NPCInteraction.cs` extending the existing `Interactable` base class. When the player walks into the NPC's trigger zone, the intro dialogue starts automatically — no button press required. After dialogue completes, the task is assigned via `TaskManager`.

### Task List
- [ ] Create `NPCInteraction.cs` extending `Interactable`
- [ ] Add `LevelData` reference field (assigned in Inspector)
- [ ] Implement `OnTriggerEnter2D` to detect player entering trigger zone
- [ ] On trigger enter: call `Interact()` automatically
- [ ] In `Interact()`: call `DialogueManager.StartDialogue(levelData.introDialogue)`
- [ ] On dialogue complete callback: call `TaskManager.Instance.AssignTask(levelData)`
- [ ] Add guard: skip interaction if `TaskManager.CurrentState != None` (prevent re-trigger)
- [ ] Add guard: skip if `DialogueManager.IsDialogueActive` (prevent overlap)
- [ ] Add `CircleCollider2D` (Is Trigger) to NPC prefab in Unity Editor
- [ ] Wire `NPCInteraction` component to existing `NPC.prefab`

### Goals
- Dialogue triggers seamlessly when the player approaches the professor
- Task is assigned automatically after the professor finishes talking
- No duplicate triggers or dialogue overlaps

---

## Issue #7 — Implement Timer System

### Description
Create `TimerManager.cs` — a countdown timer that starts when the task is assigned, pauses during dialogue, and supports time bonuses and penalties. When time runs out, the level fails.

### Task List
- [ ] Create `TimerManager.cs` as a scene-level singleton
- [ ] Implement countdown from configurable duration (reads from `LevelData.timerDuration`)
- [ ] Implement `StartTimer(float duration)` method
- [ ] Implement `PauseTimer()` and `ResumeTimer()` methods
- [ ] Implement `StopTimer()` method (freezes remaining time for score calculation)
- [ ] Implement `AddTime(float seconds)` for article/bonus rewards (+60s)
- [ ] Implement `DeductTime(float seconds)` for wrong compound penalty (-20s)
- [ ] Expose `RemainingTime`, `MaxTime`, `IsRunning`, `IsPaused` properties
- [ ] Add C# events: `onTimerStart`, `onTimerStop`, `onTimeUp`
- [ ] Subscribe to `TaskManager.onTaskAssigned` → start timer
- [ ] Subscribe to `DialogueManager.onDialogueStart` → pause timer
- [ ] Subscribe to `DialogueManager.onDialogueEnd` → resume timer
- [ ] Fire `onTimeUp` when remaining time reaches 0 (level failed)
- [ ] Clamp remaining time to 0 (no negative values)

### Goals
- Timer counts down accurately during gameplay
- Timer pauses cleanly during any dialogue and resumes from the same point
- Bonus/penalty time modifications work correctly
- Level fails automatically when time runs out

---

## Issue #8 — Implement Score and Star Calculation

### Description
Create `ScoreManager.cs` that calculates the player's final score and star rating when a level is completed. Score is based on remaining time plus bonus points earned.

### Task List
- [ ] Create `ScoreManager.cs` as a scene-level singleton
- [ ] Implement `BonusPoints` property (tracks bonus points earned during level)
- [ ] Implement `AddBonusPoint(int points)` method (+1 for article puzzle)
- [ ] Implement `CalculateResult()` method — computes final score and star rating
- [ ] Score formula: `FinalScore = RemainingTimeSeconds + (BonusPoints × Multiplier)`
- [ ] Star thresholds: 3 stars (≥70% max), 2 stars (≥40% max), 1 star (completed), 0 stars (failed)
- [ ] Expose `FinalScore`, `Stars` properties
- [ ] Add C# event: `onResultCalculated(int stars, float score, int bonus)`
- [ ] Subscribe to `TaskManager.onTaskCompleted` → call `CalculateResult()`

### Goals
- Score is calculated accurately based on time + bonus
- Star rating provides meaningful performance feedback
- Result data is ready to be sent to the backend save endpoint

---

## Issue #9 — Implement Level HUD (Timer + Score Display)

### Description
Create `HUDManager.cs` that displays the countdown timer and bonus points on screen during gameplay. Timer text changes color as time gets low to create urgency.

### Task List
- [ ] Create `HUDManager.cs` as a MonoBehaviour
- [ ] Add TextMeshProUGUI references for timer text and bonus text
- [ ] Read `TimerManager.RemainingTime` every frame and display as MM:SS format
- [ ] Implement timer color rules: green (>120s), yellow (60-120s), red (<60s)
- [ ] Add pulse animation on timer text when under 60 seconds
- [ ] Update bonus point display when `ScoreManager.BonusPoints` changes
- [ ] Show HUD when `TaskManager.CurrentState == Active`, hide otherwise
- [ ] Design and build `HUDPanel` prefab in Unity Editor (anchored top of screen)
- [ ] Add timer icon and bonus/star icon to the HUD layout

### Goals
- Player always sees how much time remains during gameplay
- Visual urgency increases as time runs low (color + animation)
- HUD is clean and non-intrusive

---

## Issue #10 — Scene Wiring and Integration Testing

### Description
Wire all new managers and prefabs into the School Level 1 scene and run integration tests to verify the complete flow works end-to-end.

### Task List
- [ ] Create DialogueData assets for School Level 1 (intro + completion)
- [ ] Assign dialogue assets to `SchoolMap/Level1.asset` LevelData
- [ ] Set timer config on LevelData (300s default, 20s penalty, 60s bonus)
- [ ] Add `DialogueManager` GameObject to Corridor scene
- [ ] Add `TaskManager` GameObject to Corridor scene
- [ ] Add `TimerManager` GameObject to Corridor scene
- [ ] Add `ScoreManager` GameObject to Corridor scene
- [ ] Place `DialoguePanel` prefab in scene Canvas
- [ ] Place `HUDPanel` prefab in scene Canvas
- [ ] Wire `NPCInteraction` on Professor NPC with LevelData reference
- [ ] **Test:** Walk to NPC → dialogue auto-starts, player frozen
- [ ] **Test:** Click through dialogue → task assigned, timer starts
- [ ] **Test:** Trigger dialogue mid-timer → timer pauses
- [ ] **Test:** Close dialogue → timer resumes
- [ ] **Test:** Deduct/add time → values update correctly
- [ ] **Test:** Let timer reach 0 → fail state triggers
- [ ] **Test:** Complete task → score calculated, stars determined
- [ ] **Test:** Walk into NPC again → no duplicate dialogue

### Goals
- All systems work together in a complete end-to-end flow
- One fully working School level scene as the reference for replicating to other levels
