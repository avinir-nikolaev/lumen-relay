<a href="https://megaaivantrack-commits.github.io/lumen-relay/">
<picture>
  <source media="(max-width: 650px)" srcset="Docs~/cover-mobile.svg">
  <img src="Docs~/cover.svg" width="100%" alt="Lumen Relay">
</picture>
</a>

Switch off every amber diamond. Each click flips a tile and its four orthogonal neighbours. Five circuits, unlimited undo, no timer.

**[Play Lumen Relay in your browser](https://megaaivantrack-commits.github.io/lumen-relay/)**

[![Core checks](https://github.com/megaaivantrack-commits/lumen-relay/actions/workflows/checks.yml/badge.svg)](https://github.com/megaaivantrack-commits/lumen-relay/actions/workflows/checks.yml)

### Play in Unity

Open the repository root in Unity Hub with **6000.6.3f1**, open [Relay.unity](Assets/Relay.unity) and press Play. Click a tile, press **Z** to undo or **R** to restart. Click or press **Space** after clearing a circuit.

<details><summary>First circuit hint</summary>

Counting from the top left, try row 2 columns 2 and 4, then row 4 column 3.
</details>

### How the board works

[Board.cs](Assets/Board.cs) fits 25 lights into one unsigned integer. A press XORs a cross-shaped mask into it. XOR is its own inverse, so undo stores just a tile index. Each level starts from a dark board and applies a known sequence of presses. Repeating the sequence solves it.

[Relay.cs](Assets/Relay.cs) connects the model to scene references. All geometry, text and the camera are serialized in the scene. No setup scripts are needed.

Run `dotnet run --project Checks~` with .NET 10 to check all 625 tile pairs and replay a randomized undo history. These checks exercise the model only.
