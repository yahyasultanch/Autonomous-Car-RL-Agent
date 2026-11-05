# Autonomous Car RL Agent

A self-driving car simulation built in Unity using Unity ML-Agents and a PPO-trained policy.

## Visual development

### Baseline track

These screenshots document the original project visuals before the GT-style environment upgrade. The PPO agent is running with the trained `CarAgent.onnx` policy in both views.

#### Circuit overview

![Original circuit overview](docs/images/baseline-overview.png)

#### Chase camera

![Original chase camera](docs/images/baseline-chase.png)

### GT race-day upgrade

The circuit has been rebuilt visually as a more convincing GT/F1-style venue while preserving the original track colliders, checkpoints, vehicle physics, and trained policy.

- Race-day sky, warmer sun, softer shadows, atmospheric fog, and cinematic color grading
- Darker asphalt and textured grass materials
- Pit and garage complex with glass, illuminated bays, and roof panels
- Start/finish gantry and painted starting-grid boxes
- Floodlight towers, circuit boards, tire and concrete barrier treatments
- Perimeter landscaping and a wider chase-camera composition

#### Upgraded circuit overview

![Upgraded GT circuit overview](docs/images/enhanced-overview.png)

#### Upgraded chase camera

![Upgraded GT chase camera](docs/images/enhanced-chase.png)

### Before and after

| Original | GT race-day upgrade |
| --- | --- |
| ![Original track](docs/images/baseline-chase.png) | ![Upgraded track](docs/images/enhanced-chase.png) |

## Requirements

- Unity `6000.0.38f1`
- Unity ML-Agents package `3.0.0`

## Run the trained agent

1. Open the project in Unity Hub with Unity `6000.0.38f1`.
2. Open `Assets/Scenes/CarScene2.unity`.
3. Enter Play mode.

The scene uses the trained model at `Assets/Models/CarAgent.onnx` for inference.

## Training

The PPO configuration is stored in `config.yaml`. Training outputs and checkpoints are under `results/`.
