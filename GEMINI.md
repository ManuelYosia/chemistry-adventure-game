# Gemini AI - Project Context

## Project Overview
The **Chemistry Adventure Game** is a 2D educational game teaching chemical bonding. The game uses a **Client-Server model** and integrates exploration with drag-and-drop chemistry puzzles, timer-based challenges, and leaderboards.

## Tech Stack
*   **Engine**: Unity 2022.3 LTS+ (URP)
*   **Language**: C#
*   **Input**: Unity Input System Package
*   **Backend Interface**: Custom PHP backend via REST APIs (MySQL).

## Core Principle
> **Complete ONE fully working level first (e.g., School level) end-to-end, then reuse that implementation structure for Forest and City.**
> "Fifteen broken levels are not more impressive than one working level."

## Module Architecture & Target Scripts
The project is structured into cohesive modules. When generating code, follow this exact structure:
1.  **Core System**: `Main.cs`, `GameManager.cs`, `ApiManager.cs`, `SceneManager.cs` (Plus incoming: `SessionManager.cs`, `LevelSessionManager.cs`). Handle global state and API access.
2.  **Authentication**: `Login.cs`, `Register.cs`, `Account.cs`. Handle user accounts and tokens.
3.  **Progression**: `MapManager.cs`, `LevelManager.cs`. Unlock levels mapped to backend data.
4.  **Content Data**: Code-free data via `ScriptableObjects` (`ElementData`, `CompoundData`, `QuestionData`, `MapData`, `LevelData`).
5.  **World Exploration**: `PlayerMovement.cs`, `Interactable.cs` (Plus incoming: `NPCInteraction.cs`, `CollectableItem.cs`, `Obstacle.cs`).
6.  **Dialogue & Tasks**: Guided objectives (`DialogueManager.cs`, `TaskManager.cs`).
7.  **Chemistry Workspace**: Drag-and-drop mechanics (`DraggableItem.cs`, `DropableArea.cs`, `DropableSlot.cs`, `WorkspaceManager.cs`, `BondConnector.cs`).
8.  **Compound Validation**: Rule-based checking of assembled elements (`CompoundValidator.cs`).
9.  **Timer & Score**: Performance measurement (`TimerManager.cs`, `ScoreManager.cs`, `HUDManager.cs`). Default 5m time, +1m/1pt bonus, -20s penalty.
10. **Results & Saving**: `ResultUI.cs`, `PopupManager.cs`. Push completions to backend (`/level-result/save`).
11. **Leaderboard**: `LeaderboardUI.cs` pulling global/level rankings.

## Development Priorities
1.  **Critical First**: Authentication/Progression stability, and establishing ONE complete gameplay loop (Workspace -> Validation -> Timer/Score -> Save Result).
2.  **Secondary Post-Loop**: Leaderboard, Obstacle/Dialogue polish, and replicating the base map logic to City/Forest.

## Development Guidelines for AI Assistant
1.  **ScriptableObjects over Code**: Rely completely on ScriptableObject configurations for element logic, formulas, and level tasks.
2.  **Single Responsibility Principle**: Follow the module isolation listed above. Create specific modular scripts (e.g., `CompoundValidator.cs`) rather than bloating `GameManager.cs`.
3.  **API Integration**: Route all backend operations through `ApiManager.cs` using generic coroutines & token authentication.
4.  **Actionable Implementations**: Focus explicitly on creating or editing the scripts outlined in the implementation plan roadmap to systematically advance the project's state.

## Key Documentation Files
*   `unity-implementation-plan.md`: The complete roadmap mapping the current condition to the final target state.
*   `README.md`: Central documentation for client architecture.
*   `Backend.md`: Breakdown of PHP backend routes.
