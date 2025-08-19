# Word Puzzle Game (Unity + C#)

A mobile-friendly word-building puzzle built with **Unity** and **C#**. Tap letters on a daily-seeded grid to form valid words, submit to score points, and chase a daily target.

## Features
- 5×5 letter grid generated from a **daily seed** (resets every UTC midnight)
- Tap letters to build words; **Submit**, **Clear**, or **Shuffle** the grid
- Fast dictionary check (in-memory) and duplicate-word prevention
- Score based on word length with streak feedback
- Responsive UI built at runtime

## Tech Stack
- **Unity 2022 LTS** (UI: uGUI)
- **C#** scripts

## Quickstart
1. Install **Unity 2022.3 LTS** (or newer 2022 LTS).
2. Open this folder in Unity (the project will import).
3. Open `Assets/Scenes/Main.unity` and press **Play**.
4. Add `Assets/Scenes/Main.unity` to **File → Build Settings** as scene 0 for builds.

## Gameplay
- Tap letters to form a word (3+ letters).
- **Submit** to validate and score. Already-submitted words won’t score again.
- **Clear** resets current selection.
- **Shuffle** re-arranges the grid (same letters for today’s seed).
- Daily seed changes automatically each day; local high score is tracked per day.
