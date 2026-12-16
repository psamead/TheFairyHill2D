# Forest and corridor R06 · 16 December 2026

Received 18:36 CST (UTC+8) on main at 21b3502 including a70757b. Live origin/main was 7b38355. The index was empty. No forest, corridor or satchel diff. Preserve existing AGENTS, Core, menu and builder, opening data, font, VillageGate, context and untracked work. The original Editor had one saved MainMenu in Edit Mode. Console cursor 49, zero errors, three warnings and 15 logs. Scope covers two satchel replays, a chest-centered sweep, conditional stone feedback and bottom hints. No LFS transfers.

## Change record

The sole task is the design handoff `CommandForAgentToInitialRun/2026-12-16_S3_Corridor_Playtest_R06_Unity.md`. Source comparison uses the R05 feedback numbers and [R05 handoff](S3_Corridor_Playtest_R05.md). Existing sprites, caption font, HUD frame, gold and blue overlays, story data and sound assets were available. No design-side edits, scene rebuilds, new image dependencies or archive candidates. The old cyan ring remains in use by 01b. No image or meta moved, deleted or replaced.

- **13, 14, 15, 19**. RelicSatchel prefab and SatchelPages provide a selectable Memories tab. GameState unlocks Iron Cross at ThornWall's first Q story and Silver Hairpin at the existing first pickup sequence. Each has one row. Closing and opening the bag shares the session flags. Replay runs the OpeningSequencePlayer page renderer with unscaled time under the satchel pause. It calls no level handoff, inventory grant, lesson, audio transition, trigger or ignition. Navigation waits for release and restores the chosen row before allowing bag close. FirstIronPulseStory supplies FP01–04, 4.5 / 4 / 4.2 / 4.2 s, 0.32 s dissolve. S3_HairpinReplay supplies HM02 and HM03, 3.4 / 4.6 s with 0.4 s dissolve. HM01 remains first-view only.
- **17**. TombCorridorSequence retains U1 and S3ColdPulse 01b. A 4.12 s live response starts with black for 0.40 s. Point at 0.40, star at 0.80 rotating 115 degrees over 1.18 s, halo from 1.04, accelerating sweep from 1.40 to 3.82. The sprite intersection sits 0.0126 world units below center. S3PulseShadow builds one 128-sided circular mask and rim in overlay canvas units. Inside has 46% black away from the glowing edge. Outside the fringe stays black. Maximum radius is the farthest corner plus 64 for the soft edge and 10 clearance. Only then does the mask fade out over 0.30 s. U4 precedes the unlit hold and S3CorridorLights' five 0.28 s offsets with 0.34 s rise. No step trigger.
- **4, 16, 18**. Forest v4 and the serialized PitFloor box tops agree. Only SmallGap at x 30–31.4, y −1.60 and LargeGap at x 42–44.6, y −1.80 gained effects. Chapter1SceneBuilder calls TombCorridorBuilder.AddStone on those two existing bottoms. S3 layout r01 supports x 15.4–16.8 at −1.32 and x 31–33.6 at −1.60 already carry the effect. No S3 scene edit, layout rewrite or collision change. S3RippleStone uses the actual grounded collider. Mesh, rim, board and shoe clear on departure. The ambient glow stays at alpha 0.055 with no idle ellipse. Each landing and 0.42 units walked stores a fixed contact, with two ripples lasting up to 1.16 s. Rest holds 0.45 s, eases over 2.2 s to 24% and movement restores brightness within 0.12 s. Forest uses ShamrockLight's #CFF0A0. S3 keeps cold blue. The live Core prompt appears after 0.12 s grounded, persists through idle and hides during pause or story. Its vertical anchor is 33.5% in forest and 37.2% in S3, above the hair and away from foot feedback.

## Original Editor review

Original project, Unity 6000.3.24f1. No test suite, temporary project or player build. Temporary Editor review scripts queued Input System keyboard states and invoked uGUI pointer events. Positions and prior progress were staged only as noted. Both local films use timestamped Game View frames at normal game speed, H.264 1920 × 1080 at 30 fps with stereo AAC from the game listener at 48 kHz. Sample gaps hold the preceding frame. Times below are seconds from movie start, distinct from the first column of each session log.

### [Forest_R06.mp4](References/S3_Corridor_Playtest_R06/Forest_R06.mp4)

Direct forest entry, fresh Core, placed at x 28.2. D, Shift+A/D, Space, G, Q and UI pointer handlers. Empty pits 0.76 / 8.94, loaded 1.55 / 9.77, steps and settled rests 4.12 / 12.34, walking again 5.00–5.53 / 13.40–14.28, off 7.14 / 15.89. Broken cord 16.89, G lesson 21.31, Relics 23.97 and empty Memories 24.45. Q 28.75, first gold sequence 29–49, cleared wall 57.59, only Iron Cross 58.33. Replay frames 60.22 / 64.24 / 68.24 / 72.44, paused return 76.57. Same x 49, three shamrocks, empty Note, no hairpin. [Session](References/S3_Corridor_Playtest_R06/forestFilm6b.txt). 2,241 frame samples, no failed readbacks, max gap 109 ms. Decoded 78.40 s video and 78.31 s audio. This capture predates the final S3-only anchor changes and explicit replay-mode guard. The final forest checks below exercise that guard.

### [Corridor_R06.mp4](References/S3_Corridor_Playtest_R06/Corridor_R06.mp4)

Direct S2 entry at (4.80, −0.26) with prior cross, Q, cleared wall and iron memory staged. D and E collected both observations and reached the real threshold. No S3 movement before the opening released. A/D, Shift, Space, E, G and raycast uGUI clicks then exercised both gaps and the satchel. [Session](References/S3_Corridor_Playtest_R06/fullFinal6.txt).

| Movie time | Observed |
|---|---|
| 15.44 / 19.94 / 24.26 | S2 exterior, inside and door |
| 25.18 / 29.97 | U1 and cold 01b |
| 32.67–33.07 | [Black](References/S3_Corridor_Playtest_R06/Corridor_black.jpg) with HUD hidden |
| 33.32 / 33.72 / 34.04 | [Point](References/S3_Corridor_Playtest_R06/Corridor_point.jpg) and star at 312° then 352°, continuing to 53° |
| 34.32 / 35.60 | Halo and [mid-sweep](References/S3_Corridor_Playtest_R06/Corridor_wave.jpg), radius 859, center near (288,399) from bottom left |
| 36.45 / 36.53 | Radius 1,792 crosses the 1,768 corner, then [1,842 clears the fringe](References/S3_Corridor_Playtest_R06/Corridor_beyond.jpg) with zero live fires |
| 36.81 / 37.90 / 41.60 | U4 begins, stable painting, unlit live return |
| 42.01 / 42.34 / 42.63 / 42.85 / 43.13 | First sampled active lights 1–5, one cue each |
| 43.47 / 46.28 | HUD and control returned at x 2.70, then first D |
| 49.61 / 50.19 / 52.77 / 53.67–54.21 / 55.80 | Narrow approach, landing, idle, walk, departure |
| 56.92 / 60.16 / 64.08 / 67.48 | Pickup prompt, framed item, painting, wearing |
| 72.22 / 73.66 | Both Relics and both Memories |
| 75.45 / 78.37 / 82.95 | Hairpin HM02–03 and natural return to the chosen row |
| 84.82–87.55 / 88.33 / 89.60 | Iron FP01–04 with Space, Esc on FP04, paused return, unchanged Note then Memories and G |
| 92.27 / 92.91 / 95.49 / 96.67–97.65 / 99.46 | Wide approach, loaded, dim, walking again and off |
| 100.60 / 103.02 | End prompt and menu, no remaining S3 lights or GameState |

[Check both observations at 89.35](References/S3_Corridor_Playtest_R06/Corridor_NoteCheck.jpg). The automatic notes marker at 89.60 falls on the switch back to Memories. Position stayed at (23.72, −0.40), both observations remained true, all five shamrock IDs and inventory stayed unchanged across the two replays. Both [narrow](References/S3_Corridor_Playtest_R06/Corridor_off0.jpg) and [wide](References/S3_Corridor_Playtest_R06/Corridor_off1.jpg) gaps were empty without a locator ellipse on exit. 2,931 samples, zero failed readbacks, max gap 154 ms. The recorder padded 16,614 stereo frames of silence (0.346 s) on listener replacement at the final menu transition. Decoded 103.03 s video and 103.02 s audio.

### 1280 × 720 and input checks

- [Direct S3](References/S3_Corridor_Playtest_R06/keys6.txt), with cross, Q, forest clearance and iron replay staged. D advanced U1, Enter advanced 01b, E advanced U4 and stayed down through ignition. Lock held at x 2.70 through age 1.95 s, then released with one player, listener, camera and global light. Pendant at about (192, 266) from bottom left. The [wave](References/S3_Corridor_Playtest_R06/keys6wave.png) reached 1,842.12 against 1,768.12 in canvas units, a 49.3 px safety margin including fringe at this resolution. [After the edge](References/S3_Corridor_Playtest_R06/keys6beyond.png) still had zero fires. [Narrow rest](References/S3_Corridor_Playtest_R06/keys6rest0.png) and [wide walk](References/S3_Corridor_Playtest_R06/keys6right1.png) clear hair and shoes. Both supports paused under G at 0.24 visibility with unchanged game clock, then relit on backtracking. First hairpin Esc retained both pages. Raycasts hit both rows and Note. Space and Esc returned to the selected row at time scale zero.
- [Esc during sweep](References/S3_Corridor_Playtest_R06/skip6Pulse.txt) at about 2.7 s into the effect. Explicit skip settles in the finished state. Five lights, no story, no curtain or movement lock, HUD restored and D reached x 5.84.
- [Continuous session](References/S3_Corridor_Playtest_R06/crossEsc6.txt). Direct forest entry x 28.2. Jumped over the small gap with maximum visibility zero, then repositioned to x 28.4 and visited both supports. Esc on the pickup card and first Q memory. Wall cleared, only Iron Cross unlocked. After replay Esc, used ChapterSceneLoader directly from forest to S3, skipped its opening and placed the player at x 23.70 to trigger the hairpin. Esc during the first card retained the unlock. Silver Hairpin → Iron Cross → Silver Hairpin, with Space / Esc, kept state 174306, x 23.70, three shamrocks, unchanged notes and selected rows. G resumed play. Direct return to forest had the pickup inactive and [one row each](References/S3_Corridor_Playtest_R06/crossEsc6revisit.png). Menu, Enter and prologue Esc started Ch1_S1_Village with state 177040, both items absent, iron memory false, Q false and count zero. In this still-only log use the first column for elapsed time. The number after a snap label is Editor time.

## Delivery and limits

- Receipt d62854f, [15 implementation files](References/S3_Corridor_Playtest_R06/Implementation.txt) in a4a683e, then this report, progress and session records. Only the new R06 paragraph belongs to this delivery in UnityProjectContext. All eight prior tracked edits and unrelated untracked work remain outside the commits. Films, extracted JPGs, 720p PNGs and raw session logs remain local under `Docs/References/S3_Corridor_Playtest_R06/`. Text session copies, media probes and [SHA-256 inventory](References/S3_Corridor_Playtest_R06/Evidence.sha256) accompany the report. Temporary capture tools and draft takes are outside Assets in Temp.
- Original Editor compiled. MainMenu restored, saved and stopped at 1080p. [Console](References/S3_Corridor_Playtest_R06/Console-events.json) cursor 49 → 57. Errors 0 → 0, warnings 3 → 5 (two Account API timeouts), logs 15 → 21 (three pickup logs, three no-listener notices around the direct return to menu). [Editor log](References/S3_Corridor_Playtest_R06/Editor.txt) also shows 25 licensing 404 entries. The two unused-local warnings in temporary review code were outside game compilation. The first forest capture advanced the pickup early and was repeated. The first S3 capture showed a tight head clearance, prompting the final vertical and pendant adjustments and a fresh recording.
- Both films fully decoded with FFmpeg. Measured mean levels −19.4 / −24.8 dB for forest / corridor. No physical mouse, hardware keyboard, gamepad, standalone, full village-to-ending uninterrupted route or non-16:9 verification. Above-gap bypass measured on the small forest pit only. Owner approval of timing, legibility, English, color, sound and control feel remains pending. No visual acceptance implied.

## Git closeout · 16 December 2026

Local delivery through 55a90d3 was eight commits ahead of live origin/main 7b383551438f4f0e2a27aacccdf4baea04126a6b. The [full history and object check](References/S3_Corridor_Playtest_R06/Publication.txt) found four LFS pointers, all introduced in the first pending commit ac64131. The working images and local LFS cache match all four SHA-256 values, 7,584,381 bytes total. One read-only LFS download batch returned HTTP 200 with **404 for each object**.

| Required image in Assets/_Project/Art/Storyboards/S3_Corridor | Bytes | SHA-256 prefix |
|---|---:|---|
| 01b_Arc_cyan_v1.png | 64,807 | 16ae41ce9060 |
| 01b_Ring_cyan_v1.png | 220,971 | aec4d96ed79e |
| 01b_Star_cyan_v1.png | 80,613 | f7a6270a220e |
| S3_corridor_01b_U3_cold_v1.png | 7,217,990 | cf92efff8266 |

No independent prefix can fast-forward main. No push attempted, no hook bypass, no LFS upload, pre-upload or retry. All commits from ac64131 through this text-only closeout remain local. The remote lacks the R05 and R06 changes. Keep the four originals and local objects in place.
