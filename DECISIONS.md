# DECISIONS.md

## Week 10: Enemy AI

2026-11-11  Patroller update: asked the agent for a patrol FSM (Patrol -> Chase -> WindUp -> Recover). The enemy now walks between two waypoints, checks the player with distance, angle and a Raycast on the Walls layer (walls block the view), runs after the player, and turns red during a 0.5 s wind-up before the melee hit. I moved all numbers (view range, speeds, wind-up, recover) into serialized fields.

2026-11-11  Shooter update: added a laser line so the player can see the shot coming. The Shooter goes Idle -> Keep distance -> Aim -> Cooldown. In Aim it locks the direction, shows a red laser for 0.6 s and only then fires a slow bullet. Before, the shot had no warning. Aim time, cooldown and keep distance are serialized fields.

2026-11-11  Charger added: states Idle -> WindUp -> Dash -> Stunned. It turns red during a 0.7 s wind-up, dashes in a straight line, then turns gray and stands still for 1 s so the player can hit back. I changed its sprite so it looks different from the Patroller and the Shooter.

2026-11-11  Charger update: after the dash it hit the wall and stood there like a stone. I added a fifth state, Return: after the stun it walks back to its home point (3 m/s), turns to its original side and waits again. The agent's version had no way back, so the Charger stayed at the wall forever.

2026-11-11  Review found that player bullets never damaged the Charger (Bullet.cs only checked Patrol and EnemyShooter). Added the Charger there too, so it dies after 3 hits. Also made enemies start an attack only when they are inside the camera view (no attacks from off-screen).

2026-11-12  Playtest:  Sayat 2 tries, Erman 3 tries. Changed Wind UP  0.7  -> 0.9 and cooldown 1.5 -> 2.0. Now 2 tries.

## Week 11: Content and Data

2026-11-18 Current HP is now saved in Health.cs. The asset stores only max HP.

2026-11-18 Moved player, enemy, boss, bullet and bomb settings into separate data files.

2026-11-18 Enemies stay in the scenes. LevelData files store the time, coin goal and bomb settings for each level. One LevelLoader loads the data.

2026-11-18 The timer only counts down. There is no time penalty. Score is calculated by multiplying coins by scorePerCoin.

2026-11-18 JsonUtility does not support Dictionary, so unlocked levels are saved as a List<int>. BinaryFormatter is not used.

2026-11-18 SaveSystem saves to save.tmp first and then replaces save.json. Loading uses try/catch and returns default values if the file is broken. Tested with 5 broken files.

2026-11-19 The game saves after a level, when paused or closed, and when the volume slider changes. There are no saves during a level because each level takes only 1-2 minutes.

2026-11-19 The agent saved the volume only when Back was pressed. I added a short delay so the volume is saved after every slider change.

2026-11-19 Found 3 numbers in the code that needed to be moved into data. They were related to falling, walls and ground checks.

2026-11-19 SettingsScreen was missing from the function list, so I connected the settings buttons directly in the code using AddListener.

2026-11-19 Reset now clears the save file, PlayerPrefs, GameState and saved data in memory. Before, old values stayed until the game was restarted.


## Week 12: Sound Pass

2026-11-25  Put every clip in one SoundBank asset, so code reads GameAudio.Bank and never a clip directly. Sounds with two versions are arrays.

2026-11-25  Added an AudioMixer with Master, Music, SFX and UI. One GameAudio prefab holds three AudioSources, each routed to its group. It is created from Resources before the first scene, so every scene has sound.

2026-11-25  Generated 10 effects and a menu loop with a Python script , so the license is clear. Normalised effects to a similar loudness as the old ones.

2026-11-25  MusicVol and SFXVol are exposed, so the script owns those faders. Put the base music level and the pause effect on the child group Tracks instead.

2026-11-25  Pitch belongs to the whole AudioSource, so random pitch would bend a warning that is still playing. Short effects use SfxVaried, long warnings use SfxFixed at pitch 1. Known limit: two short effects at once can still bend each other.

2026-11-25  Replaced PlayClipAtPoint in BombHazard: it makes a temporary source outside the mixer, so the SFX slider would not control the explosion.

2026-11-25  The wind-up sound starts in SetState, the same moment the enemy turns red, so the player hears the attack before it lands.

2026-11-25  Wind-up sounds use pitch 1 so each enemy type keeps one recognizable sound. Death sounds use two clips with random pitch.

2026-11-25  The death sound plays from GameAudio, not from the enemy, because the enemy is destroyed in the same frame.

2026-11-25  Made one MusicManager with two AudioSources and a 1 s crossfade between menu and level music. It survives scene loads, and Play() ignores the clip that is already playing, so Level 1 - Level 2 does not restart the music.

2026-11-25  The crossfade uses unscaledDeltaTime, so it also works while the game is paused.

2026-11-25  Slider value 0-1 is converted with Log10 x 20 (minimum 0.0001, about -80 dB), because the mixer works in decibels. Volume is saved in save.json with the Week 11 SaveSystem and applied in GameAudio.Start().

2026-11-25  Added a Paused snapshot on Tracks: -14 dB and a lowpass at 800 Hz. The mixer uses unscaled time, because at timeScale 0 the transition never finishes. PauseMenu returns to Normal in Resume, Restart and Menu, so the music never stays muffled after a scene change.

2026-11-25  GameAudio adds the click sound to every Button when a scene loads, so I did not wire 16 buttons by hand and new buttons get it automatically.

2026-11-25  Win and lose play from GameAudio, not from the scene, so the scene change does not cut them. The fatal hit plays only the lose sound, not hurt plus lose.

2026-11-25  Added a gameOver flag to Health, because a hit and a fall in the same frame called GameOver twice.

2026-11-25  Tested: changed the volume, closed the app, opened it again, the volume stayed. Pause softens the music, resume brings it back.

## Week 13: JUICE PASS

2026-12-02 Added a static class called `Juice`. Enemies, health, coins, hearts, and bombs now trigger only `Juice.EnemyHit`, `EnemyDeath`, `PlayerHurt`, `Pickup`, `Land`, or `Explosion` methods; consequently, no individual game script needs to be aware of particles, screen shake, or "hit-stop" (freeze-frame) effects. The `JuiceSwitch.On` toggle allows for enabling or disabling these effects, which is useful for creating "before/after" comparison videos.

2026-12-02 The hit-flash shader multiplies the texture by the vertex color. Without this, the flash would overwrite the red "wind-up" tint or the gray "stunned" tint applied to the `Patrol`, `Charger`, and `EnemyShooter` enemies via `sr.color`. The flash effect is applied only to enemies and the boss; for the player, the health-related flashing mechanism already toggles `sr.enabled`, which would hide any additional hit-flash effect.

2026-12-02 "Hit-stop" (freeze-frame) is now triggered only when an enemy dies or the player takes damage—rather than on every single hit—to prevent the game from stuttering during rapid-fire sequences. The implementation uses `WaitForSecondsRealtime`, and `timeScale` is reset within `OnDisable` to ensure the game cannot get stuck in a frozen state.

2026-12-02 Post-processing was disabled on the camera, rendering the volume settings ineffective until I re-enabled it. The color filter was too red, tinting the entire screen, so I changed it to a very subtle, warm-toned color.

2026-12-02 The `FX_Land` effect was using an additive material and a white color, which caused the dust to glow. I replaced this with an alpha-blended material in a brown hue and removed the upward-directed gravity component. 02.12.2026 I used particle sizes of 0.1–0.2 from the lecture, but since my camera has an orthographic size of 9, the sparks appeared as tiny white dots. I increased the initial size to 0.3–0.9 and set an initial color for each effect.

## Week 14-15: RELEASE SPRINT

2026-12-07 The agent assisted AdMob banners. The banner was initially placed over the game’s HUD, obstructing control elements; it has been moved exclusively to the main menu.

2026-12-07  The agent created a script to display interstitial ads, which were triggered every time the character died. A 180-second interval between ad displays was added to comply with app store policies.

2026-12-09  The agent provided guidance on saving the Unity keystore file, which was initially placed in the `Assets` folder. The file has been moved outside the repository, and `*.keystore` has been added to `.gitignore`.

2026-12-09  The agent helped implement an Object Pool for enemies; however, the `Destroy()` method was still being called upon their death. This was replaced with `pool.Release()` in the `EnemyHealth.cs` script, resulting in a stabilized frame rate (FPS) above 55.

2026-12-09  Localization was added using the default font; no issues were encountered with Kazakh characters.

2026-12-09  The agent assisted with the correct Android build configuration. The scripting backend was changed to IL2CPP, and support for the ARM64 architecture was enabled to meet Google Play requirements for the AAB format.