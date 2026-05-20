![Unreal Engine Logo](https://upload.wikimedia.org/wikipedia/commons/2/20/Unreal_Engine_Logo.svg)

# Wave of Shadows

**Wave of Shadows** is a third-person wave-based survival prototype developed in **Unreal Engine 5**, created for the *GAM202* module under the theme **“Tide.”**  
The game challenges players to survive against escalating waves of **knight enemies**, representing the rhythmic rise and fall of tides. The prototype focuses on core gameplay systems such as enemy AI, wave progression, player combat, and item drops.

---

## Table of Contents
1. [Project Description](#project-description)
2. [Core Features](#core-features)
3. [Project Setup](#project-setup)
4. [How to Play](#how-to-play)
5. [Development Process](#development-process)
6. [Version Control & Collaboration](#version-control--collaboration)
7. [Credits](#credits)
8. [Assets References](#assets-references)
9. [License](#license)

---

## Project Description

Set near a misty lake behind an ancient castle, the player takes the role of an **assassin** fighting off waves of undead **knights** that spawn randomly around the battlefield.  
Each wave becomes progressively more challenging, with faster and tougher enemies appearing over time. The player must rely on agile movements—sprinting, dodging, and timed attacks—to survive.

The project interprets the theme *“Tide”* through the recurring cycle of combat: waves of enemies flow toward the player like an unrelenting tide, testing endurance and precision.

---

## Core Features

- ⚔️ **Wave System:** Dynamic spawning and scaling of enemies across multiple waves.  
- 🧠 **AI Perception:** Enemies detect and engage the player using Unreal’s Behavior Trees and AI Perception system.  
- 💥 **Combat & Damage System:** Handles taking and dealing damage for both player and enemies.  
- 🧴 **Item Drop Mechanic:** Enemies have a chance to drop health potions that restore player health on pickup.  
- 🏃 **Player Movement System:** Includes sprint and dodge roll mechanics for strategic mobility.  
- 🎯 **UI Integration:** Displays player health and current wave count on the HUD.

All systems were built in **Blueprints** with modularity in mind, allowing for easy modification by other disciplines such as design, animation, and sound.

---

## Project Setup

### Prerequisites
Before opening the project, ensure you have:
- **Unreal Engine 5.3 or later**
- A **Git client** (recommended: [Fork](https://git-fork.com/) or GitHub Desktop)
- **Epic Games Launcher** installed on your machine

### How to Open
1. Clone or download the repository.  
2. Open the `.uproject` file using Unreal Engine 5.  
3. Allow the engine to rebuild project files if prompted.  
4. Press **Play** to start the prototype in-editor.

---

## How to Play

1. Control the **Assassin** character using WASD keys.  
2. **Left Click** to attack enemies.  
3. Use **Shift** to sprint and **Space** (or assigned key) to perform a dodge roll.  
4. Defeat all knights in a wave to progress to the next.  
5. Collect **health potions** dropped by enemies to restore health.  
6. Survive as many waves as possible.

---

## Development Process

The prototype was developed independently but structured for **team collaboration**.  
Project management and workflow followed an industry-style pipeline:

- **Trello** used for planning and task tracking  
- **GitHub** used for version control and backup  
- **Unreal Blueprints** for system implementation and logic visualization  
- **Clean documentation and commenting** throughout for easy collaboration

This approach ensured scalability, maintainability, and readiness for integration with other specialisms such as level design or sound.

---

## Version Control & Collaboration

- Repository maintained with **clear commit messages** and structured folder organization  
- Game files stored inside the `/Game` directory  
- `.gitignore` and `.gitattributes` configured for Unreal Engine best practices  
- Systems built with **Blueprint Interfaces** and **Event Dispatchers** to enable flexible communication between assets

---

## Credits

**Developer / Technical Designer:** *Marius Romanciuc*  
**Engine:** Unreal Engine 5  
**Supervising Module:** GAM202 – Games Academy, Falmouth University  
**Theme:** *Tide*  

Special thanks to the Games Academy teaching staff for technical support and resources.

---

## Assets References

Some environmental and character assets used in this prototype were sourced from **Epic Games Fab** under educational use licenses.  
These assets were not created by the developer but are used for academic demonstration purposes only.

- [Castle Environment Pack](https://fab.com/s/38d31865c90f)  
- [Medieval Knights Pack](https://fab.com/s/bcdcf99021c6)  
- [Lake & Nature Environment Pack](https://fab.com/s/c8fdd20acd59)  
- [Stone Path and Terrain Assets](https://fab.com/s/7122c6dc1fca)

---

## License

This project is an academic prototype created for educational purposes at Falmouth University.  
Assets not authored by the developer (e.g., environment meshes, character models) are used under educational fair use and are referenced above.

---

© 2025 *Wave of Shadows* – Developed by Marius Romanciuc
