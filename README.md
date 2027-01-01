# Predator Prey AI Simulation

A 3D survival simulation created in Unity3D where a pack of wolves hunts two caribou. The wolves are moved by steering forces, the caribou think for themselves using a GOAP planner, and the player tips the balance by adding trees, moss, and rifles to the map.

<!-- Add your video or screenshot here:
Video Preview: https://youtu.be/...
-->

## 📌 Introduction / Overview

This project explores two different approaches to game AI in the same scene. A pack of 8 wolves roams, follows, surrounds, and attacks using steering behaviours. Two caribou plan their own actions to stay alive: fleeing, eating moss to recover energy, and using rifles to fight back. The player controls neither side, but spends points on items that help or hinder them. The simulation ends when only wolves or only caribou remain. The steering behaviours, the GOAP system, and its A* planner are written from scratch. Unity's NavMesh is used only for caribou navigation.

## 🚀 Features (MVP)

* **Random Level Generation:** A walled 60x60 outdoor area with 10-20 trees, 8 wolves, and 2 caribou at random positions with no initial overlap.

* **Player Resources & Items:** Points build up over time and are spent on trees, moss, and rifles, which appear at random free positions. Trees block movement and line of sight, while moss and rifles do not block anything.

* **Wolf Pack AI:** The pack stays together while it roams, follows its prey at a safe distance, surrounds it when it stops, and attacks once it is exhausted.

* **Caribou AI:** Each caribou picks its most urgent goal and plans a sequence of actions to reach it.

* **Energy System:** A caribou loses energy for every wolf within 8 units. Eating moss restores it.

* **Rifles:** Each rifle eliminates one wolf in line of sight, at any distance. The shot scatters nearby wolves for 3s.

* **Live Plan Display:** Each caribou's energy, goal, full plan, and active action are always shown on screen.

* **Win Conditions:** The simulation stops and shows a message when one side is gone.

## 🧠 How It Works

### Wolves: Steering Forces

Every frame, each wolf adds up its weighted steering forces. The total is limited to a maximum force and applied to the wolf's velocity, which is limited to a maximum speed. The pack shares one hunt state:

| State | When | Main behaviour |
| --- | --- | --- |
| Roaming | No prey spotted | Wander as a group |
| Following | The prey is moving | Keep a safe distance from the prey |
| Surrounding | The prey has stopped | Move to evenly spaced spots on a ring around the prey |
| Attacking | The prey's energy is 0.15 or less | Charge at the prey and consume it on contact |

* **Safe distance:** This is `3 + 9 × prey energy`, so the pack stays about 12 units from a caribou with full energy and closes in to about 3 as it tires. The surrounding ring uses the same distance, so it shrinks too.
* **Always active:** Wolves steer away from the map edges, trees, and each other.
* **Staying grouped:** Cohesion and alignment keep the pack together while roaming and following. They are turned off while surrounding and attacking.
* **Gunshots:** Wolves within 15 units of a shot stop hunting and flee from it for 3s.

### Caribou: GOAP (Goal-Oriented Action Planning)

Every frame, each caribou describes its situation as a set of true/false facts: `WolvesNearby`, `LowEnergy`, `MossAvailable`, `AtMoss`, `RifleAvailable`, `HasRifle`, `WolfVisible`, and `Idling`. It then picks the first goal that applies:

1. **StaySafe:** A wolf is within 8 units.
2. **RestoreEnergy:** Energy is below 0.5.
3. **ArmSelf:** A rifle is available and the caribou is not carrying one.
4. **Idle:** Nothing else is needed.

An A* search over world states finds the cheapest sequence of actions that reaches the goal:

| Action | Cost | Preconditions | Effects |
| --- | --- | --- | --- |
| Idle | 1 | None | `Idling = true` |
| Flee | 4 | `WolvesNearby = true` | `WolvesNearby = false` |
| GoToMoss | 2 | `MossAvailable = true` | `AtMoss = true` |
| EatMoss | 1 | `AtMoss = true` | `LowEnergy = false` |
| GoToRifle | 1 | `RifleAvailable = true` | `HasRifle = true` |
| ShootWolf | 1 | `HasRifle = true`, `WolfVisible = true` | `WolvesNearby = false`, `HasRifle = false` |

For example, a caribou with wolves nearby, a wolf in sight, and a rifle on the map plans `GoToRifle → ShootWolf` (cost 2) instead of `Flee` (cost 4). Without a rifle, it flees.

## 🛠️ Tech Stack / Tools

* Unity 6 (6000.3.24f1)
* Universal Render Pipeline
* C#

## ⚙️ Installation / Running the Project

1. **Clone the Repository:**

```
git clone https://github.com/William-Abrokwah/Predator-Prey-AI-Simulation.git
```

2. **Open in Unity:**

* Launch Unity Hub.
* Click Add -> Add project from disk.
* Select the cloned repository folder.
* Open it using Unity 6000.3.24f1.

3. **Run the Simulation:**

* In the Project tab, open `Assets/Scenes/SampleScene.unity`.
* Press the Play button at the top of the Unity Editor.

## 📖 Usage

Use the number keys above the letters to buy items:

| Key | Item | Cost | Effect |
| --- | --- | --- | --- |
| 1 | 3 trees | 1 | Block movement and line of sight |
| 2 | Moss patch | 2 | Restores 0.6 energy (out of 1) to the caribou that eats it |
| 3 | Rifle | 4 | Lets a caribou eliminate one wolf |

* **Change the point rate:** Set `Points Per Second` on `ResourceManager` in the Inspector. The scene is set to 10.
* **View the steering forces:** Open the Scene view while the simulation runs to see each wolf's forces as colored lines.

## ⚠️ Limitations

**Caribou**
* Plans are only updated when the goal changes, an action fails or its preconditions stop being true, or the plan ends. For example, a caribou that is already fleeing ignores a rifle that was just placed.
* A caribou with low energy and no moss on the map has no valid plan, so it stands still until moss appears or wolves get close.
* A caribou only picks up a rifle it is deliberately walking to, and does not look for another while carrying one.
* Fleeing caribou can still get cornered near walls.
* Caribou do not slow down when exhausted. They move at the same speed as the wolves, so a fleeing caribou is hard to catch.

**Wolves**
* Wolves spot prey by distance only, so trees do not hide a caribou. Once the pack picks a target, it never loses track of it.
* Wolves can briefly get stuck in dense clusters of trees, and pack forces can sometimes outweigh tree avoidance.
* Surround spots can fall outside the map when the caribou is near a wall.

**Items**
* If the map is too crowded, buying trees may place fewer than 3 for the full cost. Nothing is charged if none can be placed.
