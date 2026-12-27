# Color Runner Clean

▶️ **[Play the WebGL demo](https://ahsan-rana007.github.io/Color-Runner-Clean/)**

A hyper-casual 3D runner built in Unity. Steer your character down the track, pick up matching-color bots to grow your tail, pass through gates, and survive towers and spikes to reach the end fight.

## Gameplay / Features

- 10 levels (`Level 1`–`Level 10`) behind a level-loader scene
- Tail-bot collection: bots of your color join your line, wrong colors and lasers remove them (`TailBots`, `Gates`)
- Hazards including gun towers that shoot intruders and rotating spike spines (`GunTower`, `SpikeSpine`)
- End-of-level bot fight (`EndBot`) with win/fail panels, next-level and restart flow
- Follow and side cameras, particle effects, and background music/sound manager
- Banner, interstitial and rewarded ads

## Tech Stack

- Unity 2020.3.18f1
- C#
- TextMesh Pro, uGUI, Timeline
- Google Mobile Ads (AdMob)

## Project Structure

- `Assets/Scripts — PlayerController, TailBots, Gates, Tower, Ui and level loading`
- `Assets/Scenes — level loader plus Level 1–10`
- `Assets/Models, Assets/Materials, Assets/Prefabs — track and character assets`
- `Assets/Sounds — audio clips`

## Getting Started

1. Clone the repository:
   ```bash
   git clone https://github.com/ahsan-rana007/Color-Runner-Clean.git
   ```
2. Open the project folder in Unity Hub with the editor version listed above.
3. Open `Assets/Scenes/level loader.unity` (the first scene in Build Settings) and press Play.
4. For an Android build, switch the platform in Build Settings and configure your own signing keystore (keystores are not included in this repo).

## Notes

- AdMob IDs are replaced with placeholders — add your own before publishing.
- No signing keystore is included.
