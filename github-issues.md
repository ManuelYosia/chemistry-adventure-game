# Chemistry Adventure Game - GitHub Issues

Here is the breakdown of the Unity Implementation Plan into actionable GitHub Issues, following your requested format.

---

### Issue 1: [Module 1] Stabilize Core System & API Infrastructure
- **Description:** Handle global system access, startup flow, scene persistence, and API communication. This foundational module ensures all other game systems have reliable service locations.
- **Tasks:**
  - [ ] Stabilize `Main.cs` singleton behavior.
  - [ ] Ensure `ApiManager.cs` is globally accessible via `Main.cs`.
  - [ ] Ensure `GameManager.cs` survives scene changes safely.
  - [ ] Consolidate session logic into `SessionManager.cs` and `LevelSessionManager.cs`.
  - [ ] Guarantee active map and level state persistence.
- **Goals:** Produce a stable global system where login data persists, scenes change safely, and the API can be securely accessed from any gameplay module.

---

### Issue 2: [Module 2] Implement Authentication System
- **Description:** Provide a secure gateway for users to create accounts, log in to existing ones, and manage their session state to access the restricted game components.
- **Tasks:**
  - [ ] Validate registration form input and hook up the `POST /register` API.
  - [ ] Validate login inputs, route the `POST /login` API, and store the returned token locally.
  - [ ] Clear inputs and handle error/success feedback gracefully.
  - [ ] Auto-validate tokens on game startup to auto-login the player.
  - [ ] Fetch the user profile upon successful login using `GET /user`.
  - [ ] Support a standard session logout flow.
- **Goals:** A fully operational authentication flow allowing frictionless user entry, account profiling, and automated session loading.

---

### Issue 3: [Module 3] Implement Progression System (Map & Levels)
- **Description:** Control and visually update player progression through maps and levels based strictly on their progress records retrieved from the backend API.
- **Tasks:**
  - [ ] Fetch highest unlocked map and level using `GET /progress`.
  - [ ] Visually unlock valid map/level cards and disable interaction on locked maps/levels.
  - [ ] Fetch and display stars for each unlocked map via `GET /level-result/map-stars`.
  - [ ] Optimize `LevelManager.cs` by migrating API calls from `Update()` to `Start()` or `OnEnable()`.
- **Goals:** A functional progression gateway where the player is restricted to only their unlocked content, accurately calculating and displaying earned stars.

---

### Issue 4: [Module 4] Setup Chemistry Content Data (ScriptableObjects)
- **Description:** Establish a scalable, code-free data structure for managing chemistry level components (elements, compounds, and challenge logic).
- **Tasks:**
  - [ ] Create `ElementData` ScriptableObjects encompassing atomic symbols, names, and icons.
  - [ ] Create `CompoundData` ScriptableObjects encompassing formulas, bonds, and correct element requirements.
  - [ ] Create `QuestionData` defining the prompt text, specific hints, target compounds, and available elements pool.
  - [ ] Map all logic securely inside the Unity Inspector and link specific scenes to appropriate `LevelData`.
- **Goals:** Build a robust, reusable content system allowing levels to pull specific elements and questions from isolated data files without requiring codebase modifications.

---

### Issue 5: [Module 5] Develop World Exploration & NPC Interaction
- **Description:** Implement the interactive playable hub layer. Players must be able to explore the level, interact with guides, collect items, and face standard exploration boundaries.
- **Tasks:**
  - [ ] Complete `PlayerMovement.cs` confirming 2D movement, physical boundaries, and facing animations utilizing the new Unity Input System.
  - [ ] Block player movement securely during active dialogues or popups.
  - [ ] Connect `NPCInteraction.cs` so players can converse with the professor.
  - [ ] Implement `CollectableItem.cs` spreading collectable elements within the scene.
  - [ ] Establish basic barrier/hazard functionality via `Obstacle.cs`.
- **Goals:** Deliver a polished interactive exploration sequence before engaging the workspace—the player can move, talk to NPCs, navigate hurdles, and harvest required elements.

---

### Issue 6: [Module 6] Implement Dialogue & Task System
- **Description:** Guide the player by delivering the learning objectives and gameplay instructions via standard dialogue logic with the professor NPC.
- **Tasks:**
  - [ ] Implement `DialogueManager.cs` to handle popup sequencing.
  - [ ] Trigger chemistry tasks dynamically via `TaskManager.cs` after dialogue finishes.
  - [ ] Deliver the specific target compound objective accurately.
  - [ ] Connect any necessary chemistry hints or informative article clues natively into the dialogue box.
- **Goals:** A responsive instruction system that contextualizes the player's primary goal, bridging narrative NPC elements naturally into the actionable task.

---

### Issue 7: [Module 7] Build Chemistry Workspace System
- **Description:** Create the core interaction phase—an interactive sandbox workspace enabling drag-and-drop mechanics to sequence chemistry elements and define specific bond arrays.
- **Tasks:**
  - [ ] Equip items with `DraggableItem.cs` mechanics.
  - [ ] Equip designated grids with `DropableSlot.cs` and `DropableArea.cs`.
  - [ ] Restrict duplicate and invalid placements effectively via `WorkspaceManager.cs`.
  - [ ] Enable atom-coupling with variable single, double, and triple bond tracking utilizing `BondConnector.cs`.
- **Goals:** A tactile drag-and-drop interface capable of visually recording precisely what chemical structure the player attempts to forge in real time.

---

### Issue 8: [Module 8] Implement Compound Validation System
- **Description:** Establish an automated checker to evaluate the final chemistry configuration placed on the workspace, determining whether it represents the required structure.
- **Tasks:**
  - [ ] Connect `CompoundValidator.cs` to intercept the submitted structure.
  - [ ] Validate elements populated against the allowed elements listed in `QuestionData`.
  - [ ] Verify atom counts structurally against data in `CompoundData`.
  - [ ] Check geometric bond values against expected correct answers.
- **Goals:** A strict framework returning conclusive pass or fail states instantly when comparing player input versus the ScriptableObject reference data.

---

### Issue 9: [Module 9] Implement Timer & Score System
- **Description:** Create a pressure-based scoring system measuring the player's performance accuracy and speed against predefined challenge standards.
- **Tasks:**
  - [ ] Setup `TimerManager.cs` starting exactly at the task acceptance (default 5 minutes).
  - [ ] Enable bonus time functions (+1 minute config) for finding hints.
  - [ ] Enable error penalty functions (-20 seconds) for fielding a wrong compound.
  - [ ] Route all final stats strictly toward `ScoreManager.cs` calculating remaining time, total bonus, and total penalties.
  - [ ] Attribute final score logically mapping to: 3-star, 2-star, 1-star, or fail bracket.
- **Goals:** A functional HUD and calculator accurately distributing stress and rewards based strictly on speed and correctness.

---

### Issue 10: [Module 10] Design Result & Feedback Screens
- **Description:** Generate the immediate visual feedback loops responding to the completion, expiration, verification, or failure states of any challenge.
- **Tasks:**
  - [ ] Trigger correct answer or incorrect answer feedback popups via `ResultUI.cs`.
  - [ ] Trigger a failure explosion/timeout UI when the active timer stops.
  - [ ] Summarize the active score, stars gained, and next action options globally utilizing `PopupManager.cs`.
- **Goals:** Provide definitive, well-designed end-state wrap-ups to ensure players definitively know exactly what outcome they achieved.

---

### Issue 11: [Module 11] Establish Save Result Integration
- **Description:** Implement secure bidirectional communication saving end-state level results actively into the remote MySQL Database backend and resetting local progression statuses.
- **Tasks:**
  - [ ] Compile the final score, stars, and completion state into a localized payload utilizing `LevelSessionManager.cs` or `ProgressManager.cs`.
  - [ ] Execute `POST /level-result/save` linking via `ApiManager.cs`.
  - [ ] Execute `GET /progress` via `ApiManager.cs` instantly upon successful save execution.
  - [ ] Safely authorize the transition unlocking sequential level instances contextually.
- **Goals:** Guaranteed backend persistence saving accurate representations of game events, permanently registering newly gained star assets and enabling logical progression.

---

### Issue 12: [Module 12] Integrate Leaderboard System
- **Description:** Formulate a competitive UI dashboard utilizing global player statistics extracted systematically from backend databases.
- **Tasks:**
  - [ ] Perform `GET /leaderboard/global` for worldwide overarching status.
  - [ ] Perform `GET /leaderboard/level` indexing specialized rank subsets.
  - [ ] Populate `LeaderboardUI.cs` components matching user names, ranks, and exact scores smoothly.
- **Goals:** A seamless global performance comparison board generating active engagement without stalling other localized game operations.
