# Chemistry Adventure Game — Unity Client Documentation

## 1. Project Overview

**Chemistry Adventure Game** is a 2D educational game built with Unity that teaches chemical bonding concepts through world exploration, drag-and-drop chemistry puzzles, timer-based challenges, and leaderboards.

| Layer | Technology |
|-------|-----------|
| Engine | Unity 2022.3 LTS+ (URP) |
| Language | C# |
| Input | Unity Input System Package |
| Backend | PHP REST API (Laravel) → MySQL |
| Data | Unity ScriptableObjects |

---

## 2. System Architecture

The project follows a **Client-Server architecture**. The Unity client communicates with a PHP REST API backend via HTTP requests. Game content (elements, compounds, levels) is configured entirely through ScriptableObjects — no chemistry rules are hardcoded in C#.

### High-Level Data Flow

```
Player → Unity Client → ApiManager (HTTP) → PHP REST API → MySQL Database
```

### Module Organization

The codebase is organized into **13 modules**, each with a single responsibility:

| # | Module | Responsibility |
|---|--------|---------------|
| 01 | Core System | App lifecycle, singletons, API client, session management |
| 02 | Authentication | Login, register, account profile, logout |
| 03 | Progression | Map/level selection, unlock logic |
| 04 | Content Data | ScriptableObject definitions for all game content |
| 05 | World Exploration | Player movement, interaction system, collectables, obstacles |
| 06 | Dialogue & Tasks | Dialogue system, task state machine |
| 07 | Chemistry Workspace | Drag-and-drop workspace, inventory, bonding, quiz |
| 08 | Compound Validation | Rule-based chemistry validation (octet rule, centrality) |
| 09 | Timer & Score | Countdown timer, scoring, HUD display |
| 10 | Results System | Win/lose panels |
| 11 | Save Result | Progress persistence to backend |
| 12 | Leaderboard | Global ranking display |
| 13 | Audio System | BGM, SFX, mute toggle |

---

## 3. Module Details

---

### Module 01 — Core System

This module provides the foundational singletons and services that persist across scenes.

#### `Main` *(MonoBehaviour — Singleton)*

The application entry point. Persists across scenes via `DontDestroyOnLoad`. Initializes the global `ApiManager` reference and triggers background music.

| Type | Name | Description |
|------|------|-------------|
| **Attribute** | `Instance : Main` | Static singleton reference |
| **Attribute** | `ApiManager : ApiManager` | Static reference to the API client |
| **Method** | `Awake()` | Singleton setup, `DontDestroyOnLoad`, gets `ApiManager` component |
| **Method** | `Update()` | Continuously ensures BGM is playing |

---

#### `ApiManager` *(MonoBehaviour)*

Centralized HTTP client for all backend communication. All methods are generic coroutines that deserialize JSON responses into typed objects.

| Type | Name | Description |
|------|------|-------------|
| **Attribute** | `baseUrl : string` | Backend API base URL |
| **Method** | `Login<T>(email, password, onSuccess)` | POST `/login` — authenticates user |
| **Method** | `Register<T>(username, email, password, onSuccess)` | POST `/register` — creates account |
| **Method** | `Logout<T>(onSuccess)` | POST `/logout` — invalidates token |
| **Method** | `GetUser<T>(onSuccess)` | GET `/user` — fetches profile (Auth) |
| **Method** | `GetPlayerProgress<T>(onSuccess)` | GET `/progress` — fetches unlock state (Auth) |
| **Method** | `GetPlayerMapData<T>(onSuccess)` | GET `/level-result/map-stars` — stars per map (Auth) |
| **Method** | `SaveLevelResult<T>(mapId, levelId, score, stars, isCompleted, isFinalLevel, onSuccess)` | POST `/level-result/save` (Auth) |
| **Method** | `GetMapLevelResults<T>(mapId, onSuccess)` | GET `/level-result/map?map_id=` (Auth) |
| **Method** | `GetGlobalLeaderboard<T>(limit, onSuccess)` | GET `/leaderboard/global?limit=` |

All methods attach `Authorization: Bearer <token>` from `PlayerPrefs` for authenticated routes.

---

#### `LevelSessionManager` *(MonoBehaviour — Singleton)*

Orchestrates the end-of-level flow: stops the timer, calculates score, saves results to backend, then shows the win panel.

| Type | Name | Description |
|------|------|-------------|
| **Attribute** | `Instance : LevelSessionManager` | Static singleton |
| **Attribute** | `currentMapId : int` | Active map ID (default 1) |
| **Attribute** | `currentLevelId : int` | Active level ID (default 1) |
| **Attribute** | `levelData : LevelData` | Reference to the level's ScriptableObject |
| **Method** | `Start()` | Subscribes to `TaskManager.OnLevelCompleted`, auto-initializes level |
| **Method** | `HandleLevelCompleted()` | Entry point when level is completed |
| **Method** | `ProcessLevelCompletion()` | Coroutine: calculates score → saves to API → shows win panel |

**Inner class:** `SaveResponse` — DTO with `status` and `message` fields.

---

#### `SceneManager` *(MonoBehaviour)*

Lightweight scene transition helper.

| Type | Name | Description |
|------|------|-------------|
| **Method** | `Play()` | Loads `SelectMap` scene if user has a valid token |
| **Method** | `NextScene(sceneName)` | Loads the specified scene by name |

---

#### `UIManager` *(MonoBehaviour)*

Toggles main menu UI elements based on authentication state.

| Type | Name | Description |
|------|------|-------------|
| **Attribute** | `authButtons : GameObject` | Login/Register button container |
| **Attribute** | `profileContainer : GameObject` | Profile panel container |
| **Method** | `Update()` | Shows profile if token exists, otherwise shows auth buttons |

---

#### `PauseMenu` *(MonoBehaviour — Singleton)*

In-game pause functionality. Freezes time, player, and shows pause panel.

| Type | Name | Description |
|------|------|-------------|
| **Attribute** | `Instance : PauseMenu` | Static singleton |
| **Attribute** | `pausePanel : GameObject` | Pause UI panel |
| **Attribute** | `isPaused : bool` | Current pause state |
| **Property** | `IsPaused : bool` | Public read-only accessor |
| **Method** | `TogglePause()` | Flips pause state |
| **Method** | `PauseGame()` | Sets `Time.timeScale = 0`, freezes player, shows panel |
| **Method** | `ResumeGame()` | Restores `Time.timeScale = 1`, unfreezes player |
| **Method** | `RestartLevel()` | Reloads current scene |
| **Method** | `ExitLevel()` | Returns to `SelectMap` scene |

---

### Module 02 — Authentication

Handles user registration, login, and account management via the backend API.

#### `Login` *(MonoBehaviour)*

Login form controller. Validates input, sends credentials to API, stores token in `PlayerPrefs`.

| Type | Name | Description |
|------|------|-------------|
| **Attribute** | `emailField : InputField` | Email input |
| **Attribute** | `passwordField : InputField` | Password input |
| **Attribute** | `errorText : TextMeshProUGUI` | Error/status display |
| **Attribute** | `authContainer : GameObject` | Auth buttons container |
| **Attribute** | `profileContainer : GameObject` | Profile container |
| **Attribute** | `panel : GameObject` | Login panel |
| **Method** | `OnSubmit()` | Validates fields, calls `ApiManager.Login` |
| **Method** | `OnLoginResponse(response)` | Stores token/username/email in PlayerPrefs, toggles UI |

**Inner classes:** `User` (id, username, email), `LoginData` (token, user), `LoginResponse` (status, message, data).

---

#### `Register` *(MonoBehaviour)*

Registration form controller.

| Type | Name | Description |
|------|------|-------------|
| **Attribute** | `emailField, usernameField, passwordField : InputField` | Form inputs |
| **Attribute** | `errorText : TextMeshProUGUI` | Status display |
| **Attribute** | `panel : GameObject` | Register panel |
| **Method** | `OnSubmit()` | Validates fields, calls `ApiManager.Register` |
| **Method** | `OnRegisterResponse(response)` | Shows success message, auto-closes panel |
| **Method** | `ClosePanel()` | Hides the register panel |

**Inner class:** `RegisterResponse` (status, message).

---

#### `Account` *(MonoBehaviour)*

Displays user profile info and handles logout.

| Type | Name | Description |
|------|------|-------------|
| **Attribute** | `usernameObject : Text` | Username display |
| **Attribute** | `levelObject : Text` | Current level display |
| **Method** | `OnEnable()` | Fetches user data from API when panel becomes active |
| **Method** | `OnGetUserSuccess(response)` | Populates username and level text |
| **Method** | `Logout()` | Calls `ApiManager.Logout` |
| **Method** | `OnLogoutResponse(response)` | Clears PlayerPrefs, loads initial scene |

**Inner classes:** `User` (username, email, highest_unlocked_map/level, total_score/stars), `GetUserResponse`, `LogoutResponse`.

---

### Module 03 — Progression

Manages map and level selection screens with backend-driven unlock logic.

#### `MapManager` *(MonoBehaviour)*

Controls the map selection UI. Fetches player progress to determine which maps are unlocked and displays star counts.

| Type | Name | Description |
|------|------|-------------|
| **Attribute** | `maps : List<MapData>` | Map ScriptableObject references |
| **Attribute** | `mapCards : List<Button>` | UI card buttons |
| **Attribute** | `highestUnlockedMap : int` | Derived from backend |
| **Method** | `Start()` | Locks all cards, fetches progress and map star data |
| **Method** | `OnMapCardClicked(index)` | Saves `CurrentMap` to PlayerPrefs, loads map scene |
| **Method** | `OnGetProgressSuccess(response)` | Unlocks cards up to `highest_unlocked_map_id` |
| **Method** | `OnGetPlayerMapSuccess(response)` | Updates star counter text on each card |

**Inner classes:** `ProgressData`, `GetProgressResponse`, `PlayerMapData`, `GetPlayerMapDataResponse`.

---

#### `LevelManager` *(MonoBehaviour)*

Controls the level selection UI within a specific map.

| Type | Name | Description |
|------|------|-------------|
| **Attribute** | `levelCards : List<Button>` | Level card buttons |
| **Attribute** | `levels : List<LevelData>` | Level ScriptableObject references |
| **Method** | `Start()` | Locks all levels, fetches progress and level results |
| **Method** | `OnGetProgressSuccess(response)` | Unlocks levels based on map/level comparison |
| **Method** | `OnGetLevelResultsSuccess(response)` | Updates star counter per level card |

**Inner classes:** `LevelResult`, `GetMapResultsResponse`, `ProgressData`, `GetProgressResponse`.

---

### Module 04 — Content Data (ScriptableObjects)

All game content is defined through ScriptableObjects — zero hardcoded chemistry rules. This module contains only data definitions.

#### `ElementData` *(ScriptableObject)*

Represents a chemical element (atom).

| Attribute | Type | Description |
|-----------|------|-------------|
| `elementName` | string | Display name (e.g., "Hydrogen") |
| `symbol` | string | Chemical symbol (e.g., "H") |
| `valenceElectrons` | int | Number of valence electrons |
| `icon` | Sprite | Visual icon for the element |

---

#### `CompoundData` *(ScriptableObject)*

Represents a chemical compound with its bonding rules.

| Attribute | Type | Description |
|-----------|------|-------------|
| `compoundName` | string | Display name (e.g., "Water") |
| `formula` | string | Chemical formula (e.g., "H2O") |
| `bondType` | BondType | SingleCovalent / DoubleCovalent / TripleCovalent |
| `elements` | List\<ElementData\> | Required elements |
| `icon` | Sprite | Visual icon |
| `centralElements` | List\<ElementData\> | Elements that must be central in topology |
| `peripheralElements` | List\<ElementData\> | Elements that must be peripheral |

**`BondType` enum:** `SingleCovalent`, `DoubleCovalent`, `TripleCovalent`.

---

#### `QuestionData` *(ScriptableObject)*

Multiple-choice quiz question.

| Attribute | Type | Description |
|-----------|------|-------------|
| `questionText` | string | The question prompt |
| `hintText` | string | Hint shown after 3 wrong attempts |
| `options` | List\<string\> | Answer choices |
| `correctOptionIndex` | int | Index of the correct answer |

---

#### `MapData` *(ScriptableObject)*

Defines a game map (world).

| Attribute | Type | Description |
|-----------|------|-------------|
| `mapId` | int | Unique map identifier |
| `mapName` | string | Display name |
| `thumbnail` | Sprite | Preview image |
| `levels` | List\<LevelData\> | Levels within this map |
| `sceneName` | string | Unity scene to load |

---

#### `LevelData` *(ScriptableObject)*

Defines a single level's configuration.

| Attribute | Type | Description |
|-----------|------|-------------|
| `levelId` | int | Unique level identifier |
| `unlockedByDefault` | bool | Whether level starts unlocked |
| `initialTask` | TaskData | First task in the level sequence |
| `timeLimit` | int | Countdown duration in seconds (default 300) |
| `penaltyAmount` | int | Seconds deducted per wrong answer (default 20) |
| `bonusAmount` | int | Seconds added per bonus item (default 60) |

---

#### `AudioData` *(ScriptableObject)*

Wraps an AudioClip with playback settings.

| Attribute | Type | Description |
|-----------|------|-------------|
| `clip` | AudioClip | The audio file |
| `volume` | float | Volume (0–1) |
| `pitch` | float | Pitch (0.1–3) |
| `loop` | bool | Whether to loop |

---

#### `AudioLibrary` *(ScriptableObject)*

Dictionary-style lookup of audio assets by string ID.

| Type | Name | Description |
|------|------|-------------|
| **Attribute** | `audioMappings : List<AudioMapping>` | ID-to-AudioData pairs |
| **Attribute** | `libraryDict : Dictionary<string, AudioData>` | Runtime lookup cache |
| **Method** | `Initialize()` | Builds the dictionary from the mapping list |
| **Method** | `GetAudio(id) : AudioData` | Retrieves AudioData by string ID |

**Inner struct:** `AudioMapping` — contains `id : string` and `audioData : AudioData`.

---

#### Dialogue Data Hierarchy

**`DialogueEntry`** *(Serializable class)* — A single line of dialogue.

| Attribute | Type | Description |
|-----------|------|-------------|
| `characterName` | string | Speaker name |
| `characterSprite` | Sprite | Speaker portrait |
| `dialogueText` | string | Text content |

**`DialogueData`** *(ScriptableObject — Base class)* — A sequence of dialogue entries.

| Attribute | Type | Description |
|-----------|------|-------------|
| `dialogueEntries` | List\<DialogueEntry\> | Ordered list of dialogue lines |

**`InstructionDialogueData`** *(extends DialogueData)* — Dialogue that assigns a task.

| Attribute | Type | Description |
|-----------|------|-------------|
| `nextDialogue` | DialogueData | Follow-up dialogue |
| `taskToAssign` | TaskData | Task to assign when dialogue ends |
| `waitingDialogue` | DialogueData | Dialogue shown while task is active |

**`NormalDialogueData`** *(extends DialogueData)* — Dialogue that chains to another.

| Attribute | Type | Description |
|-----------|------|-------------|
| `nextDialogue` | DialogueData | Next dialogue to auto-play |

---

#### Task Data Hierarchy

**`TaskData`** *(ScriptableObject — Base class)* — Defines a player objective.

| Attribute | Type | Description |
|-----------|------|-------------|
| `type` | TaskType | Submission / AnsweringQuestion / Exploration / Crafting |
| `showTaskOnHUD` | bool | Whether to display on HUD |
| `hudDescription` | string | HUD text |
| `onSuccessDialogue` | DialogueData | Dialogue triggered on completion |
| `completesLevel` | bool | Whether completing this task ends the level |

**`ExplorationTaskData`** *(extends TaskData)* — Find a specific interactable.

| Attribute | Type |
|-----------|------|
| `targetInteractableID` | string |
| `explorationHint` | string |

**`CraftingTaskData`** *(extends TaskData)* — Craft a specific compound.

| Attribute | Type |
|-----------|------|
| `targetCompound` | CompoundData |
| `workspaceHint` | string |

**`QuestionTaskData`** *(extends TaskData)* — Answer a quiz question.

| Attribute | Type |
|-----------|------|
| `question` | QuestionData |

**`SubmissionTaskData`** *(extends TaskData)* — Deliver a compound to NPC.

| Attribute | Type |
|-----------|------|
| `targetCompound` | CompoundData |

---

### Module 05 — World Exploration

Handles player movement, interaction detection, and world objects.

#### `PlayerMovement` *(MonoBehaviour)*

Physics-based 2D player controller with 8-directional animation.

| Type | Name | Description |
|------|------|-------------|
| **Attribute** | `rb : Rigidbody2D` | Physics body |
| **Attribute** | `speed : int` | Movement speed |
| **Attribute** | `playerControls : InputAction` | Input System action |
| **Attribute** | `animator : Animator` | Animation controller |
| **Attribute** | `isFrozen : bool` | Movement lock flag |
| **Attribute** | `lastDirection : PlayerDirection` | Last facing direction |
| **Property** | `CanMove : bool` | Returns `!isFrozen` |
| **Method** | `SetFrozen(frozen)` | Freezes/unfreezes, zeroes velocity |
| **Method** | `Update()` | Reads input, updates animations |
| **Method** | `UpdateAnimations()` | Sets animator bools for run/idle per direction |
| **Method** | `FixedUpdate()` | Applies velocity to Rigidbody2D |

**Enums:** `PlayerState` (Idle, Walking), `PlayerDirection` (Up, Down, Left, Right).

---

#### `Interactable` *(abstract MonoBehaviour)*

Base class for all interactable world objects.

| Type | Name | Description |
|------|------|-------------|
| **Property** | `RequiresActiveTask : bool` | Virtual, default `true` |
| **Method** | `Interact()` | Abstract — subclass implements |

---

#### `NPCInteraction` *(extends Interactable)*

Professor NPC — the primary quest giver. Handles dialogue, quiz, submission, and exploration tasks.

| Type | Name | Description |
|------|------|-------------|
| **Attribute** | `levelData : LevelData` | Level configuration |
| **Attribute** | `interactableID : string` | Default "Professor" |
| **Attribute** | `defaultDialogue : DialogueData` | Fallback dialogue |
| **Method** | `OnTriggerEnter2D(collision)` | Auto-submits compound if player has it |
| **Method** | `Interact()` | Initializes level, starts game loop, dispatches by task type |
| **Method** | `HandleQuestionTask(task)` | Opens QuizUI |
| **Method** | `HandleSubmissionTask(task)` | Validates inventory, completes or hints |
| **Method** | `HandleExplorationTask(task)` | Completes if ID matches |

---

#### `CollectableItem` *(MonoBehaviour)*

World pickup items (Elements or PaperPieces). Collected on trigger contact.

| Type | Name | Description |
|------|------|-------------|
| **Attribute** | `itemType : ItemType` | Element or PaperPiece |
| **Attribute** | `elementData : ElementData` | Element data (if Element) |
| **Attribute** | `collectableID : string` | For exploration task matching |
| **Method** | `Collect()` | Adds to inventory or applies time bonus |
| **Method** | `CheckExplorationTask()` | Completes matching exploration task |
| **Method** | `ApplyTimeBonus()` | Adds time via TimerManager |

---

#### `Obstacle` *(MonoBehaviour)*

Hazard that deducts time on player collision with cooldown.

| Type | Name | Description |
|------|------|-------------|
| **Attribute** | `penaltyTime : float` | Seconds to deduct (default 10) |
| **Attribute** | `penaltyCooldown : float` | Cooldown between penalties (default 1.5s) |
| **Attribute** | `useTrigger : bool` | Trigger vs collision mode |
| **Method** | `TryApplyPenalty()` | Checks cooldown, calls `TimerManager.DeductTime()` |

---

#### `PlayerInteraction` *(MonoBehaviour)*

Detects nearest `Interactable` within range and triggers on E key press.

| Type | Name | Description |
|------|------|-------------|
| **Attribute** | `interactionRange : float` | Detection radius |
| **Attribute** | `interactableLayer : LayerMask` | Physics layer filter |
| **Method** | `Update()` | Finds nearest, triggers on key press |
| **Method** | `FindNearestInteractable()` | Uses `Physics2D.OverlapCircleAll` |

---

#### `TaskInteractable` *(extends Interactable)* — Completes exploration tasks by matching `interactableID`.

#### `CombinerInteraction` *(extends Interactable)* — Opens workspace, optionally completes exploration tasks.

---

### Module 06 — Dialogue & Tasks

#### `TaskManager` *(MonoBehaviour — Singleton)*

Central task state machine controlling the entire level flow.

| Type | Name | Description |
|------|------|-------------|
| **Property** | `CurrentState : TaskState` | None / Active / Completed |
| **Property** | `CurrentLevelData : LevelData` | Active level |
| **Property** | `CurrentTask : TaskData` | Active task |
| **Property** | `IsGameLoopStarted : bool` | Whether gameplay has begun |
| **Event** | `OnTaskAssigned(TaskData)` | New task assigned |
| **Event** | `OnTaskCompleted` | Task completed |
| **Event** | `OnLevelCompleted` | Level-ending task done |
| **Event** | `OnGameLoopStarted` | Game loop started |
| **Method** | `InitializeLevel(level)` | Sets level data, assigns initial task |
| **Method** | `AssignTask(task)` | Sets task, state = Active |
| **Method** | `StartGameLoop()` | One-time game loop activation |
| **Method** | `CompleteTask()` | Clears task, triggers success dialogue, checks level end |
| **Method** | `CompleteLevel()` | Fires OnLevelCompleted |
| **Method** | `ResetTask()` | Clears all state |

**`TaskState` enum:** `None`, `Active`, `Completed`.

---

#### `DialogueManager` *(MonoBehaviour — Singleton)*

Typewriter-style dialogue with player freeze. Handles `InstructionDialogueData` (assigns tasks) and `NormalDialogueData` (chains dialogues).

| Type | Name | Description |
|------|------|-------------|
| **Attribute** | `dialoguePanel, nameText, dialogueText, characterIcon` | UI references |
| **Attribute** | `typingSpeed : float` | Delay per character (0.05s) |
| **Event** | `OnDialogueStart / OnDialogueEnd` | Lifecycle events |
| **Method** | `StartDialogue(dialogue)` | Queues entries, freezes player |
| **Method** | `DisplayNextSentence()` | Types next entry or ends |
| **Method** | `TypeSentence(sentence)` | Coroutine: typewriter with SFX |
| **Method** | `EndDialogue()` | Assigns task (Instruction) or chains (Normal) |

---

#### `DialogueUI` *(MonoBehaviour)*

Input handler — advances dialogue on Space/Enter key press.

| Method | Description |
|--------|-------------|
| `AdvanceDialogue()` | Calls `DialogueManager.DisplayNextSentence()` |

---

### Module 07 — Chemistry Workspace

#### `WorkspaceManager` *(MonoBehaviour — Singleton, IDropHandler)*

Master controller for drag-and-drop chemistry workspace.

| Type | Name | Description |
|------|------|-------------|
| **Attribute** | `allCompoundsDatabase : List<CompoundData>` | All valid compounds |
| **Attribute** | `nodes : List<CombinerNode>` | Active element nodes |
| **Attribute** | `bonds : List<BondConnector>` | Active bonds |
| **Property** | `IsWorkspaceActive : bool` | Whether UI is open |
| **Method** | `OpenWorkspace()` | Shows UI, freezes player |
| **Method** | `CloseWorkspace()` | Hides UI, returns elements to inventory |
| **Method** | `OnDrop(eventData)` | Handles element drops, creates CombinerNodes |
| **Method** | `OnNodeRightClick(node)` | Starts drawing a bond |
| **Method** | `OnNodeLeftClick(node)` | Finishes bond or increments level |
| **Method** | `CheckValidation()` | Validates against all compounds |
| **Method** | `CraftCompound()` | Matches compounds, applies penalties |
| **Method** | `ValidateWithTask(crafted)` | Adds to inventory, completes crafting task |
| **Method** | `ToggleValenceHint()` | Shows valence reference panel |
| **Method** | `ClearWorkspace()` | Destroys all nodes/bonds |

---

#### `DraggableItem` *(MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler)*

Draggable UI element for elements and compounds.

| Type | Name | Description |
|------|------|-------------|
| **Attribute** | `elementData : ElementData` | Element data |
| **Attribute** | `compoundData : CompoundData` | Compound data |
| **Method** | `Setup(ElementData) / Setup(CompoundData)` | Configures visual |
| **Method** | `OnBeginDrag/OnDrag/OnEndDrag` | Drag lifecycle |

---

#### `CombinerNode` *(MonoBehaviour, IPointerDownHandler)*

Element in workspace. Right-click starts bond, left-click finishes.

| Type | Name | Description |
|------|------|-------------|
| **Property** | `elementData : ElementData` | Read-only |
| **Method** | `Setup(data)` | Assigns element |
| **Method** | `OnPointerDown(eventData)` | Routes clicks to WorkspaceManager |
| **Method** | `SetStabilityHighlight(isStable)` | White (stable) or red (unstable) |

---

#### `BondConnector` *(MonoBehaviour, IPointerDownHandler)*

Visual bond line. Supports single/double/triple bonds.

| Type | Name | Description |
|------|------|-------------|
| **Property** | `IsDrawing : bool`, `BondLevel : int` | State |
| **Property** | `StartNode / EndNode : CombinerNode` | Connected nodes |
| **Method** | `StartDrawing / FinishDrawing` | Bond creation |
| **Method** | `IncrementBondLevel()` | Cycles 1→2→3→1 |
| **Method** | `OnPointerDown` | Click to remove bond |

---

#### `InventoryManager` *(MonoBehaviour — Singleton)*

Manages inventory slots for elements and compounds.

| Method | Description |
|--------|-------------|
| `AddItem(ElementData/CompoundData) : bool` | Spawns in first empty slot |
| `HasItem(CompoundData) : bool` | Checks inventory |
| `RemoveItem(CompoundData)` | Destroys matching item |

---

#### `InventorySlot` *(MonoBehaviour, IDropHandler)* — Single slot, `IsOccupied` based on child count.

#### `DropableArea` *(MonoBehaviour, IDropHandler)* — Validates drop within bounds.

#### `DropableSlot` *(MonoBehaviour, IDropHandler)* — Always accepts drop.

#### `WorkspaceDropArea` *(MonoBehaviour, IDropHandler)* — Forwards to WorkspaceManager.

---

#### `QuizUI` *(MonoBehaviour — Singleton)*

Multiple-choice quiz panel for question tasks.

| Type | Name | Description |
|------|------|-------------|
| **Property** | `IsQuizActive : bool` | Panel visibility |
| **Method** | `ShowQuiz(question)` | Displays question, generates buttons |
| **Method** | `SubmitAnswer(index)` | Validates, applies penalty or completes task |
| **Method** | `ToggleHint()` | Shows hint after 3 wrong answers |

---

### Module 08 — Compound Validation

#### `ValidationResult` *(struct)*

| Attribute | Type | Description |
|-----------|------|-------------|
| `IsCorrect` | bool | Compound matches target |
| `IsStable` | bool | All atoms satisfy octet/duet |
| `Message` | string | Feedback text |
| `UnstableNodes` | List\<CombinerNode\> | Failing nodes |

#### `CompoundValidator` *(MonoBehaviour — Singleton)*

Validates workspace against target using: (1) Element count, (2) Element type match, (3) Octet/Duet rule, (4) Centrality topology.

| Method | Description |
|--------|-------------|
| `Validate(nodes, bonds, target) : ValidationResult` | Full validation |
| `GetSharedElectrons(node, bonds) : int` | Bond electron count |
| `CheckCentrality(nodes, bonds, target) : bool` | Topology check |

---

### Module 09 — Timer & Score

#### `TimerManager` *(MonoBehaviour — Singleton)*

Countdown timer. Auto-starts on game loop. Pauses during dialogue.

| Type | Name | Description |
|------|------|-------------|
| **Property** | `RemainingTime, MaxTime : float` | Time state |
| **Property** | `IsRunning, IsPaused : bool` | Timer state |
| **Event** | `OnTimerStart, OnTimerStop, OnTimeUp` | Lifecycle |
| **Method** | `StartTimer(duration)` | Starts countdown |
| **Method** | `PauseTimer() / ResumeTimer()` | Pause/resume |
| **Method** | `AddTime(seconds) / DeductTime(seconds)` | Modify time |

---

#### `ScoreManager` *(MonoBehaviour — Singleton)*

Calculates score = RemainingTime + (Bonus × Multiplier). Stars: ≥70% → 3★, ≥40% → 2★, else 1★.

| Type | Name | Description |
|------|------|-------------|
| **Property** | `BonusPoints, FinalScore, Stars : int` | Results |
| **Event** | `OnResultCalculated(stars, score, bonus)` | Fired after calc |
| **Method** | `AddBonusPoint(points)` | Adds bonus |
| **Method** | `CalculateResult()` | Calculates score and stars |
| **Method** | `ResetScore()` | Clears values |

---

#### `HUDManager` *(MonoBehaviour — Singleton)*

Displays timer (with color coding and pulse animation), bonus counter, and task hints. Hides hint when other panels are open.

| Method | Description |
|--------|-------------|
| `SetActionHint(text)` | Updates task hint |
| `UpdateTimerDisplay()` | MM:SS format, green→yellow→red, pulse under 60s |
| `UpdateBonusDisplay()` | Shows bonus points |

---

### Module 10 — Results System

#### `ResultUI` *(MonoBehaviour — Singleton)*

Displays win/lose panels at level end. Subscribes to `TimerManager.OnTimeUp` for automatic lose trigger.

| Type | Name | Description |
|------|------|-------------|
| **Attribute** | `winPanel / losePanel : GameObject` | Result panels |
| **Attribute** | `scoreText, timeBonusText : TextMeshProUGUI` | Score displays |
| **Attribute** | `starIcons : GameObject[]` | 3 star icon objects |
| **Property** | `IsAnyPanelActive : bool` | Either panel showing |
| **Method** | `ShowWinPanel()` | Shows score, stars, time left, plays SFX |
| **Method** | `ShowLosePanel()` | Closes all other panels, shows lose, plays SFX |
| **Method** | `RetryLevel()` | Reloads current scene |
| **Method** | `GoToNextLevel() / ExitLevel()` | Returns to SelectMap |

---

### Module 11 — Save Result

#### `ProgressManager` *(MonoBehaviour — Singleton)*

Fetches and caches player progression data from the backend.

| Type | Name | Description |
|------|------|-------------|
| **Property** | `HighestUnlockedMapId : int` | Cached from backend |
| **Property** | `HighestUnlockedLevelId : int` | Cached from backend |
| **Method** | `FetchProgress()` | Calls `ApiManager.GetPlayerProgress` |
| **Method** | `UpdateLocalProgress(mapId, levelId)` | Re-fetches from backend |

**Inner classes:** `ProgressResponse`, `ProgressData`.

---

### Module 12 — Leaderboard

#### `LeaderboardUI` *(MonoBehaviour)*

Displays global rankings with rank-specific prefabs (gold/silver/bronze/default).

| Type | Name | Description |
|------|------|-------------|
| **Attribute** | `entryContainer : Transform` | Scroll content parent |
| **Attribute** | `entryPrefabRank1/2/3/Default : GameObject` | Rank-specific prefabs |
| **Attribute** | `displayLimit : int` | Max entries (default 10) |
| **Method** | `OpenLeaderboard() / CloseLeaderboard()` | Panel toggle |
| **Method** | `FetchGlobalLeaderboard()` | Calls API, populates entries |
| **Method** | `PopulateLeaderboard(entries)` | Sorts by score, instantiates UI |
| **Method** | `GetPrefabForRank(rank) : GameObject` | Rank-to-prefab mapping |

#### `LeaderboardEntryUI` *(MonoBehaviour)*

Single leaderboard row display.

| Method | Description |
|--------|-------------|
| `Setup(rank, name, map, level, score)` | Populates rank, name, level, score text |

**Data classes:** `LeaderboardEntry` (username, total_score, total_stars, rank), `LeaderboardResponse` (status, message, data).

---

### Module 13 — Audio System

#### `AudioManager` *(MonoBehaviour — Singleton)*

Centralized audio manager. Persists across scenes. Auto-attaches click sounds to all buttons on scene load.

| Type | Name | Description |
|------|------|-------------|
| **Attribute** | `audioLibrary : AudioLibrary` | ScriptableObject audio database |
| **Attribute** | `bgmSource / sfxSource : AudioSource` | Audio source channels |
| **Attribute** | `isMuted : bool` | Global mute state |
| **Method** | `PlayBGM(musicID)` | Plays background music by ID |
| **Method** | `PlaySFX(soundID)` | Plays sound effect by ID |
| **Method** | `ToggleMute()` | Toggles mute, persists to PlayerPrefs |
| **Method** | `SetupButtonSounds()` | Auto-attaches click SFX to all scene buttons |
| **Method** | `IsMuted() : bool` | Returns mute state |

#### `PlaySoundOnClick` *(MonoBehaviour)*

Per-button SFX component (overrides `AudioManager.SetupButtonSounds` auto-attach).

| Type | Name | Description |
|------|------|-------------|
| **Attribute** | `soundID : string` | Sound ID (default "Click") |
| **Method** | `PlaySound()` | Calls `AudioManager.PlaySFX(soundID)` |

---

## 4. Gameplay Loop

The following describes one complete level cycle:

1. **Player enters level scene** → `LevelSessionManager` auto-initializes via `TaskManager.InitializeLevel()`
2. **Player approaches NPC** → `NPCInteraction.Interact()` starts the game loop
3. **NPC assigns tasks** via `InstructionDialogueData` → `TaskManager.AssignTask()`
4. **Timer starts** → `TimerManager` listens to `OnGameLoopStarted`
5. **Player explores** → collects elements (`CollectableItem`), avoids obstacles (`Obstacle`)
6. **Player opens Combiner** → `CombinerInteraction` opens `WorkspaceManager`
7. **Player crafts compound** → drag elements, draw bonds, validated by `CompoundValidator`
8. **Player submits compound** → returns to NPC, `SubmissionTaskData` auto-validates
9. **Level complete** → `TaskManager.CompleteLevel()` → `LevelSessionManager.ProcessLevelCompletion()`
10. **Score calculated** → `ScoreManager.CalculateResult()` → stars assigned
11. **Result saved** → `ApiManager.SaveLevelResult()` → backend updates progression
12. **Win panel shown** → `ResultUI.ShowWinPanel()`

If timer reaches 0 → `TimerManager.OnTimeUp` → `ResultUI.ShowLosePanel()`

---

## 5. Class Diagrams (Mermaid)

### Module 01 — Core System

```mermaid
classDiagram
    class Main {
        +Main Instance$
        +ApiManager ApiManager$
        -Awake()
        -Update()
    }
    class ApiManager {
        -string baseUrl
        +Login~T~(email, password, onSuccess) IEnumerator
        +Register~T~(username, email, password, onSuccess) IEnumerator
        +Logout~T~(onSuccess) IEnumerator
        +GetUser~T~(onSuccess) IEnumerator
        +GetPlayerProgress~T~(onSuccess) IEnumerator
        +GetPlayerMapData~T~(onSuccess) IEnumerator
        +SaveLevelResult~T~(mapId, levelId, score, stars, isCompleted, isFinalLevel, onSuccess) IEnumerator
        +GetMapLevelResults~T~(mapId, onSuccess) IEnumerator
        +GetGlobalLeaderboard~T~(limit, onSuccess) IEnumerator
    }
    class LevelSessionManager {
        +LevelSessionManager Instance$
        +int currentMapId
        +int currentLevelId
        +LevelData levelData
        -HandleLevelCompleted()
        -ProcessLevelCompletion() IEnumerator
    }
    class SceneManager {
        +Play()
        +NextScene(sceneName)
    }
    class UIManager {
        -GameObject authButtons
        -GameObject profileContainer
        -Update()
    }
    class PauseMenu {
        +PauseMenu Instance$
        -GameObject pausePanel
        -bool isPaused
        +bool IsPaused
        +TogglePause()
        -PauseGame()
        +ResumeGame()
        +RestartLevel()
        +ExitLevel()
    }
    Main --> ApiManager : has
    LevelSessionManager --> TaskManager : subscribes
    LevelSessionManager --> ScoreManager : uses
    LevelSessionManager --> ResultUI : shows
```

### Module 02 — Authentication

```mermaid
classDiagram
    class Login {
        -InputField emailField
        -InputField passwordField
        -TextMeshProUGUI errorText
        -GameObject panel
        +OnSubmit()
        -OnLoginResponse(response)
    }
    class Register {
        -InputField emailField
        -InputField usernameField
        -InputField passwordField
        -TextMeshProUGUI errorText
        +OnSubmit()
        -OnRegisterResponse(response)
        -ClosePanel()
    }
    class Account {
        -Text usernameObject
        -Text levelObject
        -OnEnable()
        -OnGetUserSuccess(response)
        +Logout()
        -OnLogoutResponse(response)
    }
    Login --> ApiManager : calls Login
    Register --> ApiManager : calls Register
    Account --> ApiManager : calls GetUser, Logout
```

### Module 03 — Progression

```mermaid
classDiagram
    class MapManager {
        -List~MapData~ maps
        -List~Button~ mapCards
        -int highestUnlockedMap
        -OnMapCardClicked(index)
        -OnGetProgressSuccess(response)
        -OnGetPlayerMapSuccess(response)
    }
    class LevelManager {
        -List~Button~ levelCards
        -List~LevelData~ levels
        -OnGetProgressSuccess(response)
        -OnGetLevelResultsSuccess(response)
    }
    MapManager --> ApiManager : fetches progress
    LevelManager --> ApiManager : fetches results
    MapManager --> MapData : references
    LevelManager --> LevelData : references
```

### Module 04 — Content Data

```mermaid
classDiagram
    class ElementData {
        +string elementName
        +string symbol
        +int valenceElectrons
        +Sprite icon
    }
    class CompoundData {
        +string compoundName
        +string formula
        +BondType bondType
        +List~ElementData~ elements
        +Sprite icon
        +List~ElementData~ centralElements
        +List~ElementData~ peripheralElements
    }
    class QuestionData {
        +string questionText
        +string hintText
        +List~string~ options
        +int correctOptionIndex
    }
    class MapData {
        +int mapId
        +string mapName
        +Sprite thumbnail
        +List~LevelData~ levels
        +string sceneName
    }
    class LevelData {
        +int levelId
        +bool unlockedByDefault
        +TaskData initialTask
        +int timeLimit
        +int penaltyAmount
        +int bonusAmount
    }
    class TaskData {
        +TaskType type
        +bool showTaskOnHUD
        +string hudDescription
        +DialogueData onSuccessDialogue
        +bool completesLevel
    }
    class ExplorationTaskData {
        +string targetInteractableID
        +string explorationHint
    }
    class CraftingTaskData {
        +CompoundData targetCompound
        +string workspaceHint
    }
    class QuestionTaskData {
        +QuestionData question
    }
    class SubmissionTaskData {
        +CompoundData targetCompound
    }
    class DialogueData {
        +List~DialogueEntry~ dialogueEntries
    }
    class InstructionDialogueData {
        +DialogueData nextDialogue
        +TaskData taskToAssign
        +DialogueData waitingDialogue
    }
    class NormalDialogueData {
        +DialogueData nextDialogue
    }
    class AudioData {
        +AudioClip clip
        +float volume
        +float pitch
        +bool loop
    }
    class AudioLibrary {
        -List~AudioMapping~ audioMappings
        -Dictionary~string_AudioData~ libraryDict
        +GetAudio(id) AudioData
    }

    TaskData <|-- ExplorationTaskData
    TaskData <|-- CraftingTaskData
    TaskData <|-- QuestionTaskData
    TaskData <|-- SubmissionTaskData
    DialogueData <|-- InstructionDialogueData
    DialogueData <|-- NormalDialogueData
    CompoundData --> ElementData : contains
    MapData --> LevelData : contains
    LevelData --> TaskData : initialTask
    CraftingTaskData --> CompoundData : targetCompound
    SubmissionTaskData --> CompoundData : targetCompound
    QuestionTaskData --> QuestionData : question
    InstructionDialogueData --> TaskData : assigns
    AudioLibrary --> AudioData : maps
```

### Module 05 — World Exploration

```mermaid
classDiagram
    class Interactable {
        <<abstract>>
        +bool RequiresActiveTask
        +Interact()*
    }
    class NPCInteraction {
        +LevelData levelData
        +string interactableID
        +DialogueData defaultDialogue
        +Interact()
        -HandleQuestionTask(task)
        -HandleSubmissionTask(task)
        -HandleExplorationTask(task)
    }
    class TaskInteractable {
        +string interactableID
        +Interact()
    }
    class CombinerInteraction {
        +string interactableID
        +Interact()
    }
    class PlayerMovement {
        +Rigidbody2D rb
        +int speed
        +InputAction playerControls
        +Animator animator
        -bool isFrozen
        +bool CanMove
        +SetFrozen(frozen)
        -UpdateAnimations()
    }
    class PlayerInteraction {
        +float interactionRange
        +LayerMask interactableLayer
        -FindNearestInteractable()
    }
    class CollectableItem {
        +ItemType itemType
        +ElementData elementData
        +string collectableID
        -Collect()
        -CheckExplorationTask()
        -ApplyTimeBonus()
    }
    class Obstacle {
        +float penaltyTime
        +float penaltyCooldown
        +bool useTrigger
        -TryApplyPenalty()
        -ApplyPenalty()
    }

    Interactable <|-- NPCInteraction
    Interactable <|-- TaskInteractable
    Interactable <|-- CombinerInteraction
    PlayerInteraction --> Interactable : detects
    NPCInteraction --> TaskManager : drives
    NPCInteraction --> DialogueManager : triggers
    CollectableItem --> InventoryManager : adds to
    Obstacle --> TimerManager : deducts
```

### Module 06-07 — Dialogue, Tasks & Workspace

```mermaid
classDiagram
    class TaskManager {
        +TaskManager Instance$
        +TaskState CurrentState
        +LevelData CurrentLevelData
        +TaskData CurrentTask
        +bool IsGameLoopStarted
        +InitializeLevel(level)
        +AssignTask(task)
        +StartGameLoop()
        +CompleteTask()
        +CompleteLevel()
        +ResetTask()
    }
    class DialogueManager {
        +DialogueManager Instance$
        +GameObject dialoguePanel
        +float typingSpeed
        +StartDialogue(dialogue)
        +DisplayNextSentence()
        -TypeSentence(sentence)
        -EndDialogue()
    }
    class WorkspaceManager {
        +WorkspaceManager Instance$
        +List~CompoundData~ allCompoundsDatabase
        -List~CombinerNode~ nodes
        -List~BondConnector~ bonds
        +bool IsWorkspaceActive
        +OpenWorkspace()
        +CloseWorkspace()
        +OnDrop(eventData)
        +OnNodeRightClick(node)
        +OnNodeLeftClick(node)
        +CheckValidation()
        -CraftCompound() CompoundData
        -ValidateWithTask(crafted)
        +ToggleValenceHint()
        +ClearWorkspace()
    }
    class InventoryManager {
        +InventoryManager Instance$
        +List~InventorySlot~ slots
        +AddItem(ElementData) bool
        +AddItem(CompoundData) bool
        +HasItem(CompoundData) bool
        +RemoveItem(CompoundData)
    }
    class DraggableItem {
        +Image image
        +ElementData elementData
        +CompoundData compoundData
        +Setup(ElementData)
        +Setup(CompoundData)
    }
    class CombinerNode {
        +ElementData elementData
        +Setup(data)
        +OnPointerDown(eventData)
        +SetStabilityHighlight(isStable)
    }
    class BondConnector {
        +bool IsDrawing
        +int BondLevel
        +CombinerNode StartNode
        +CombinerNode EndNode
        +StartDrawing(node)
        +FinishDrawing(node)
        +IncrementBondLevel()
    }
    class QuizUI {
        +QuizUI Instance$
        +bool IsQuizActive
        +ShowQuiz(question)
        -SubmitAnswer(index)
        -ToggleHint()
    }

    WorkspaceManager --> CombinerNode : manages
    WorkspaceManager --> BondConnector : manages
    WorkspaceManager --> CompoundValidator : validates
    WorkspaceManager --> InventoryManager : returns items
    InventoryManager --> DraggableItem : spawns
    DialogueManager --> TaskManager : assigns tasks
    TaskManager --> DialogueManager : triggers dialogues
    QuizUI --> TaskManager : completes tasks
```

### Module 08-09 — Validation, Timer & Score

```mermaid
classDiagram
    class CompoundValidator {
        +CompoundValidator Instance$
        +Validate(nodes, bonds, target) ValidationResult
        -GetSharedElectrons(node, bonds) int
        -CheckCentrality(nodes, bonds, target) bool
    }
    class ValidationResult {
        <<struct>>
        +bool IsCorrect
        +bool IsStable
        +string Message
        +List~CombinerNode~ UnstableNodes
    }
    class TimerManager {
        +TimerManager Instance$
        +float RemainingTime
        +float MaxTime
        +bool IsRunning
        +bool IsPaused
        +StartTimer(duration)
        +PauseTimer()
        +ResumeTimer()
        +StopTimer()
        +AddTime(seconds)
        +DeductTime(seconds)
    }
    class ScoreManager {
        +ScoreManager Instance$
        +int BonusPoints
        +int FinalScore
        +int Stars
        +int bonusMultiplier
        +AddBonusPoint(points)
        +CalculateResult()
        +ResetScore()
    }
    class HUDManager {
        +HUDManager Instance$
        -GameObject hudPanel
        -TextMeshProUGUI timerText
        +SetActionHint(text)
        -UpdateTimerDisplay()
        -UpdateBonusDisplay()
    }

    CompoundValidator --> ValidationResult : returns
    HUDManager --> TimerManager : reads time
    HUDManager --> ScoreManager : reads bonus
    HUDManager --> TaskManager : reads state
    TimerManager --> TaskManager : subscribes
    TimerManager --> DialogueManager : pause/resume
```

### Module 10-13 — Results, Progress, Leaderboard & Audio

```mermaid
classDiagram
    class ResultUI {
        +ResultUI Instance$
        -GameObject winPanel
        -GameObject losePanel
        +bool IsAnyPanelActive
        +ShowWinPanel()
        +ShowLosePanel()
        +RetryLevel()
        +GoToNextLevel()
        +ExitLevel()
    }
    class ProgressManager {
        +ProgressManager Instance$
        +int HighestUnlockedMapId
        +int HighestUnlockedLevelId
        +FetchProgress()
        +UpdateLocalProgress(mapId, levelId)
    }
    class LeaderboardUI {
        -Transform entryContainer
        -int displayLimit
        +OpenLeaderboard()
        +CloseLeaderboard()
        +FetchGlobalLeaderboard()
        -PopulateLeaderboard(entries)
    }
    class LeaderboardEntryUI {
        +Setup(rank, name, map, level, score)
    }
    class AudioManager {
        +AudioManager Instance$
        -AudioLibrary audioLibrary
        -AudioSource bgmSource
        -AudioSource sfxSource
        -bool isMuted
        +PlayBGM(musicID)
        +PlaySFX(soundID)
        +ToggleMute()
        +SetupButtonSounds()
        +IsMuted() bool
    }
    class PlaySoundOnClick {
        -string soundID
        -PlaySound()
    }

    ResultUI --> TimerManager : subscribes OnTimeUp
    ResultUI --> ScoreManager : reads results
    ProgressManager --> ApiManager : fetches
    LeaderboardUI --> ApiManager : fetches
    LeaderboardUI --> LeaderboardEntryUI : instantiates
    AudioManager --> AudioLibrary : uses
    PlaySoundOnClick --> AudioManager : calls PlaySFX
```

