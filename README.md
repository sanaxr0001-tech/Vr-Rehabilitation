# VR Rehabilitation for Meta Quest 3

A standalone VR hand-cycling app for upper-limb rehabilitation. The user turns a virtual crank with tracked hands, and a small planet rotates beneath them. Live heart rate from a Polar H10 chest strap is streamed into Unity and logged with each session.

Built as my MSc Virtual Reality thesis at Swansea University, 2025.

[![Watch the demo](https://img.youtube.com/vi/eJAEpVgEkcM/maxresdefault.jpg)](https://www.youtube.com/watch?v=eJAEpVgEkcM)

**[Watch the demo](https://www.youtube.com/watch?v=eJAEpVgEkcM)** · **[Read the thesis](thesis.pdf)** · **[Download the build](https://github.com/sanaxr0001-tech/Vr-Rehabilitation/releases)**

## Features

- **Hand tracking only.** No controllers are needed to turn the crank.
- **Comfort by design.** The world rotates and the camera stays still, which helps to limit motion sickness.
- **Three timed levels.** Easy, Medium and Hard use the same distance with less time.
- **Live physiology.** Heart rate and R-R intervals arrive through the Excite-O-Meter plugin and are saved as CSV.
- **Simple display.** Time and distance remaining, and the level result.

## Study results

A pilot study with 15 participants, reported in the [thesis](thesis.pdf):

| Measure | Result |
| --- | --- |
| System Usability Scale | 83.3 / 100 |
| Completion, Easy and Medium | 100% |
| Completion, Hard | 46.7% |
| Simulator sickness (SSQ) change | +4.6 |

This is a small pilot of a research prototype. It is not a medical device.

## How it works

| Script | Role |
| --- | --- |
| [`BicycleWheelController`](Assets/Scripts/BicycleWheelController.cs) | Turns crank movement into smoothed RPM, then drives the wheel through accelerating, coasting and stopped states |
| [`LevelManager`](Assets/Scripts/LevelManager.cs) | Runs the levels: target distance, time limit, display and result |

## Built with

Unity 2022.3.57f1 · C# · Universal Render Pipeline · OpenXR · Meta XR SDK 77 · XR Interaction Toolkit 3.1 · [Excite-O-Meter](https://github.com/luiseduve/exciteometer)

## Run it

1. Clone the repository. It is large because it includes the 3D assets.
2. Open it in Unity 2022.3.57f1 with Android build support.
3. Open `Assets/Scenes/VR Rehabilitation.unity`.
4. Switch the platform to Android, connect a Quest 3 in developer mode, then choose **Build and Run**.

A Polar H10 is needed only for heart-rate data.

## Credits

Third-party packages and 3D assets belong to their authors and keep their own licences.

**Prasanna Kumar** · [Portfolio](https://sana9080.github.io/Sana.github.io/) · [LinkedIn](https://www.linkedin.com/in/prasanna-kumar-68a670348/)
