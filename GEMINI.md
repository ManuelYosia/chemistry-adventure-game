# Gemini AI - Project Context

## Project Overview
The **Chemistry Adventure Game** is a 2D educational game teaching chemical bonding. It uses a **Client-Server architecture** (Unity 2022.3 LTS+ URP Client -> PHP REST API -> MySQL Database).
The game integrates world exploration, drag-and-drop chemistry puzzle mechanics, timer-based challenges, scoring, and leaderboards.

## Tech Stack
*   **Engine**: Unity 2022.3 LTS+ (URP)
*   **Language**: C#
*   **Input**: Unity Input System Package
*   **Backend Interface**: Custom PHP backend via REST APIs (MySQL).
*   **Data Structure**: Unity ScriptableObjects for all core content (Elements, Compounds, Questions, Maps, Levels).

## Core Principle
> **Complete ONE fully working level first (e.g., School level) end-to-end, then reuse that implementation structure for Forest and City.**
> "Fifteen broken levels are not more impressive than one working level."

## Module Architecture & Target Scripts
The project is strictly structured into 12 distinct modules. Ensure code modifications respect this separation of concerns:
1.  **Core System**: `Main.cs` (Singleton), `GameManager.cs` (State), `ApiManager.cs` (Global API Client), `SceneManager.cs`, `SessionManager.cs`, `LevelSessionManager.cs`.
2.  **Authentication**: `Login.cs`, `Register.cs`, `Account.cs`. Handles tokens (`GET /user`, `POST /login`, `POST /register`).
3.  **Progression**: `MapManager.cs`, `LevelManager.cs`. Map/level unlocks based on backend progress (`GET /progress`, `GET /level-result/map-stars`).
4.  **Content Data**: Code-free data via `ScriptableObjects` (`ElementData`, `CompoundData`, `QuestionData`, `MapData`, `LevelData`).
5.  **World Exploration**: `PlayerMovement.cs`, `Interactable.cs`, `NPCInteraction.cs`, `CollectableItem.cs`, `Obstacle.cs`.
6.  **Dialogue & Tasks**: `DialogueManager.cs`, `TaskManager.cs`. Guides the player's current objective.
7.  **Chemistry Workspace**: `DraggableItem.cs`, `DropableArea.cs`, `DropableSlot.cs`, `WorkspaceManager.cs`, `BondConnector.cs`. Drag-and-drop atom assembly with bond lines.
8.  **Compound Validation**: `CompoundValidator.cs`. Rule-based checking of used elements, atom count, and created bonds against `QuestionData` and `CompoundData`.
9.  **Timer & Score**: `TimerManager.cs`, `ScoreManager.cs`, `HUDManager.cs`. Measures performance. Base time limit 5 minutes, correct puzzle actions +1min/+1pt, wrong compound -20s penalty.
10. **Results System**: `ResultUI.cs`, `PopupManager.cs`. End-of-level flow showing score/stars and success/fail state.
11. **Save Result**: `LevelSessionManager.cs`, `ProgressManager.cs`. Pushes stats to backend (`POST /level-result/save`).
12. **Leaderboard**: `LeaderboardUI.cs`. Global and level ranking leaderboards from backend data.

## Development Priorities
1.  **Critical First Phase**: Authentication, map progression UI, and establishing **ONE complete gameplay loop** (World Exploration -> Professor Dialogue -> Workspace Item Collection & Bonding -> Compound Validation -> Timer/Score -> Save Result to Backend).
2.  **Secondary Post-Loop**: Leaderboard integration, Obstacles, Dialogue polish, and replicating the base logic to City/Forest environments.

## Development Guidelines for AI Assistant
1.  **ScriptableObjects First**: Rely completely on ScriptableObject configurations for game variables (element properties, formulas, level tasks). Do NOT hardcode chemistry rules in C# classes.
2.  **Single Responsibility Principle**: Adhere strictly to the module list above. Create specific feature scripts (e.g., `CompoundValidator.cs`) rather than bloating `GameManager.cs`.
3.  **API Integration via Coroutines**: Route all database/backend tasks through `ApiManager.cs` utilizing generic coroutines and token authentication.
4.  **Actionable & Incremental Code**: When building features, focus on completing the specific scripts related to the active module loop instead of making untested sweeping changes across multiple systems.

## Backend API Reference
All endpoints return a standardized JSON: `{"status": "success", "data": {...}, "message": "..."}`.
Routes marked with *(Auth)* require a Bearer Token Header: `Authorization: Bearer <token>`.

### 1. Authentication (Public)
- **`POST /register`**: `{"username", "email", "password"}`
- **`POST /login`**: `{"email", "password"}` → returns `token` and `user_id`.

### 2. User & Progress
- **`GET /user`** *(Auth)*: Returns profile, `highest_unlocked_map`, `highest_unlocked_level`, `total_score`, and `total_stars`.
- **`GET /progress`** *(Auth)*: Returns `highest_unlocked_map_id` and `highest_unlocked_level_id`.
- **`POST /progress/update`** *(Auth)*: `{"highest_unlocked_map_id", "highest_unlocked_level_id"}`.

### 3. Level Results
- **`POST /level-result/save`** *(Auth)*: `{"map_id", "level_id", "score", "stars", "is_completed"}`. Backend auto-updates global progression.
- **`GET /user/results`** *(Auth)*: User's full level performance history.
- **`GET /level-result/map-stars`** *(Auth)*: Total stars earned per map (e.g., `[{"map_id": 1, "total_stars": 12}, ...]`).
- **`GET /level-result/map`** *(Auth)*: `{"map_id"}`. Details for all levels within a specific map.

### 4. Leaderboards
- **`GET /leaderboard/global`**: `{"limit"}` (optional). Rankings by total score.
- **`GET /leaderboard/level`**: `{"map_id", "level_id", "limit"}`. Rankings for a specific level.

## Key Documentation Files
*   `README.md`: Project overview (Ignore it).
