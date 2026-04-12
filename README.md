# Chemistry Adventure Game (Unity Client)

![Chemistry Adventure](https://img.shields.io/badge/Unity-2022.3%20LTS-black?logo=unity&logoColor=white)
![Platform](https://img.shields.io/badge/Platform-Windows%20%7C%20Web-blue)
![Education](https://img.shields.io/badge/Education-Chemistry-green)

The **Chemistry Adventure Game** is a 2D educational experience designed to help high school students master chemical bonding concepts. By blending platformer exploration with interactive puzzle mechanics, the game transforms complex molecular science into an engaging, gamified journey.

---

## 🌟 Project Overview

The player takes on the role of a student exploring various environments (School, Forest, City). To progress, they must interact with characters like the Professor, navigate obstacles, and solve chemical bonding challenges. The game is backed by a robust PHP/MySQL infrastructure to track learning progress, scores, and global leaderboards.

### Key Features
- **Integrated Learning Loop**: Exploration → Dialogue → Item Collection → Chemical Assembly → Validation.
- **Dynamic Chemistry Workspace**: A node-based drag-and-drop system for building compounds with single, double, and triple bonds.
- **Progression System**: Unlockable maps and levels based on performance (stars/scores).
- **Time-Pressured Puzzles**: Challenges featuring bonuses for speed and penalties for scientific errors.
- **Global Leaderboards**: Performance tracking across all maps and individual levels.

---

## 🛠️ Technology Stack

*   **Engine**: Unity 2022.3 LTS+ (Universal Render Pipeline)
*   **Language**: C#
*   **Input System**: Unity Input System Package (WASD/Arrows/Mouse)
*   **Backend**: PHP REST API (Custom)
*   **Database**: MySQL
*   **Data Management**: Unity ScriptableObjects for content-heavy data (Elements, Compounds, Questions).

---

## 🏗️ System Architecture

The project is strictly modularized into 12 distinct systems to ensure scalability and ease of updates.

### 1. Core Systems
- **Core (`Main.cs`, `GameManager.cs`)**: Global state, singleton management, and scene flow.
- **API Infrastructure (`ApiManager.cs`)**: Token-based JSON communication with the PHP backend.
- **Authentication (`Login.cs`, `Register.cs`)**: Secure user session management.

### 2. Gameplay & Progression
- **Progression (`MapManager.cs`, `LevelManager.cs`)**: Logic for unlocking maps/levels and fetching star data.
- **World Exploration**: Localized player movement (`PlayerMovement.cs`) and environment triggers (`Interactable.cs`).
- **Dialogue & Tasks**: Guided story objectives and chemistry prompts (`DialogueManager.cs`, `TaskManager.cs`).

### 3. Chemistry Workspace
- **Combiner Logic**: Drag-and-drop atom assembly (`DraggableItem.cs`, `WorkspaceManager.cs`).
- **Bond System**: Visual and logical connection of atoms with multiple bond types (`BondConnector.cs`).
- **Validator (`CompoundValidator.cs`)**: Rule-based engine that checks atom count, element types, and bond stability against `QuestionData`.

### 4. Performance & Results
- **Timer & Score (`TimerManager.cs`, `ScoreManager.cs`)**: Performance-based reward system with real-time UI updates.
- **Result Integration**: End-of-level flow (`ResultUI.cs`) and persistent saving to the backend (`/level-result/save`).
- **Leaderboards (`LeaderboardUI.cs`)**: Global and level-specific rankings.

---

## 🔌 API Integration

The game communicates with the backend via a RESTful API:
1.  **Auth**: `POST /login` → Stores Bearer Token for all subsequent requests.
2.  **Sync**: `GET /progress` → Fetches the player's last completed stage.
3.  **Perform**: `POST /level-result/save` → Submits stars, score, and completion time.
4.  **Compete**: `GET /leaderboard` → Retrieves ranking data.

---

## ⚙️ Setup & Installation

1.  **Clone the Repository**: `git clone [repository-url]`
2.  **Open in Unity**: Use Unity Hub to open the project with **Unity 2022.3 LTS+**.
3.  **Backend Configuration**: 
    - Ensure the [Backend API](https://github.com/ManuelYosia/chemistry-adventure-game-server) is running.
    - Update `baseUrl` in `ApiManager.cs` to match your server endpoint (e.g., `http://localhost/api`).
4.  **Play**: Open the `Home` scene and click Play.

---

## 📜 Development Guidelines
- **ScriptableObjects First**: All chemistry rules and level data must be defined as assets, not hardcoded.
- **Single Responsibility**: Keep systems isolated within their specific modules.
- **API via Coroutines**: All network calls must go through `ApiManager.cs`.

---
*Built as a Final Project for Educational Technology development.*
