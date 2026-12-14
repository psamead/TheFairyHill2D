# Chapter II · S3 Tomb Corridor, section 1 · R01

14 December 2026 · [Watch the continuous Game View recording](References/S3_Corridor_Section1_R01/Corridor.mp4) · [R02 pre-change check](S3_Threshold_Video_R02.md)

The Windows Unity 6000.3.24f1 Editor loaded the new playable corridor from S2 on natural playback, manual advance and Esc during the dissolve. All three reached MainMenu. Owner approval of the R06 browser composition predates this implementation. **Unity visual and listening review is pending.**

## Scope and repository

Accepted the design repository's 2026-12-14_S3_Corridor_Section1_R01_Unity.md and used its R04 terrain and R06 light study. MainMenu was saved and stopped. The initial index was empty. Before copying, reimporting or entering Play Mode, main advanced from 454a8a2 to 26d3ee61d8709c1bb207e0115261ef60ce7a50f6 (reviewed R09/R10) then e2b8e22834536600642fa680988d4106414e8597 (supplied threshold R02 with existing GUID). HEAD and origin refs/heads/main matched **e2b8e22834536600642fa680988d4106414e8597** before implementation and at closeout. GIT_LFS_SKIP_PUSH applied only to the baseline push. The checkout reported zero LFS-managed files. No LFS objects or tracking changes were sent.

The new corridor, source images, cuts, cues, reports and evidence remain local. Earlier R09/R10 evidence folders, older art and reviews also remain local. Preserved pre-existing AGENTS and context edits, Core walk speed, menu scene and builder, opening data, font asset and VillageGate work. No resets or whole-tree staging. Local checkpoint refs under refs/local/s3-r01 protect batches independently of main. The design repository stayed read-only.

## Inspect and play

Open [S2](../Assets/Scenes/Ch2_S2_TombEntrance.unity) or arrive via the forest. Use E first at the carved stone, then at the tracks. Walk into the doorway. Enter advances a shot and Esc skips. Release navigation keys after a transition. At the sealed door stand still, tap D, wait for the look back, then run with D. Hold Space through each jump. Press E at the wooden flower, then let the two memories play. At the end release E and press it again.

The [scene](../Assets/Scenes/Ch2_S3_TombCorridor.unity) is entry 11 in [Build Settings](../ProjectSettings/EditorBuildSettings.asset). [Builder](../Assets/Editor/Chapter1/TombCorridorBuilder.cs), [layout](../Assets/_Project/Data/Layouts/S3_TombCorridor_layout_r01.json), [source recipe](../ArtSource/S3_TombCorridor/README.md) and [source SHA-256 list](References/S3_Corridor_Section1_R01/Sources.txt) are retained. All five masters matched. U3 gate is 3584 × 5376, U3/U1 walls 7616 × 2560, U3/U4 floors 9792 × 1984. Only the derivatives enter Unity. The road changes stone at 20.6. All 11 spans retain the requested x and y values. No global physics changes.

- TombEntranceBuilder and S2 LevelInfo now point to the corridor. Only nextLevelScene changed in the S2 scene. TombEntranceSequence still checks both notes. OpeningSequencePlayer completes the two original shots under black. ChapterSceneLoader applies the new spawn and level lighting with Core intact, unloads S2, transfers the running threshold voice and unloads the story. The corridor curtain holds black until the player and camera are ready.
- TombCorridorSequence owns the door, first step, reaction, pickup, memory and ending. GameState stores HasHairpin once per adventure. PlayerController2D exposes facing for the turn. Core keeps movement, HUD, satchel, global light and listener. The previous ending now appears only when grounded with the pin at x ≥ 37.6.
- The open door holds for 1.22 s and drops in 0.32 s. Black lasts 0.66 s, seep rises over 1.05 s and holds for 1.25 s. Esc skips the seal independently. First grounded displacement triggers the look back for 1.18 s. The cross starts at 0.35 s with a flash around 0.58 s. No Q input or charge is involved.
- The flower with one short petal, generated stone/answer cues and the OP03 duo are replaceable. The two temporary Fondamento pages last 3.2 and 4.2 seconds. No additional opening slideshow, second section, death, cost or new lesson was added.

## Lighting and frames

Under Tomb Corridor, L2 carries Wall and the beam at approximately (434,134) in the 1600 × 900 design view. Camera travel moves L2 at half speed. The gate carries the travelling slab behind the U3 cap and right post, two fixed beams, direct spill and a fading warm point. L3 carries Road0, Road1 and stone colliders. The cold fire group contains five 360° Point Light 2D sources at x = 4.7, 12.6, 19, 28.6, 35.5. Each has an independent plume and sparks. S3CorridorLights staggers ignition by 0.28 s. The broken cord follows the hand. Inner/outer radii are 0.55/4.6 for flames and 0.35/3.2 for iron. Peaks are 0.96 and 0.90 with falloff 0.7. Core ambient is 0.32 and the forest lamp is disabled.

[Direct light](References/S3_Corridor_Section1_R01/escBgate.png) · [Black](References/S3_Corridor_Section1_R01/escBblack.png) · [Waiting](References/S3_Corridor_Section1_R01/escBstill.png) · [Look back](References/S3_Corridor_Section1_R01/escBlook.png) · [Fire](References/S3_Corridor_Section1_R01/escBfire.png) · [x 7.18](References/S3_Corridor_Section1_R01/escBseven.png) · [Cold light comparison](References/S3_Corridor_Section1_R01/escBcompare.png) · [Return](References/S3_Corridor_Section1_R01/keysDback.png)

Default sorting layer, Sprite-Lit-Default for stone and Sprite-Unlit-Default for rays. In a brief runtime-only comparison the six cold light colors were set to black, leaving flame sprites present, then restored. Mean RGB on a 44 × 30 wall patch at (438,556) changed from (27,38,31) to (19,22,17), and a 40 × 25 floor patch at (459,819) from (63,58,41) to (51,40,28). No debug switch ships in the scene. Daylight fell to 0.240 after the first step and 0.0551 at x 7.18 with L2 still at zero. It returned to 0.240 at x 2.70 without a second ignition. The distance curve reaches zero at x 9.2 by construction.

## Play Mode evidence

The three final sessions used the real open Editor with temporary Input System keyboard events and capture code in Temp, without a test runner or project copy. They started directly in S2. The forest cross, learned pulse and cleared wall were supplied at entry. Stone, tracks, pickups, movement, gate, memory and return used live gameplay. The Note tab was opened via its button event.

| Run | Observed result |
| --- | --- |
| [Natural](References/S3_Corridor_Section1_R01/naturalC.log) | GameState 80802 kept both notes, cross, pulse, balance 5 and the same five S2 pickup keys. One player, one camera, one listener and one active global light. Loop source −12188 advanced from 251193 to 441235 to 626572 samples at 0.30. All three jumps landed across the gaps. Pickup and return both measured (23.76, −0.40). Hairpin false → true. End at 37.62. |
| [Manual](References/S3_Corridor_Section1_R01/keysD.log) | Tracks first failed. Zero and one note both kept S2 active at 31.45. Enter/E advanced the two shots, Esc skipped the door. Satchel, E and Space alone left fire age zero. Both deep slabs allowed jumps left and right. No ending at 37.83 before pickup. Returned for the pin, skipped memory, pressed E again without replay. Held E at 37.68 retained the ending until release and a fresh press. |
| [Dissolve Esc](References/S3_Corridor_Section1_R01/escB.log) | Esc 16 ms into shot two still produced the complete door performance. Enter and E navigated the memories. Returned at (23.72, −0.40). The preview ended once and returned to menu. |

[Notes](References/S3_Corridor_Section1_R01/keysDnotes.png) · [Shallow groove](References/S3_Corridor_Section1_R01/keysDgully.png) · [First slab](References/S3_Corridor_Section1_R01/keysDslab1.png) · [Wide slab](References/S3_Corridor_Section1_R01/keysDslab2.png) · [Missed pickup](References/S3_Corridor_Section1_R01/keysDmissed.png) · [Prompt](References/S3_Corridor_Section1_R01/escBprompt.png) · [Bend](References/S3_Corridor_Section1_R01/escBbend.png) · [Flower](References/S3_Corridor_Section1_R01/escBmemory1.png) · [Duo](References/S3_Corridor_Section1_R01/escBmemory2.png) · [Return](References/S3_Corridor_Section1_R01/escBreturn.png) · [Ending](References/S3_Corridor_Section1_R01/keysDend.png) · [Restart](References/S3_Corridor_Section1_R01/keysDrestart.png)

The natural wide jump left x 30.69 at 5.6 u/s, cleared x 33.94 at y 1.73, and settled at x 36.08. Manual exits from y −1.32 landed at x 12.24 and 19.80. Exits from y −1.60 landed at 27.95 and 36.48. MainMenu had no S3 lights or previous GameState. Starting again reached the prologue and Village with a new state 84004, no cross, pulse, notes, hairpin, credit or pickup keys.

## Capture, logs and review limits

The MP4 uses 1,541 timestamped Game View frames, no failed readbacks, resampled at 30 fps. H.264 1920 × 1080 runs 53.133 s. Game listener audio is AAC 48 kHz stereo, 52.885 s. The capture changes listeners on menu return and the video outlasts audio by about 0.25 s. Full FFmpeg decode succeeded. The recording is continuous from S2 movement to menu. Review the seal around 24 s, first step around 31 s, memory around 39 s and wide jump around 48 s.

Editor.log bytes before 60874 predate this review. [R02](References/S3_Threshold_Video_R02/Editor.txt) covers [60874,69025). [Corridor excerpts](References/S3_Corridor_Section1_R01/Editor.txt) cover [69025,160898), including development and the three final runs from 147875. Neither range contained the two requested decoder warnings. [Console snapshot](References/S3_Corridor_Section1_R01/Console.json) recorded compilation successful, one error and five warnings. [New events](References/S3_Corridor_Section1_R01/Console-events.json) show a 5 s Unity pipeline inspection timeout during refresh, three Account API warnings and an early capture probe reading timeSamples before clip assignment. One warning already existed. Retrying inspection succeeded. The corrected probe checks playing voices. No gameplay exception or compiler error appeared. Logs were not cleared.

**Still open** — owner assessment of the look, timing, sound mix and movement feel. No standalone build, other aspect ratios, uninterrupted Chapter I to S3 run or pointer navigation check was performed. MainMenu was restored in stopped Edit Mode.
