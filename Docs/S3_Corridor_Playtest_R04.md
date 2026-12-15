# S3 Corridor Playtest R04 · 15 December 2026

Received and implemented the 15 December R04 brief in the original Windows Unity 6000.3.24f1 project. This supersedes the R03 first-step ignition and OP03 memory placeholder. Owner review is open.

## Scope and preservation

- Started on main at cfae1ef, five commits ahead of the local tracking ref, with R03 implementation a175722. The index was empty. The Editor had one saved MainMenu scene and the corridor had no local diff. Existing Core, menu, builder, opening data, font, VillageGate, handoffs and other uncommitted changes were left in place.
- Read the design brief, marked feedback, U1 layout and three-shot preview. The design tree stayed read-only. [Source hashes](References/S3_Corridor_Playtest_R04/Sources.txt) matched both 1920 × 1080 clean images from the R04 Story drop. Reused the R03 U1 and U2 fissure masters, existing v3 hairpin, frame and both story pages. No OP03 changes.
- Local checkpoints include 2eab938 for receipt, sources and generated art/audio, then 4b8c8f1 for integration. Original project only. No automated tests, project copy, player build, remote or LFS push.
- [Builder](../Assets/Editor/Chapter1/TombCorridorBuilder.cs) imported the four sprites and rebuilt from saved S2 in Edit Mode. [Comparison against R03](References/S3_Corridor_Playtest_R04/SceneDiff.txt) resolves regenerated file IDs by hierarchy, component and font material. Only the two recesses, outgoing image and sequence bindings changed in the level. Kept the original story scene after confirming equivalent contents. Only U1 anchors changed in [story data](../Assets/_Project/Data/Storyboards/S3_CorridorStory.asset). No layout, colliders, global player, forest, Core, menu or Build Settings changes.

## Implementation

[Sequence](../Assets/_Project/Scripts/Gameplay/TombCorridorSequence.cs) owns door, U1, one pulse, U4, a 0.40 s live unlit interval and the turn in a single modal flow. [Lights](../Assets/_Project/Scripts/Gameplay/S3CorridorLights.cs) drive 0.28 s spacing and 0.34 s rise for five sites. Each sound onset, plume, sparks and Point Light 2D use that clock. The original three-shape animation, 1.78 height, warm falloff and .44 chest glow remain. Esc stops the opening effects, settles the five lights and suppresses queued cues. Both paths unload the story once, face right and wait for release. No step trigger, Q, charge cost or revealed slab.

[Wall cuts](../ArtSource/S3_TombCorridor/R04/Walls.ps1) use separate cool fractured faces behind the banks at order −39. The bottom alpha fades into the original dark space. [Ignition cue](../ArtSource/S3_TombCorridor/R04/Ignition.py) synthesizes a short filtered-air sound for each arrival. Both are local production choices for review.

The pickup still sets one inventory flag before the bend. The three holds are 3.5, 3.0 and 4.2 s, with 0.4 s transitions. The first shot scales the silver pin to 48% inside the original thin gold frame. Painting R02 is full-screen without body text. Wearing R03 is full-screen with the caption over the shawl. Teardown resets image layers, frame, position, type size and opacity before controls return.

## Continuous 1080p recording

[Watch S2 through MainMenu with game sound](References/S3_Corridor_Playtest_R04/Corridor_R04.mp4) · [Runtime log](References/S3_Corridor_Playtest_R04/full4.log) · [Stream metadata](References/S3_Corridor_Playtest_R04/media.json) · [Capture statistics](References/S3_Corridor_Playtest_R04/Capture.txt)

The final pass used 4ac024e, which adds the existing TMP underlay to the original memory hint after it blended into the sketchbook. In the original Editor, a temporary review helper queued Input System keyboard events, sampled state and captured the Game View and listener. It initialized the prior forest, iron cross and pulse flags on direct S2 entry. Both clues and five shamrocks came from S2 gameplay. The route used D into the threshold, released it when the threshold story loaded and used no input through the corridor opening. The timestamps below are seconds in the movie, about 1.988 s behind the review log. Sampling and rendering can differ by a frame.

| Seconds | Player x | Picture and live fire state |
| --- | --- | --- |
| 24.21 | 2.70 | [Warm entry](References/S3_Corridor_Playtest_R04/natural_gate.jpg), no fire |
| 25.08–29.86 | 2.70 | [U1](References/S3_Corridor_Playtest_R04/natural_sealed.jpg) after slam, no fire |
| 29.87–31.72 | 2.70 | [One pulse](References/S3_Corridor_Playtest_R04/natural_pulse.jpg), seep reaches 1, no fire |
| 31.73–36.49 | 2.70 | [U4](References/S3_Corridor_Playtest_R04/natural_firepage.jpg), painted flames only. Age, plumes, sparks and cues remain zero |
| 36.49–36.90 | 2.70 | [Live unlit corridor](References/S3_Corridor_Playtest_R04/natural_dark.jpg), HUD hidden |
| 36.90, 37.17, 37.45, 37.73, 38.01 | 2.70 | Five successive onsets. [Look back](References/S3_Corridor_Playtest_R04/natural_look.jpg) from 37.06 to 37.81, then right |
| 38.36–41.17 | 2.70 | [Still](References/S3_Corridor_Playtest_R04/natural_still.jpg), five lights, HUD back, story unloaded. First D at 41.17 |
| 44.03, 46.87–48.47 | 14.02 → 23.78 | [First gap](References/S3_Corridor_Playtest_R04/natural_near.jpg), [pickup prompt](References/S3_Corridor_Playtest_R04/natural_prompt.jpg), E and [bend](References/S3_Corridor_Playtest_R04/natural_bend.jpg) |
| 48.98, 52.87, 56.28 | 23.78 | Three automatic page starts, no input |
| 61.29, 62.15 | 23.78 | [Return](References/S3_Corridor_Playtest_R04/natural_return.jpg), E again, G opens [Relics](References/S3_Corridor_Playtest_R04/natural_relics.jpg) with one cross and one pin |
| 66.19–71.02 | 30.27 → 37.69 | [Second gap](References/S3_Corridor_Playtest_R04/natural_wide.jpg), grounded [ending](References/S3_Corridor_Playtest_R04/natural_end.jpg), release then E, [MainMenu](References/S3_Corridor_Playtest_R04/natural_menu.jpg) |

The original fixed camera sees only part of the five-site route at entry. The log distinguishes the animated sites from the painted ones. Light components enable above the existing .001 intensity cutoff, 3–8 ms after the first positive plume scale in this pass. The same music source −36788 progressed from sample 194745 on the threshold to 1068748 at release and 1191993 before D. Release showed a single player, camera, global light and listener, five fire rigs and five lights, curtain zero, no sampled HUD leak. The two clues, five credited shamrocks and cross survived the handoff.

2,047 Game View frames with zero failed readbacks were mapped by capture time to 30 fps H.264. The longest sampling gap was 0.193 s. The stereo 48 kHz game mix includes 12,121 silent sample frames (0.253 s) bridging the listener change at the menu. AAC duration 71.015 s, video 71.033 s. Full decode succeeded. This is a review recording with timing preserved, including any repeated frames.

## Stable frame checks

Coordinates use the top-left of each output. Runtime logs use Unity bottom-left screen coordinates. U1 anchors are (0.46875, 0.384259) to (0.947917, 0.495370). U4 keeps (0.442708, 0.751852) to (0.921875, 0.862963). Both retain 920 × 120 boxes at reference size, 42 pt Fondamento, #EFE3C2 at full alpha, a 4 s hold and 0.4 s fades. The lower-right hint was 20 pt at 223/255. Memory 3 uses a (529, −223) offset from center at 45 pt.

| Page | 1920 × 1080 | 1280 × 720 | Check |
| --- | --- | --- | --- |
| U1 | [1360, 605](References/S3_Corridor_Playtest_R04/natural_sealed.jpg) | [907, 403](References/S3_Corridor_Playtest_R04/manual720sealed.png) | The stone sealed the way back. |
| U4 | [1310, 208](References/S3_Corridor_Playtest_R04/natural_firepage.jpg) | [873, 139](References/S3_Corridor_Playtest_R04/manual720firepage.png) | Then the stones lit up. |
| Silver pin | [960, 918](References/S3_Corridor_Playtest_R04/natural_memory1.jpg) | [640, 612](References/S3_Corridor_Playtest_R04/manual720memory1.png) | One petal was always shorter. Thin frame only here |
| Painting | [Full screen](References/S3_Corridor_Playtest_R04/natural_memory2.jpg) | [Full screen](References/S3_Corridor_Playtest_R04/manual720memory2.png) | Empty body, navigation visible |
| Wearing | [1489, 763](References/S3_Corridor_Playtest_R04/natural_memory3.jpg) | [993, 509](References/S3_Corridor_Playtest_R04/manual720memory3.png) | She liked it that way. One line |

## Other Editor routes

[1080p manual run](References/S3_Corridor_Playtest_R04/keys4.log) used 4b8c8f1, before the navigation underlay adjustment. Holding D for 0.87 s advanced U1 without a step. Holding E on U4 kept control locked past the final ignition until release at age 1.95. At x 2.70 the warm contribution was 0.24 on backtrack and reached zero further away. The clock kept advancing. No second pulse or replay on standing, turning or moving.

[Same-camera comparison](References/S3_Corridor_Playtest_R04/Walls.png) shows R03 left and R04 right. For these views only, the review helper placed the body directly and waited for grounding. Camera Y was 2.70 in both versions. All jumps and standing checks in the manual route used movement input.

| Span | Matched frames | Land and wait | Exits |
| --- | --- | --- | --- |
| 15.4–16.8, camera 14.45 | [Before](References/S3_Corridor_Playtest_R04/before4gap1.png) · [After](References/S3_Corridor_Playtest_R04/final4gap1.png) | [Flash](References/S3_Corridor_Playtest_R04/keys4slab1.png) for 0.560 s, [standing](References/S3_Corridor_Playtest_R04/keys4rest.png) at (16.03, −1.32), no rim | Left x 12.24, right x 19.80 |
| 31–33.6, camera 28.80 | [Before](References/S3_Corridor_Playtest_R04/before4gap2.png) · [After](References/S3_Corridor_Playtest_R04/final4gap2.png) | [Flash](References/S3_Corridor_Playtest_R04/keys4slab2.png) for 0.561 s, [standing](References/S3_Corridor_Playtest_R04/keys4rest2.png) at (32.23, −1.60), no rim | Right x 36.48, left x 27.95 |

The full slab stayed hidden. Each of four landings produced one edge flash. The second eastbound jump from the first slab began while its new flash was fading. [Missing the pin](References/S3_Corridor_Playtest_R04/keys4missed.png) at x 37.83 did not end play. Backtracked to x 23.81, picked it up, pressed Esc on memory 1 and pressed E again on return. [Both relics](References/S3_Corridor_Playtest_R04/keys4relics.png) remained single entries after reopening. Held E at x 37.65 for 0.92 s, then released and pressed again to leave. The menu had no corridor lights. Enter started the prologue. After Esc, [Village](References/S3_Corridor_Playtest_R04/keys4restart.png) had a fresh state, zero shamrocks and neither relic, clue or learned pulse.

In the [720p direct corridor run](References/S3_Corridor_Playtest_R04/manual720.log), E advanced all three pages separately. One pin was retained alongside the cross at x 23.75 with controls restored. [Side-by-side stable frames](References/S3_Corridor_Playtest_R04/Pages.jpg) show 1080p on the left and 720p on the right. The hint on the sketchbook is now outlined. Both resolutions show one-line body text and the frame only on the first memory.

Five independent direct-entry 720p runs exercised Escape during [U1 fade-out](References/S3_Corridor_Playtest_R04/skipU1.log) at alpha .843, [pulse](References/S3_Corridor_Playtest_R04/skipPulse.log), [U4](References/S3_Corridor_Playtest_R04/skipU4.log) at alpha 1, [U4 return fade](References/S3_Corridor_Playtest_R04/skipReturn.log) at alpha .749 and [live ignition](References/S3_Corridor_Playtest_R04/skipLive.log) at age .292. All reached the same closed-door position (0.72, 3.17), sunlight off, five lights, .44 chest glow, right-facing stance, curtain zero, HUD restored and story unloaded. Each moved to x 5.84 with no lock.

## Compile, evidence and limits

Unity 6000.3.24f1 completed compilation and all original Editor routes. Two CLI eval calls during domain reload returned HTTP 400. Retrying after compilation succeeded. The gap positioning helper had an unused-field diagnostic in the temporary script. Editor.log bytes [383671, 454385) contained no project compiler errors or warnings. Console cursor 14 started with zero errors and two warnings. It ended at 16 with zero errors and four warnings. Both new events repeated the pre-existing Unity Account API timeout. No gameplay exception appeared.

[Code and asset SHA-256](References/S3_Corridor_Playtest_R04/Implementation.sha256) · [Evidence manifest](References/S3_Corridor_Playtest_R04/Evidence.sha256) · [Console baseline](References/S3_Corridor_Playtest_R04/Console-start.json) · [New entries](References/S3_Corridor_Playtest_R04/Console-events.json) · [Final Console](References/S3_Corridor_Playtest_R04/Console.json) · [Editor log excerpt](References/S3_Corridor_Playtest_R04/Editor.txt)

Evidence is local to this workstation. The checkout keeps the report, text records and hashes. MP4, screenshots and detailed session logs remain in the local evidence folder. The original MainMenu was restored in stopped Edit Mode at 1920 × 1080.

No physical keyboard, mouse, controller, standalone player or full Chapter 1 traversal was tested. Inventory playback was exercised on separate adventures. The game offers no second pickup in the same run. Owner confirmation remains open for the two compositions, recess depth and jump feel, memory pacing, ignition cue and overall mix.
