# Vr Rehabilitation
Immersive VR for Hand-Arm Cycling Rehab (Unity/Quest 3 + Polar H10)

Adaptive, low-cost VR hand-arm cycling with real-time heart-rate/HRV feedback, built in Unity for Meta Quest 3. Pilot results show excellent usability, minimal cybersickness, strong engagement, and a near-perfect HR↔RPM relationship. 

# Table of contents

Overview
Key features
System architecture
Requirements
Quick start
Build & deploy (Quest 3)
How it works in VR
Physiology & data logging
Research mode (surveys & protocol)
Pilot results (summary)
Safety, ethics & data handling
Troubleshooting
Roadmap
Citing this work
Acknowledgements
License


# Overview

This repository contains a Unity-based, physiology-aware VR prototype for hand-arm cycling rehabilitation. Users “pedal” a virtual hand-crank to rotate a stylized planet underfoot (so the world moves, not the player), which stabilizes visuals and helps keep cybersickness low. A minimalist HUD shows RPM, a countdown timer, and level status (Start / Success / Fail). Three timed levels—Easy, Medium, Hard—are available. 

Real-time heart rate (HR) and R–R interval (RR) from a Polar H10 chest strap are streamed into Unity via the Excite-O-Meter plugin. The app can dynamically adjust difficulty to keep effort within 50–70% heart-rate reserve (HRR) during exercise. 


# Key features

Quest 3 standalone app (no tethered PC); hand-tracking for the virtual crank mechanic. 

Adaptive training: HR/HRV-informed Dynamic Difficulty Adjustment (DDA) targets therapeutic zones (50–70% HRR). 

Low cybersickness locomotion: rotate the world beneath the user; fixed horizon; capped rotation speed. 

Minimalist HUD: head-locked, legible RPM/timer/status banners to reduce cognitive load. 

Research-ready logging: CSV at 1 Hz with time, RPM, HR, RR, levelId, success/fail. 

Pilot-tested: SUS 83.3 (excellent), SSQ +4.6 (minimal change), IMI enjoyment 4.2/5, HR↔RPM R² = 0.947, Easy/Medium 100% completion. 


# System architecture

Hardware

Meta Quest 3 (90 Hz, seated use, hand-tracking). 
Polar H10 chest strap (ECG-accurate HR & RR). 

Software

Unity 2022.3.57f1 LTS + URP, OpenXR, Meta XR SDK, XR Interaction Toolkit. 
Excite-O-Meter (Unity plugin) for real-time physiology + CSV logging @ 1 Hz. 


/Assets
  /App          # Scenes, prefabs (planet, HUD, crank), scripts
  /Plugins      # Excite-O-Meter + XR packages
  /Materials    # URP materials
  /UI           # HUD prefabs
/ProjectSettings
/Packages


# Requirements

Unity: 2022.3.57f1 LTS (URP template recommended). 
Quest 3 headset (Developer Mode enabled).
Polar H10 (fresh battery; moisten electrodes). 



# Quick start

Clone this repo and open in Unity 2022.3.57f1 LTS. 
Install XR stack: OpenXR, Meta XR SDK, XR Interaction Toolkit (via Package Manager). 
Graphics: Use URP, target 90 Hz on Quest for low latency. 
Import physiology: Add Excite-O-Meter plugin. In its settings, enable Polar H10 and CSV logging at 1 Hz. 
Scenes: Open the main scene (planet world, HUD, crank).
Run in Editor (optional) with simulated input to verify HUD & timers.
Pair Polar H10 (wear it firmly; ensure it’s broadcasting). The plugin connects at runtime and begins streaming HR/RR. 


# Build & deploy (Quest 3)

Android Build Settings → Target ARM64, OpenXR backend, URP.
XR: Enable hand-tracking; set app to seated experience if available. 
Build & Run to headset via USB (adb).
On the headset, start the app, ensure Polar H10 is on and HUD shows live HR/RPM. 



# How it works in VR

Mechanic: Use hand-tracking to “pedal” a virtual hand-crank; this rotates a planet-like landscape beneath you (the camera stays in place). 
HUD (head-locked): RPM, timer, and level status banner. 
Levels: Easy, Medium, Hard. Each targets a specific world-rotation within a time limit; success/fail is clearly displayed. 
Comfort: Fixed horizon, capped rotation speeds, and visual stability help reduce cybersickness. 



# Physiology & data logging

Input: Polar H10 → HR (bpm) + RR (ms) via Excite-O-Meter. 
Adaptive difficulty: Optional DDA nudges targets to keep effort in 50–70% HRR. 
Logging: CSV @ 1 Hz with columns:
time_s, rpm, hr_bpm, rr_ms, level_id, level_status (success|fail). 
Tip: Use the plugin’s settings to choose the log folder. After sessions, analyze HR↔RPM coupling, completion rates, and timing. (The pilot observed R² = 0.947 between mean HR and mean RPM). 


# Research mode (surveys & protocol)

For user studies, the project has been run in a within-subjects, single-session design across the three levels, with Latin-square order counterbalancing. 

Pre / In-session / Post

Pre: Demographics; SSQ-Pre; 60-s resting HR/RR baseline with H10. 

During: Continuous HR/RR & RPM logging @ 1 Hz; Borg RPE after each level. 

Post: SSQ-Post, SUS, PQ/IPQ (presence), NASA-TLX (short), IMI (engagement). 

Primary outcomes: Completion rate/time (feasibility), SUS (usability), SSQ change (comfort). Secondary: Presence, NASA-TLX, IMI, Borg RPE, HR/RR dynamics. 



# Pilot results (summary)

Feasibility: 100% completion in Easy & Medium; 46.7% in Hard (n = 15). 
Usability: SUS 83.3 (excellent). 
Comfort: SSQ +4.6 pre→post (minimal change; below clinical concern). 
Engagement: IMI enjoyment 4.2/5; 87% preferred VR over traditional cycling; presence high. 
Physiology: HR rose systematically with RPM; R² = 0.947 for mean HR↔RPM; workloads increased moderately across levels while remaining manageable. 

These findings support a low-cost, home-feasible VR rehab approach with adaptive, physiology-driven intensity control. 


# Safety, ethics & data handling

Use seated with Quest guardian; stop immediately if nausea/dizziness; record any adverse events. 
Screen for contraindications (e.g., epilepsy, severe motion sickness, major cardiac issues, pregnancy). 
Privacy: Pseudonymize logs; store encrypted; maintain a separate key file; allow withdrawal until analysis lock. 
Data quality: Detect strap artefacts; winsorize extreme spikes; exclude levels with >30% physiological dropout. 



# Troubleshooting

No HR showing
Confirm Polar H10 is worn correctly (moisten electrodes, snug fit).
Wait a few seconds after scene load for the plugin to bind to the sensor. 

CSV empty or incomplete
Check Excite-O-Meter CSV logging toggle & path; verify the session actually started (timer counting). 
Low FPS / discomfort
Ensure Quest is set to 90 Hz; keep rotation speed capped; maintain fixed horizon. 
RPM feels laggy
Hand-tracking input smoothing can be tuned; ensure stable lighting for hand-tracking. 



# Roadmap

Refined DDA for Hard mode (handle inter-individual variability more gracefully). 
Hybrid ergometer support (optional real hardware crank). 
Longitudinal trials and telerehab extensions (remote monitoring, adherence metrics). 


# Citing this work

If you use this project in academic work, please cite the dissertation/report that this README summarizes and reference this repository. (Key background, methods, and results are summarized above; see Appendix in the original document for questionnaires.) 


# License

Choose a license (e.g., MIT) and add it to /LICENSE. If you plan clinical/medical use, ensure appropriate regulatory and ethical approvals.

# Maintainer

Prasanna — issues and PRs welcome!
