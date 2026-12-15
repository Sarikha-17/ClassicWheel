# Classic 3-Reel Slot Machine (Unity)

A retro arcade-styled 3-reel slot machine built in Unity with smooth staggered reel animations, RNG-driven outcomes, a consecutive win-streak multiplier bonus, and programmatic retro UI shaders.

---

## 🎮 Game Overview

Players pull the slot machine lever to spin three independent reels populated with classic arcade symbols (`7`, `BAR`, `Bell`, etc.). Each spin deducts the active bet from the player's credit balance, evaluates symbol matches once all three reels settle, and awards payouts dynamically.

### Core Mechanics & Controls
- **Spin / Pull Lever:** Click the lever on the right side of the cabinet to trigger a spin (when sufficient credits are available).
- **Winning Condition:** Landing matching symbols across all three reels triggers a win and calculates a payout based on the active bet and symbol combination.
- **Credit & Bet Management:** Tracks live player credits and bet amounts, preventing spins when credits fall below the required bet.

---

## 🚀 Instructions to Run the WebGL Build

Because modern browsers block local `file://` requests for Unity WebGL `.data` and `.wasm` assets, the WebGL build must be served over a local HTTP server (or hosted via GitHub Pages).

### Run Locally via Python
1. Clone or download this repository.
2. Open a terminal or PowerShell window inside the WebGL build folder (`/Build/WebGL`).
3. Start a lightweight local HTTP server:
   ```bash
   python -m http.server 8000