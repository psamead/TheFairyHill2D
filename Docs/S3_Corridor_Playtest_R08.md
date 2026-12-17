# Forest and corridor R08 · 18 December 2026

Received 18 December 2026 at 03:11 CST (UTC+8) on main 7d0ba2fe65a4235f7419c658ffae7270ef288778. Original Editor stopped with one saved MainMenu. Console cursor 73, zero errors, zero warnings, one log. Scope covers five collectible fires, independent run totals, a single two-way resource readout, the moving stone surface and the three hairpin frames. Original Editor review planned at 1080p and 720p. No Git or LFS publication.

The initial index was empty. 523 status lines included existing AGENTS, menu and builder, Core, opening data, font, VillageGate, context and R07 report edits plus untracked inputs and other work. Preserve all of them. No prior S3 scene, gameplay target or hairpin diff.

## Delivery status

Original Editor work finished on 18 December at 03:22 CST. Local main commits f532b3b (receipt) and 5e712ef (implementation and art) precede the documentation checkpoint. No Git or LFS push. The input set and recordings stay on the workstation. See the dedicated return folder's 00_Received.md for intake and 01_Delivery.md for the verified delivery inventory. No edits to other design records.

The 18 December R08 brief supersedes the earlier corridor tasks. [Intake](References/S3_Corridor_Playtest_R08/Intake.csv) records 15 staged files and 11 existing references matched against the manifest **before** changing replay. Reviewed references 01–07, both pages of 08 and both local rule files. No reference sheet, PDF, shared path or review image is a runtime dependency. No existing art, GUID or meta was removed. No rebuild, Core save, cross charge, spending, new persistence, input change, music edit or permanent extra grass.

## Implementation

- GameState owns two sets of (scene path, point name or authored ID). A successful insertion sets the front type and credits one immediately. ShamrockLight still flies for 0.25 s. Its completion cannot steal priority from a later pickup. The counts expire with Core. Keep Fire 1 through Fire 5 unique and stable when editing the layout.
- S3CorridorLights binds S3FirePickup at runtime to the five existing light roots at x 4.7, 12.6, 19, 28.6 and 35.5. Each 1.05 × 4 trigger is centered at the flame, reaching the floor and jump path. Entry and stay require Niamh, full ignition, released gameplay and no pause. The zone disables immediately. The plume and sparks flare then shrink in 0.32 s. A claimed point restores without a plume and retains 32% ambient intensity. S3FloatingFire, authored light timings, Q and all sound references remain intact.
- ChapterHUD retains the earlier clover until S3 supplies the existing Wisp. A single 46-point label keeps its font, colors, outline, anchor and spacing. The rear icon moves 30 left and 27 down at 65% scale and 45% opacity. Opposed arcs travel over 0.35 s and retrace on reversal. At halfway, depth order and digit ownership change together. The count pulses for 0.23 s on a changed value. Pausing hides the group and suspends the flip. Repeated pickups of the front type leave it in place.
- Used the interior of Gate/S3_gate_slab_r01_U3_download_v1.png, top-left (350,830), 1426 × 4968, saved as Art/Backgrounds/S3_TombCorridor/GateStone_R08.png under Assets/_Project. U1 stays an alternative. Equal XY scale 0.13043478 retains the 1.86 × 6.48 world face. The moving face keeps the lit material, mask interaction and sorting. Slab.png still supplies the mask and open doorway. The scene diff contains the visible sprite and scale and the three story references only.
- Art/Storyboards/S3_Hairpin_Memory has exact copies of S3_HM_01_Relic_R08.png (960 × 480 RGBA32), S3_HM_02_Painting_R08.png and S3_HM_03_Wearing_R08.png (both 5824 × 3264 RGB24). These and the gate use Single Sprite, Full Rect, max 8192, no mipmaps and uncompressed textures. [Import readback](References/S3_Corridor_Playtest_R08/SpriteImport.txt). TombCorridorBuilder and TombCorridorSequence use the new images. Acquisition uses its own fitted 0.48 scale card. S3_HairpinReplay.asset keeps only HM02 and HM03. Floor Hairpin, glint, bag thumbnails, English lines, framing and navigation remain in place.

## Original Editor evidence

Unity 6000.3.24f1 compiled with compilationFailed false. Closed in Edit Mode on the original single clean MainMenu, original Game View index 23 restored. Console cursor 73 → 75, totals 0/0/1 → 1/1/1 for errors, warnings and logs. The Editor command bridge reported a 5000 ms main thread timeout during first import. The assets arrived and subsequent import readback, scene save and Play Mode succeeded. The warning concerned Account API availability. No gameplay exception or project compiler error observed. A first 720p review sent movement before S2 released input and was stopped. Its temporary driver also had an unused capture flag. The completed repeat waited for free exploration.

All runs used the original project, queued Input System keyboard states and raycast uGUI clicks. No physical key or mouse claim. Each started in S2 with prior cross, pulse, cleared wall and iron memory progression supplied for review. No resource count, last type, pickup result or HUD value was assigned by the review scripts. A/D, Shift, Space, E, G and Esc drove the routes. The staged runs invoked the chapter loader directly for scene changes. All temporary objects vanished on stopping Play Mode.

[Counts](References/S3_Corridor_Playtest_R08/Counts.csv) gives before and after, scene ID, temporary status, contact position and target front, rear and label. [Display](References/S3_Corridor_Playtest_R08/Display.csv) samples the actual layer order and shared label on changes, including pause transitions. A hidden HUD has a blank label column. Display may trail contact until halfway through the arc. Movie times are seconds from recording start. Check720 uses elapsed time from the review sampling start. The first number in each Events file is time since driver start. Snap, claim and display records include independent capture times.

### [Corridor_R08.mp4](References/S3_Corridor_Playtest_R08/Corridor_R08.mp4)

| Seconds | Normal route |
|---|---|
| 0–23.72 | Five S2 pickups, both observations, natural threshold and handoff. |
| 25.30–25.39 | [Moving stone](References/S3_Corridor_Playtest_R08/Corridor_GateMid.jpg), late travel and blackout. Full closure goes straight to black. [Closed live gate](References/S3_Corridor_Playtest_R08/Corridor_GateClosed.jpg) is the returned view at 48.07. |
| 26.49–45.27 | Seal, point and portrait, blue response, painted fires and live return. Five ignition starts at ages 0.002, 0.322, 0.641, 1.005 and 1.281. Last steady 1.631, first warmth 1.883. Zero fire credit during staging. One listener, camera and player at release. |
| 48.31 / 50.82 / 58.21 | Fire 1 on approach, 2 airborne, 3 on the jump from the narrow stone. |
| 60.82–74.58 | Short cue, [card](References/S3_Corridor_Playtest_R08/Corridor_HM01.jpg) at 63.10, [painting](References/S3_Corridor_Playtest_R08/Corridor_HM02.jpg) at 67.03 and [wearing](References/S3_Corridor_Playtest_R08/Corridor_HM03.jpg) at 70.42. Second E did not reopen the sequence. |
| 75.16–87 | Relics and Memories, replay 02 at 78.51 and 03 at 81.33. Paused at x 23.72 throughout, returned to Silver Hairpin selection with 5 grass and 3 fires. |
| 89.17–101.53 | Fire 4 then 5 at 97.41, fire stays in front at 5/5. Both stones held with resting visibility 0.24 and a frozen pause clock. Grounded exit x 37.60, y 0.21. No fall on this route. Menu unloaded corridor lights and GameState. |

### [ResourceFlip_R08.mp4](References/S3_Corridor_Playtest_R08/ResourceFlip_R08.mp4)

Five genuine S2 clovers, direct S3 load, Esc opening skip. Six unsaved copies of the production ShamrockLight were activated with unique R08_TEMP IDs at x 15.98, 21.43, 22.67, 23.88, 25.20 and 28.94. Movement triggered their real colliders.

| Seconds | Shamrocks / fire | Result |
|---|---|---|
| 6.67 | 5 / 0 | Five lit after skip. Clover 5 still in front. |
| 6.91–10.48 | 5 / 1 | [First flip](References/S3_Corridor_Playtest_R08/Flip_ToFireMiddle.jpg) to fire 1. Dwell, reverse to x 2.70 and recross without credit. |
| 11.79 | 5 / 2 | Fire 2 updates in place. |
| 13.29 | 6 / 2 | [Reverse flip](References/S3_Corridor_Playtest_R08/Flip_ToGrassMiddle.jpg) to clover 6 on narrow stone. |
| 15.23–17.53 | 6 / 3 | Fire 3. G interrupted the swap in midair. Position and clock held at (18.85,0.35) and 19.44232. One fire label 3 after resume. |
| 18–20.16 | 10 / 3 | Four new clovers, [two digits](References/S3_Corridor_Playtest_R08/Flip_ten.jpg). |
| 20.553 / 20.652 | 10 / 4 then 11 / 4 | Fire 4 reversed before halfway. Clover 11 won, no stray second number. |
| 24.07 | 11 / 5 | Fifth fire took the front. |

### Return and evidence limits

At 1280 × 720 the same Core instance survived a level change during clover flight and another 0.07 s into taking Fire 1. [Equal counts](References/S3_Corridor_Playtest_R08/Check720_Equal.png) kept fire 1 in front. Crossing the old S2 point and returning through Fire 1 left totals 1/1, plume scale zero and residual light 0.295. Nine temporary clovers along x 6.25–9.69 gave [clover 10](References/S3_Corridor_Playtest_R08/Check720_Ten.png). For this secondary check only, the player was placed near the pin after the count check. E advanced from card to painting and Esc skipped. S2 replay advanced and skipped with no credit. S3 re-entry kept the pin inactive at 10/1.

Real-time Game View capture with the game listener, H.264 30 fps and AAC 48 kHz stereo. Held last sample between frames, longest intervals 0.142 and 0.161 s. No failed readbacks. Capture synchronization placed 192 ms of the menu listener gap into the first film's silent scene change and padded the second film's silent transition by 189 ms. No speed change or replacement audio. [Decode checks](References/S3_Corridor_Playtest_R08/MediaCheck.txt) passed. High-pass normalized correlation against the original pickup sound found one strong peak at 60.821 s (0.977), none during replay. CuePeaks lists candidate correlations, including incidental matches. It cannot establish listening quality or independently isolate every soft stone sound.

Owner visual, feel and listening approval remains open, including the gate under warm light, flip readability and two composed shots. No physical-device or standalone build, automated suite, copy project or exhaustive right-edge stress pass. Evidence hashes are in [SHA256SUMS.txt](References/S3_Corridor_Playtest_R08/SHA256SUMS.txt).
