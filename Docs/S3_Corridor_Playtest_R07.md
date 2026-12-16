# Forest and corridor R07 · 17 December 2026

Received 03:33 CST (UTC+8) on main bd7b798 including a4a683e and 55a90d3. Nine ahead of tracking. Original Editor, one clean MainMenu, Edit Mode. Console cursor 60, 0 errors, 5 warnings, 24 logs. Protect existing AGENTS, menu and builder, Core, opening data, font, VillageGate, context and unrelated untracked work.

Plan from the 17 December R07 brief. Correct the hanging loop, use one 0.49 s cue per first pickup, center four hints after 0.12 s, fade U1 to black before the point and portrait (3.26 / 4.04–5.37 / 5.51 preview), match the forest flare in cold blue (0.96 s beats and 0.68–2.06 s expanding ring), stagger five fires 0.32 s apart with 0.35 s rise before 2.28 s sunlight fade and 3.75 s breathing, and protect the right edge without changing jumps. Original Editor review at 1080p and 720p. First return covers report, films, frames and hashes before publication. Second covers ordinary Git and required hook transfers. Third covers the separate R05–R07 LFS media archive and final main verification. Publication limited to TheFairyHill2D.

## Implementation

Source is the 17 December R07 brief and the locally staged R07 input manifest. All 22 copied and 48 previously local SHA-256 values matched at intake. The review used sampled frames of all three approved MP4s, the flare comparison and the owner stills. No preview, WAV master, source edit or upstream pack entered the game. No image was confirmed unused. All artwork and earlier evidence stay in place.

- **01 · loop.** BrokenCordImage retains the cut across both strands and omits the inner contour in its mesh. The card samples the original 731 × 1230 texture. SatchelPages masks the 128 × 128 icon with its own contour in Relics and Memories. [Black and temporary light backing](References/S3_Corridor_Playtest_R07/ClaspComparison.jpg) show the knot, rim and opening. No permanent change to either backing or image.
- **04 · sound.** The forest scene and Chapter1SceneBuilder reference SFX_pickup_front_R07.ogg. Unity reported stereo 48 kHz, 0.490 s, original GUID 6e5878a08c80f3443857f1abf6cb4c3e. IronCrossPickup retains its one-shot guard, source gain 0.70 and half-volume half-second music duck. S3 starts the same cue at gain 0.70 on first hairpin collection only. Its score continues. No extra audio calls on page turns, replay or re-entry.
- **05 · hint.** Only the Otherworld stone frame changed. Center anchor and pivot, zero offset, 0.12 s dwell and the existing copy, fade and ground contacts. No changes to pit geometry, gold frame art or general HUD. The transparent frame can show a shamrock glow behind the text in the wide forest pit, for owner review.
- **02 · cold portrait.** U1 and its caption dissolve together over the black curtain. Relative to the start of 01b, one point starts at +0.32 s, the figure fades at +1.10 to +2.43 and rotating flare starts at +2.57. The same point remains anchored to the 01b artwork through the fade. Advancing 01b goes to its white tail. A separate black transition under U4 keeps the live figure out of the painting.
- **06 · live response.** The dedicated S3ChestSweep material uses ChestMemoryTransition's two beats in 0.96 s, 0.22 / 0.32 screen-height half-lengths, 2.3 rad/s, line width 0.032 and halo 0.095. One soft ring expands from 0.68 to 2.06 s with power 1.36, width 0.011–0.13, aspect-correct radius to farthest corner plus 0.14 screen height. It reveals a dim interior, then fades to the dark corridor. No second live white flash. Forest gold code and shader unchanged.
- **03 · fire and warmth.** S3CorridorLights no longer gets warmth from the sweep or U4. The five live fires have a 0.32 s interval and 0.35 s rise. Ignition finishes at age 1.63, warmth begins after another 0.25, fades in over 2.28 and breathes every 3.75 s. The resting envelope varies 0.052–0.086 versus 0.24 in R06, scales entrance intensity by 0.72 and modulates all three rays. Original 6.5-unit distance falloff retained. Esc settles all five without replaying outstanding cues.
- **07 · edge.** R06 had a velocity limit and no physical right wall. The baseline probe did not reproduce a fall, but reached x 38.39532 on the floor ending at 38.4. No root cause claimed. The scene and TombCorridorBuilder add a 0.5 × 14 box centered (38.57, 3), overlapping the floor by 0.08, y −4 to 10. The existing grounded, hairpin-required threshold stays at x 37.6. No player physics, global gravity, camera, floor or gap changes.

Receipt 379c3ae, pickup and hints 29a1064, corridor de1baa0. Only the R07 additions to the two progress documents are part of the handoff. Pre-existing work remains unstaged. No full-scene rebuild.

## Original Editor evidence

Unity 6000.3.24f1. These are directed Play Mode captures in the original project. Temporary local review scripts queued keyboard states in the Input System, sent uGUI pointer events, and sampled scene values. No physical mouse or keyboard claim. No automated suite, project copy or standalone build. Both films use the Game View and game listener, real elapsed time at 1920 × 1080, H.264 30 fps and AAC 48 kHz stereo. A frame holds until the next sampled frame, including during scene changes. Movie seconds below start at capture. [Timing](References/S3_Corridor_Playtest_R07/Timing.csv), [warmth](References/S3_Corridor_Playtest_R07/Sunlight.csv), [supports](References/S3_Corridor_Playtest_R07/StoneChecks.csv) and [boundary](References/S3_Corridor_Playtest_R07/Boundary.csv) use movie time for forestFilm7 and full7 and elapsed review time for other runs.

### [Forest_R07.mp4](References/S3_Corridor_Playtest_R07/Forest_R07.mp4)

Fresh forest, placed at x 28.2 before the two pits. D, Shift+A/D, Space, G, UI events and Q. Before pickup the bag is locked, so the review used ChapterPause directly on each support. Both frames centered at (960,540), persisted down to resting visibility 0.24, hid for pause and departure and returned after landing again. At 720p both centered at (640,360). [First pit](References/S3_Corridor_Playtest_R07/Forest_rings0.jpg) and [second pit](References/S3_Corridor_Playtest_R07/Forest_rest1.jpg).

| Movie time | Observation |
|---|---|
| 0.77 / 1.54 / 4.12 / 8.26 / 10.38 | First pit empty, loaded, idle, after pause and backtrack, off |
| 12.19 / 13.03 / 15.60 / 20.69 / 23.20 | Same sequence at second pit |
| 23.17 / 24.24 / 28.64 | Short cue, [card](References/S3_Corridor_Playtest_R07/Forest_card.jpg), G lesson |
| 31.30 / 31.78 / 36.08 | Relics, empty Memories, Q |
| 36.33–65.05 / 65.79 | Gold story and wall clearing, then Iron Cross unlocked |
| 67.69 / 71.72 / 75.71 / 79.91 / 84.04 | Four replay pages and natural paused return |

The capture used 2,463 samples with zero failed readbacks and a 155 ms maximum gap. Decoded duration 85.87 s video and 85.80 s audio. Stereo peak −2.4 dBFS. The mono analysis downmix in the match tables sums channels and can exceed 1.0.

### [Corridor_R07.mp4](References/S3_Corridor_Playtest_R07/Corridor_R07.mp4)

Direct S2 entrance with Iron Cross, first Q, forest clearance and iron memory staged. D and E collected both observations and reached the actual threshold. Natural opening with no movement input through ignition. D, A and jumps measured distance falloff and return. G paused at each support. E took the pin. UI events played both memories. G resumed play and E returned to the menu.

| Movie seconds | Observed stage |
|---|---|
| 15.38 / 19.89 / 24.18 | Threshold exterior, inside and door |
| 25.07–29.86 | U1 including simultaneous image and text fade |
| 29.86–30.18 / 30.69 | [Black](References/S3_Corridor_Playtest_R07/Corridor_cold0.jpg), then [one point](References/S3_Corridor_Playtest_R07/Corridor_cold1.jpg) with portrait alpha zero |
| 30.96–32.29 / 32.43 onward | Portrait fades in, then rotating flare, ring and flash. Point at (944,532) from bottom left |
| 34.89 / 35.13 / 35.87 | Live response starts, first beat, [second beat](References/S3_Corridor_Playtest_R07/Corridor_beat2.jpg) |
| 35.57–36.95 | Ring [midway](References/S3_Corridor_Playtest_R07/Corridor_wave.jpg) at 36.33, radius 854 px, center (288,399). At 36.89 radius 1,804 exceeds corner 1,769. At 36.98 radius 1,920 clears the 140 px fringe with no live fires or warmth |
| 37.41 / 37.87–42.64 | Dark hold then U4. Live figure masked during painting. Unlit live return before ignition |
| 43.32–43.70 / 43.69–43.90 / 43.87–44.22 / 44.19–44.54 / 44.51–44.86 | First sampled positive to first sampled full brightness for fires at x 4.7, 12.6, 19, 28.6, 35.5. Frame sampling can miss the first part of a rise. All five cues advanced |
| 44.87 / 45.11 / 53.13 | Control returned at x 2.70, first nonzero warmth at ignition age 1.88043, first D |
| 55.05 / 57.21 | Far sample, jump back over the ledge and return |
| 61.50 / 64.08 / 66.15 / 68.27 | Narrow gap landing, idle, walking after G pause, departure then backtrack |
| 74.59 / 77.84 / 81.74 / 85.16 | Prompt, hairpin card, painting, wearing |
| 89.87 / 91.33 | Relics then both Memories |
| 93.12 / 96.04 / 100.56 | Hairpin painting and wearing only, natural return to selected row |
| 102.44–114.72 / 118.82 / 119.85 | Iron Cross FP01–04, natural return, Note checked before G |
| 123.42 / 126.00 / 128.28 / 131.07 | Wide gap landing, idle, walking after G pause, departure then backtrack |
| 137.58 | Grounded finish at x 37.60 and E to return |

Both hints measured (960,540), then hid during pause and on leaving. Both replays returned to the selected row with time scale zero, x 23.72, five shamrocks and both observations. The standing envelope at ignition ages 5.63 and 7.52 was 0.0520 and 0.0860. At 6.72 units, envelope, lamp and rays all read zero. At 4.14, 2.80 and 0.62 units on the way back, the envelope rose through 0.0190, 0.0351 and 0.0509. No early warmth was observed. The stationary camera shows the nearest three fires. The time records cover all five.

3,996 samples with zero failed readbacks and a maximum gap of 180 ms. The capture preserved 17,442 frames of silence (0.363 s) during the listener handoff to MainMenu. Video 140.00 s, audio 139.99 s, stereo peak −2.8 dBFS. Both full files decoded without FFmpeg errors. Listening and waveform matching identified one clear cue in each movie at 23.168 and 75.413 s. [Forest matches](References/S3_Corridor_Playtest_R07/ForestMix.txt) · [Corridor matches](References/S3_Corridor_Playtest_R07/CorridorMix.txt).

### Alternate routes at 1280 × 720

- Direct S3 with the same forest progression staged. D fast-forwarded U1, Enter fast-forwarded the portrait and E stayed down from U4 through ignition. Position held at x 2.70 until release. First warm envelope at age 1.883 with the fifth fire fully up. Both hints measured (640,360), hid under G, and returned on both backtracks. A return at the shallow ledge required an additional A+Space input. Esc during a separate live sweep settled all five without further ignition cues and restored HUD and movement to x 5.84. No second wave on skip.
- Continuous session from the forest, small gap bypass, then both landings. The pickup card was also viewed over a temporary pale backdrop. Esc on each first story retained its unlock. Direct level load to S3 and placement at x 23.70, then hairpin, iron and hairpin replays, G resume and forest re-entry. Exactly one entry each, three shamrocks, unchanged empty notes. A new adventure reset both.
- Quick-skip sound check started at x 45.4 in the forest and loaded S3 directly, skipping its opening and placing Niamh at the pin. Esc on the forest card and first pin card, then E, G, Memories and replay Esc. [Audio check](References/S3_Corridor_Playtest_R07/SkipMix.txt) found only the two expected strong matches at 0.405 and 2.987 seconds. Listening to that excerpt confirmed both short cues. The match check compares the decoded mix with the supplied cue after a 450 Hz high-pass, separating peaks by at least half a second. It corroborates the first-collection guards and does not count simultaneous voices independently.
- Separate S3 edge visits skipped the opening and started on the final platform at x 34.36. Cross and forest progress were staged, hairpin absent or granted before play as indicated in Boundary.csv. Without pin, one walk and five jumps including sustained D across a landing and another jump, backtracks and repeat approaches. Max x 38.12004, peak y 2.485, safe return, zero endings. With pin, walking triggered once at x 37.67. A running jump triggered once after landing at 38.12. In another visit [two aerial turns](References/S3_Corridor_Playtest_R07/edgePinJump7bturn0.png) reached x 38.12, y 2.25 and returned to x 34.59 with zero endings. Final jump landed at 38.12, ending once. All three completed runs returned to MainMenu. The outer sprite can touch the viewport edge during the jump. Consecutive grounded jumps past the finish with the pin are intentionally interrupted by the ending.

## Delivery and acceptance

[Input verification](References/S3_Corridor_Playtest_R07/Inputs.csv) · [Console delta](References/S3_Corridor_Playtest_R07/ConsoleChecks.txt) · [Evidence hashes](References/S3_Corridor_Playtest_R07/Evidence.sha256). Original Editor compilation succeeded. Console 60 to 67, zero new errors, one Account API timeout warning, three cross messages and three no-listener notices around the menu path. MainMenu restored, stopped and clean at 1080p. No changes to shared original files. The presentation, audio balance, timing, frame readability and player feel await owner approval. No continuous start-to-end manual playthrough, alternate aspect ratios, gamepad, deployed build or stress check across frame rates. The local report and recordings precede publication. Git and LFS results follow separately as 02_Git.md and 03_LFS.md.
