# Autonomous Car RL Agent

A self-driving car simulation built in Unity using Unity ML-Agents and a PPO-trained policy.

## Visual development

### Baseline track

These screenshots document the original project visuals before the GT-style environment upgrade. The PPO agent is running with the trained `CarAgent.onnx` policy in both views.

#### Circuit overview

![Original circuit overview](docs/images/baseline-overview.png)

#### Chase camera

![Original chase camera](docs/images/baseline-chase.png)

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
