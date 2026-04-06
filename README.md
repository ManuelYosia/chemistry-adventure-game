# Chemistry Adventure Game (Unity Client)

Welcome to the interactive Unity client repository for the **Chemistry Adventure Game**. This project is an engaging 2D educational game designed to teach chemistry concepts through exploration, puzzle-solving, and elemental combinations.

## 🏗️ Project Architecture

The game follows a **Client-Server model** to ensure progress persistence and competitive features.

*   **Unity Client (This Repo):** Built with Unity 2D, Universal Render Pipeline (URP), and the new Input System. It handles gameplay, UI, and local interactions.
*   **PHP Backend:** A custom REST API that manages user accounts, tracks high scores, and persists map/level progression.

---

## 🛠️ Detailed Walkthrough & Script Analysis

The project is organized into modular systems. Below is a breakdown of every script currently implemented.

### 1. Core & API Infrastructure
*   **`Main.cs`**: A persistent Singleton that serves as the service locator for `ApiManager` and `GameManager`. It ensures global systems are accessible from any scene.
*   **`ApiManager.cs`**: The heart of backend communication.
    *   **Methods:** `Login<T>`, `Register<T>`, `GetUser<T>`, `GetPlayerProgress<T>`, and `GetPlayerMapData<T>`.
    *   **Features:** Uses generic coroutines to deserialize JSON responses and handles Bearer Token authentication via `PlayerPrefs`.

### 2. Authentication & Account
*   **`Login.cs` & `Register.cs`**: Handle UI-to-API mapping for user sessions. They manage form inputs, trigger API calls, and store authentication tokens locally.
*   **`Account.cs`**: Fetches and displays the player's profile (username and current level progress) on the home screen.

### 3. Scene & Progression Management
*   **`SceneManager.cs`**: Controls transitions between scenes (Home, Map Selection, and individual Levels).
*   **`MapManager.cs`**: Powers the world map. It fetches player progress to dynamically unlock regions (Forest, School, City) and updates "Star Counters" based on backend data.
*   **`LevelManager.cs`**: Manages level cards within a map, unlocking buttons as the player completes previous levels.
*   **`UIManager.cs`**: A utility script that toggles between "Sign In" and "Profile" views on the main menu based on the user's login state.

### 4. Gameplay Mechanics (Drag & Drop)
*   **`DraggableItem.cs`**: Implements Unity's `IDragHandler` interface to allow elements to be moved.
*   **`DropableSlot.cs`**: A simple container that "claims" a dragged item.
*   **`DropableArea.cs`**: A validated drop zone that uses `RectTransformUtility` to check if an item was dropped within its geometric bounds before accepting it.

### 5. Movement & Interaction
*   **`PlayerMovement.cs`**: 2D physics-based movement using the new Input System. Reads WASD/Arrow input and applies velocity to a `Rigidbody2D`.
*   **`Interactable.cs`**: An abstract base class for world objects (NPCs, Puzzles) that players can trigger.

### 6. Data Models (ScriptableObjects)
The game uses `ScriptableObjects` to make content creation code-free:
*   **`ElementData`**: Atomic data (ID, name, symbol, valence electrons).
*   **`CompoundData`**: Defines chemical formulas and their component elements.
*   **`QuestionData`**: Stores puzzle prompts, hints, and correct answers.
*   **`LevelData` / `MapData`**: Organizational containers for grouping levels and maps.

---

## 🔌 API Integration Flow

1.  **Auth:** `POST /login` → Store Token.
2.  **Sync:** `GET /progress` → Get `highest_unlocked_map` & `highest_unlocked_level`.
3.  **UI:** `GET /level-result/map-stars` → Populate star counters in the Map UI.
4.  **Action:** Players drag elements (`DraggableItem`) into slots (`DropableSlot`) to solve puzzles defined in `QuestionData`.

---

## ⚙️ Setup & Requirements
*   **Unity Version**: Compatible with latest 2022.3 LTS+.
*   **Render Pipeline**: Universal Render Pipeline (URP).
*   **Input System**: Unity Input System Package.
*   **Backend Requirement**: Ensure the [PHP Backend Server](https://github.com/ManuelYosia/chemistry-adventure-game-server) is running and the `baseUrl` in `ApiManager.cs` is correctly configured.
