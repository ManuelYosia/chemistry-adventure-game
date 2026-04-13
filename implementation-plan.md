# Chemistry Adventure Game - Implementation Plan

  

## 1. Introduction

  

This document explains the implementation plan for the **Chemistry Adventure Game** final project.

  

The project is a **Unity 2D educational adventure game** integrated with a **PHP backend API** and **MySQL database**.  

Its purpose is to help high school students understand **chemical bonding concepts** through a more interactive learning experience.

  

The game combines:

  

- exploration

- drag-and-drop chemistry puzzles

- level progression

- timer-based challenge

- score and leaderboard system

  

This implementation plan is based on the **actual current project condition**, not a fantasy version of it.

  

---

  

## 2. Project Goal

  

### 2.1 Main Goal

To build a **fully playable and integrated educational chemistry game** that can be demonstrated as a final project.

  

### 2.2 Specific Goals

The implementation must ensure that:

  

1. users can register and log in

2. player progress can be saved and loaded

3. maps and levels can be unlocked progressively

4. players can interact with the game world

5. players can collect chemistry elements

6. players can build compounds using a workspace

7. the system can validate the answer correctly

8. score and stars are calculated properly

9. level results are saved to backend

10. leaderboard data can be displayed

  

---

  

## 3. System Scope

  

### 3.1 Included Scope

The implementation includes:

  

- login and register system

- player profile display

- map selection

- level selection

- player movement

- NPC interaction

- collectable chemistry elements

- drag-and-drop chemistry puzzle

- timer and scoring system

- compound validation

- level result saving

- leaderboard display

  

### 3.2 Excluded Scope

The implementation does not include:

  

- advanced chemistry simulation

- realistic molecule physics

- multiplayer mode

- AI-generated levels

- adaptive difficulty system

  

The chemistry system is implemented as a **simple educational rule-based puzzle**, not a scientific simulator.

  

---

  

## 4. Current Project Condition

  

### 4.1 Current Existing Features

  

Based on the current Unity project and backend setup, the following systems already exist in some form:

  

#### Existing Unity Features

- Home scene

- Login UI

- Register UI

- Profile/account UI

- Select map interface

- Select level interface

- Map progression display

- Player movement

- Base interaction system

- Drag and drop foundation

- ScriptableObject data structure

- Scene navigation

  

#### Existing Backend Features

- Register endpoint

- Login endpoint

- Get user endpoint

- Get progress endpoint

- Get map stars endpoint

- Save level result endpoint

- Leaderboard endpoint

  

### 4.2 Current Weakness / Gaps

The current system is not yet complete because several gameplay systems are still missing or incomplete:

  

- full gameplay loop per level

- professor / dialogue task flow

- timer system

- scoring system

- workspace orchestration

- chemistry answer validation

- result popup flow

- save result from actual gameplay

- leaderboard UI presentation

- complete implementation for all maps and levels

  

---

  

## 5. System Architecture

  

### 5.1 High-Level Architecture

  

```

Unity Client

    |

    | HTTP Request / JSON

    v

PHP Backend API

    |

    v

MySQL Database

```

  

### 5.2 Responsibility by Layer

  

**Unity Client** — Responsible for:

- scene flow

- UI

- player interaction

- gameplay logic

- chemistry puzzle interaction

- timer and score calculation

  

**PHP Backend** — Responsible for:

- authentication

- token validation

- progress persistence

- leaderboard data

- level result persistence

  

**MySQL Database** — Responsible for storing:

- users

- player progress

- stars

- score

- level results

- leaderboard data

  

---

  

## 6. Unity Implementation Architecture

  

To make implementation cleaner and easier to maintain, the Unity system should be completed using the following module structure.

  

---

  

## 7. Module 1 — Core System

  

### 7.1 Objective

Handle global system access, startup flow, scene persistence, and API communication.

  

### 7.2 Main Responsibilities

- initialize persistent managers

- provide global API access

- manage shared game state

- manage session and scene transitions

  

### 7.3 Related Scripts

- `Main.cs`

- `GameManager.cs`

- `ApiManager.cs`

- `SceneManager.cs`

  

### 7.4 Recommended Additions

- `SessionManager.cs`

- `LevelSessionManager.cs`

  

### 7.5 Implementation Tasks

- stabilize Main singleton

- ensure ApiManager is globally accessible

- ensure GameManager survives scene changes safely

- move session logic out of scattered scripts into one place

- define current active map and level state

  

### 7.6 Expected Output

A stable global system where:

- login data persists

- scenes can change safely

- API can be accessed from any gameplay module

  

---

  

## 8. Module 2 — Authentication System

  

### 8.1 Objective

Allow users to create accounts, log in, and access the game securely.

  

### 8.2 Main Responsibilities

- register user

- login user

- save token locally

- load account data

- support logout

  

### 8.3 Related Scripts

- `Login.cs`

- `Register.cs`

- `Account.cs`

- `ApiManager.cs`

  

### 8.4 Backend Endpoints

- `POST /register`

- `POST /login`

- `GET /user`

  

### 8.5 Implementation Tasks

  

**Register**

- validate form input

- send registration request

- handle error/success response

- clear input after success

  

**Login**

- validate email and password

- send login request

- save token and user data to local storage

- update UI after login

  

**Session**

- auto-check token on startup

- auto-fetch user profile if logged in

- support logout and session clearing

  

### 8.6 Expected Output

A complete authentication flow where:

- users can register

- users can log in

- account data is loaded automatically after login

  

---

  

## 9. Module 3 — Progression System

  

### 9.1 Objective

Control player progression through maps and levels.

  

### 9.2 Main Responsibilities

- determine unlocked maps

- determine unlocked levels

- show map stars

- show player level progress

  

### 9.3 Related Scripts

- `MapManager.cs`

- `LevelManager.cs`

- `Account.cs`

- `ApiManager.cs`

  

### 9.4 Backend Endpoints

- `GET /progress`

- `GET /level-result/map-stars`

- `GET /user`

  

### 9.5 Implementation Tasks

  

**Map Progress**

- fetch highest unlocked map

- unlock corresponding map cards

- disable locked maps

- fetch stars for each unlocked map

  

**Level Progress**

- fetch highest unlocked level

- unlock corresponding level buttons

- disable locked levels

  

**Performance Fix**

- move API call in LevelManager from `Update()` to `Start()` or `OnEnable()`

  

### 9.6 Expected Output

A working progression system where:

- only unlocked maps can be opened

- only unlocked levels can be played

- stars are shown correctly

  

---

  

## 10. Module 4 — Game Content Data System

  

### 10.1 Objective

Provide reusable and scalable chemistry level content.

  

### 10.2 Main Responsibilities

- define map data

- define level data

- define chemistry elements

- define compounds

- define questions

  

### 10.3 Related Scripts / Assets

- `MapData`

- `LevelData`

- `ElementData`

- `CompoundData`

- `QuestionData`

  

### 10.4 Data Approach (To Be Confirm)

This section need to be detailed. All content should be stored using **ScriptableObjects**.

  

This is used because it:

- keeps data separate from code

- is easy to manage in Inspector

- is scalable for multiple levels

- is easier to document academically

  

### 10.5 Implementation Tasks

  

**Element Data**

- define all usable chemistry elements

- add symbol, name, icon, and optional metadata

  

**Compound Data**

- define compound name

- define formula

- define bond type

- define required element composition

  

**Question Data**

- define question text

- define hint

- assign target compound

- assign available elements

  

**Level Linking**

- connect each level scene to the appropriate question and compound

  

### 10.6 Expected Output

A reusable content system where:

- each level loads different chemistry content

- level content can be changed without rewriting code

  

---

  

## 11. Module 5 — World Exploration System

  

### 11.1 Objective

Create the playable world interaction before entering the chemistry workspace.

  

### 11.2 Main Responsibilities

- player movement

- interaction with professor/NPC

- collect chemistry items

- handle obstacles

  

### 11.3 Related Scripts

- `PlayerMovement.cs`

- `Interactable.cs`

  

### 11.4 Recommended New Scripts

- `NPCInteraction.cs`

- `CollectableItem.cs`

- `Obstacle.cs`

  

### 11.5 Implementation Tasks

  

**Player Movement**

- verify 2D movement works correctly

- ensure animation and facing direction are correct

- ensure movement is disabled during popup/dialogue if needed

  

**NPC Interaction**

- allow player to interact with professor

- show task dialogue

- start level objective after interaction

  

**Collectable Elements**

- place chemistry items in scene

- allow player to collect them

- update collected element state

  

**Obstacles**

- add simple hazards or blockers

- define penalty behavior if player hits them

  

### 11.6 Expected Output

A playable level where:

- the player can move

- interact with the professor

- collect chemistry-related items

- navigate through a small environment

  

---

  

## 12. Module 6 — Dialogue & Task System

  

### 12.1 Objective

Deliver learning objectives and gameplay instructions through in-game interaction.

  

### 12.2 Main Responsibilities

- display task explanation

- provide chemistry challenge context

- guide player objective

  

### 12.3 Recommended New Scripts

- `DialogueManager.cs`

- `DialogueUI.cs`

- `TaskManager.cs`

  

### 12.4 Implementation Tasks

- create professor dialogue popup

- show chemistry task after interaction

- display target compound objective

- show hint or article clue if needed

  

### 12.5 Expected Output

A guided player experience where:

- the player knows what compound to build

- the game provides enough instruction without outside explanation

  

---

  

## 13. Module 7 — Chemistry Workspace System

  

### 13.1 Objective

Allow the player to build chemical compounds using drag-and-drop interaction.

  

### 13.2 Main Responsibilities

- place elements into slots

- create workspace layout

- manage element placement

- support bond creation

  

### 13.3 Related Scripts

- `DraggableItem.cs`

- `DropableArea.cs`

- `DropableSlot.cs`

  

### 13.4 Recommended New Scripts

- `WorkspaceManager.cs`

- `BondConnector.cs`

  

### 13.5 Implementation Tasks

  

**Drag and Drop**

- ensure element items can be dragged correctly

- ensure items can only be dropped into valid slots

- prevent duplicate invalid placements

  

**Workspace State**

- track placed elements

- track empty and filled slots

- support workspace reset

  

**Bond Logic**

- allow player to connect atoms

- support: single bond, double bond, triple bond

  

### 13.6 Expected Output

A functional chemistry workspace where:

- the player can build a compound visually

- the system can read what the player constructed

  

---

  

## 14. Module 8 — Compound Validation System

  

### 14.1 Objective

Check whether the player assembled the correct compound.

  

### 14.2 Main Responsibilities

- validate used elements

- validate atom count

- validate bond type

- validate final structure

  

### 14.3 Recommended New Scripts

- `CompoundValidator.cs`

  

### 14.4 Validation Rules

The system must check:

- correct elements are used

- correct number of each element is used

- correct bond type is used

- final structure matches the level target

  

### 14.5 Implementation Tasks

- compare placed elements with QuestionData

- compare atom count with CompoundData

- compare bond order and structure

- return correct or incorrect result

  

### 14.6 Expected Output

A rule-based chemistry checking system where:

- correct compounds pass

- incorrect compounds fail consistently

  

---

  

## 15. Module 9 — Timer & Score System

  

### 15.1 Objective

Measure player performance during each chemistry challenge.

  

### 15.2 Main Responsibilities

- countdown timer

- time bonus

- wrong answer penalty

- score calculation

- star calculation

  

### 15.3 Recommended New Scripts

- `TimerManager.cs`

- `ScoreManager.cs`

- `HUDManager.cs`

  

### 15.4 Game Rules

According to the project design:

- default task time = **5 minutes**

- article puzzle bonus = **+1 minute**

- article puzzle bonus = **+1 point**

- wrong compound penalty = **-20 seconds**

- score is based on remaining and earned time

  

### 15.5 Implementation Tasks

  

**Timer**

- start timer after task accepted

- count down continuously

- stop timer on success or failure

- support time bonus

  

**Score**

- calculate score using: remaining time, bonus points, penalties, completion result

  

**Stars**

- define score thresholds for: 3 stars, 2 stars, 1 star, fail

  

### 15.6 Expected Output

A measurable performance system where:

- the player is pressured by time

- performance can be ranked and rewarded

  

---

  

## 16. Module 10 — Result System

  

### 16.1 Objective

Show the outcome of the player's performance after finishing a level.

  

### 16.2 Main Responsibilities

- show success/fail state

- show score

- show stars

- show next action options

  

### 16.3 Recommended New Scripts

- `ResultUI.cs`

- `PopupManager.cs`

  

### 16.4 Implementation Tasks

- show correct answer popup

- show wrong answer feedback

- show fail popup when time runs out

- show result summary after completion

  

### 16.5 Expected Output

A complete end-of-level flow where:

- the player clearly sees the result of the challenge

  

---

  

## 17. Module 11 — Save Result Integration

  

### 17.1 Objective

Persist player performance and progression to backend.

  

### 17.2 Main Responsibilities

- save level completion

- save score

- save stars

- update progression

  

### 17.3 Related Scripts

- `ApiManager.cs`

- `GameManager.cs`

  

### 17.4 Recommended New Scripts

- `LevelSessionManager.cs`

- `ProgressManager.cs`

  

### 17.5 Backend Endpoints

- `POST /level-result/save`

- `GET /progress`

  

### 17.6 Implementation Tasks

- build level result payload

- send level result after completion

- refresh progress after save

- unlock next level if completion is valid

  

### 17.7 Expected Output

A persistent progression system where:

- completed levels remain saved

- next levels unlock correctly

  

---

  

## 18. Module 12 — Leaderboard System

  

### 18.1 Objective

Display player ranking based on score.

  

### 18.2 Main Responsibilities

- fetch ranking data

- show player ranking

- show competition results

  

### 18.3 Backend Endpoints

- `GET /leaderboard/global`

- `GET /leaderboard/level`

  

### 18.4 Recommended New Scripts

- `LeaderboardUI.cs`

  

### 18.5 Implementation Tasks

- fetch global leaderboard

- fetch level leaderboard

- build leaderboard panel UI

- display rank, username, and score

  

### 18.6 Expected Output

A leaderboard feature where:

- players can compare performance

  

---

  

## 19. Module 13 — Scene Completion Plan

  

### 19.1 Objective

Ensure each required scene has a complete functional role.

  

### 19.2 Scene List

  

**Home Scene** — Must contain:

- login

- register

- profile

- play button

  

**SelectMap Scene** — Must contain:

- map cards

- locked/unlocked state

- map stars

  

**Map Hub Scenes** (`CityMap`, `ForestMap`, `SchoolMap`) — Must contain:

- level selection

- return navigation

- level lock state

  

**Level Scenes** — Must contain:

- player spawn

- professor NPC

- collectable items

- obstacles

- workspace access

- timer UI

- task system

  

### 19.3 Implementation Focus

  

Since the current project already has stronger implementation on the School side, development should prioritize:

  

> **Complete one full School level end-to-end**, then reuse that implementation structure for Forest and City.

  

This is called not wasting your own life.

  

---

  

## 20. Implementation Priority

  

### 20.1 Critical Priority

These must be finished first:

- authentication

- progression

- one complete gameplay level

- workspace system

- compound validation

- timer and score

- save result integration

  

### 20.2 Secondary Priority

These should be finished after core loop works:

- leaderboard

- obstacle polish

- dialogue polish

- additional map/level replication

  

### 20.3 Optional Priority

Only if time allows:

- animation polish

- visual effects

- audio improvements

- UI transition polish

  

---

  

## 21. Recommended Implementation Sequence

  

| Week | Focus |

|------|-------|

| Week 1 | Stabilize Unity architecture, fix API and session issues, finalize login/register/account flow |

| Week 2 | Fix map and level progression, complete ScriptableObject data setup |

| Week 3 | Complete one playable School level, implement professor interaction and task flow |

| Week 4 | Complete chemistry workspace and bond system, complete compound validation logic |

| Week 5 | Implement timer, score, stars, and result popup; integrate save result to backend |

| Week 6 | Implement leaderboard, replicate system to remaining levels/maps, testing and polish |

  

---

  

## 22. Testing Plan

  

### 22.1 Functional Testing

Test whether each feature works correctly.

  

Features to test:

- register

- login

- logout

- profile load

- map unlock

- level unlock

- scene transition

- drag and drop

- compound validation

- timer countdown

- score calculation

- save result

- leaderboard fetch

  

### 22.2 Integration Testing

Test whether Unity and backend work correctly together.

  

Integration areas:

- auth token usage

- progress fetch

- map star fetch

- save level result

- leaderboard fetch

  

### 22.3 Gameplay Testing

Test whether the player can complete the game loop naturally.

  

Gameplay flow to test:

1. login

2. enter SelectMap

3. open unlocked map

4. open unlocked level

5. talk to professor

6. collect items

7. build compound

8. submit answer

9. receive result

10. progress updates

  

---

  

## 23. Final Deliverables

  

At the end of implementation, the project must produce:

  

- A playable Unity chemistry adventure game

- A working authentication system

- A working progression system

- A chemistry puzzle gameplay system

- A compound validation system

- A timer and scoring system

- A backend-integrated save result system

- A leaderboard feature

- A stable final project build for presentation

  

---

  

## 24. Conclusion

  

This implementation plan is designed to complete the Chemistry Adventure Game in a structured and realistic way.

  

The project already has a strong early foundation in:

- authentication

- scene navigation

- progression UI

- chemistry data structure

- backend API integration

  

The main remaining work is to transform those separate parts into one complete, playable gameplay loop.

  

Therefore, the implementation should follow this principle:

  

> **Complete one fully working level first, then scale the system to the rest of the game.**

>

> Because fifteen broken levels are not more impressive than one working level.  

> They are just louder.

  

---

  

## Best Recommendation

  

The **smart next step** is **not another document**.

  

The most useful next artifact is:

  

### Implementation Breakdown per Script

  

So you can know:

- which script to create

- which script to edit

- what responsibility each script has

- what order to code them in

  

That one is much more useful for actually building the game instead of merely describing its future in elegant markdown.