# S2 Playtest R10 · Reading the stone and following the tracks

12 December 2026 · TheFairyHill2D · Windows Editor 6000.3.24f1

Both routes reached the preview ending with two illustrated Notes, a balance of five and all five S2 pickup IDs credited. The gold pulse stayed visible through the bend and began fading when Niamh stood up. The centered cloak still hides the carving. Please review that overlap and the softness of the new grass against the surrounding verge. [1080p recording](References/S2_Playtest_R10/Natural.mp4) · [720p recording](References/S2_Playtest_R10/Advance.mp4) · [Event logs and capture timestamps](References/S2_Playtest_R10/Play_Mode_traces.zip)

## Stone inspection

The [v8 presentation](../Assets/_Project/Scripts/Gameplay/NiamhMotionV8Presentation.cs) chooses the [straight rear sprite](../Assets/_Project/Resources/Niamh/StoneInspectionCenter.png) once at interaction start for offsets up to and including 0.25 units from the marker. At x = 23.65 this covers 23.40 through 23.90. It cancels the parent flip in the center and points the R09 angled sprite toward the stone outside that band. The cleaned 432 × 700 source has 684 visible rows. A pivot of (0.48, 0.01) and 2.10 units of painted height put the boots at the standing position. The transparent canvas extends about 0.0215 units below the feet. [1080p pose and restoration](References/S2_Playtest_R10/Pose_comparison_1920.png) · [720p pose and restoration](References/S2_Playtest_R10/Pose_comparison_1280.png)

| Position | 1920 × 1080 measured X | 1280 × 720 measured X |
| --- | --- | --- |
| Left | [22.6400 · angled](References/S2_Playtest_R10/Stone_Left_1920.png) | [22.6343 · angled](References/S2_Playtest_R10/Stone_Left_1280.png) |
| Outside left edge | [23.3300 · angled](References/S2_Playtest_R10/Stone_JustLeft_1920.png) | [23.3243 · angled](References/S2_Playtest_R10/Stone_JustLeft_1280.png) |
| Near 23.50 | [23.5140 · straight](References/S2_Playtest_R10/Stone_Center_1920.png) | [23.5083 · straight](References/S2_Playtest_R10/Stone_Center_1280.png) |
| Inside right edge | [23.8360 · straight](References/S2_Playtest_R10/Stone_InsideRight_1920.png) | [23.8303 · straight](References/S2_Playtest_R10/Stone_InsideRight_1280.png) |
| Outside right edge | [23.9740 · angled](References/S2_Playtest_R10/Stone_JustRight_1920.png) | [23.9683 · angled](References/S2_Playtest_R10/Stone_JustRight_1280.png) |
| Right | [24.7400 · angled](References/S2_Playtest_R10/Stone_Right_1920.png) | [24.7343 · angled](References/S2_Playtest_R10/Stone_Right_1280.png) |
| Return from right | [23.6360 · straight](References/S2_Playtest_R10/Stone_CenterFromRight_1920.png) | [23.6763 · straight](References/S2_Playtest_R10/Stone_CenterFromRight_1280.png) |

On both runs, completed reads lasted about 2.4 seconds. Only the first read played the chime. Holding E kept movement locked until release. Disabling the sequence during a repeated center read restored the original parts and facing, cleared the caption and unlocked movement. The side positions expose the spirals. Close to the center band even an angled pose can obscure the design. [Interruption](References/S2_Playtest_R10/Stone_Interrupt_1920.png) · [Restoration](References/S2_Playtest_R10/Restored_Interrupt_1920.png)

## Shoeprint timing

The [inspection sequence](../Assets/_Project/Scripts/Gameplay/TombEntranceSequence.cs) starts the pulse 0.65 seconds after the caption, using elapsed time for the one-second peak spacing. Two seconds later the 2.4-second side bend begins. At the transition, measured alpha was about 0.35 and the renderer stayed enabled. The second Note and release check happen on recovery. The final 0.16-second fade runs independently of the input lock. A new glow replaces the previous timing state. Disabling the sequence immediately hides the glow.

Times are in seconds from each recording’s start. Recovery and fade start occur in the same update. The last two columns show elapsed durations. Screenshot capture and frame sampling can delay the first observation of a disabled renderer.

| Width | Glow starts | Bend starts | Upright / fade starts | Fully off | Pre-fade | Fade |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| 1920 | 36.445 | 38.447 | 40.845 | 41.028 | 4.400 | 0.183 |
| 1280 | 33.586 | 35.586 | 37.988 | 38.148 | 4.402 | 0.160 |
| 1280 repeat | 39.763 | 41.765 | 44.165 | 44.327 | 4.402 | 0.162 |

At 1080p, an interrupted glow cleared before the second Note was written. A fresh investigation then succeeded. At 720p, the repeated investigation ended with E held. The glow expired once and controls returned on release. [Standing glow](References/S2_Playtest_R10/Glow_1920.png) · [Glowing during bend](References/S2_Playtest_R10/Bend_1920.png) · [Upright recovery](References/S2_Playtest_R10/Recovered_1920.png) · [Held-key repeat](References/S2_Playtest_R10/Repeat_bend_1280.png)

## Slope crest

The [active layout](../Assets/_Project/Data/Layouts/S2_TombEntrance_layout_r03.json), [builder](../Assets/Editor/Chapter1/TombEntranceBuilder.cs) and [saved scene](../Assets/Scenes/Ch2_S2_TombEntrance.unity) place grass B at x = 18.22, bottom y ≈ 1.373 and width 2.25. It inherits the crest’s 1:1 motion, in front of the bank and behind the road and R05 shrubs. The original image uses a 0.88 renderer tint and a bilinear 64-pixel import to soften its fine dark strokes. The browser’s saturation filter was omitted. The only change to existing scene records is the new child link on the crest. The comparison frames briefly toggle that renderer during capture.

| View | 1080p | 720p |
| --- | --- | --- |
| Uphill | [with grass](References/S2_Playtest_R10/Uphill_1920.png) / [without](References/S2_Playtest_R10/Uphill_without_1920.png) | [with grass](References/S2_Playtest_R10/Uphill_1280.png) / [without](References/S2_Playtest_R10/Uphill_without_1280.png) |
| AtStone | [with grass](References/S2_Playtest_R10/AtStone_1920.png) / [without](References/S2_Playtest_R10/AtStone_without_1920.png) | [with grass](References/S2_Playtest_R10/AtStone_1280.png) / [without](References/S2_Playtest_R10/AtStone_without_1280.png) |
| Returning | [with grass](References/S2_Playtest_R10/Returning_1920.png) / [without](References/S2_Playtest_R10/Returning_without_1920.png) | [with grass](References/S2_Playtest_R10/Returning_1280.png) / [without](References/S2_Playtest_R10/Returning_without_1280.png) |

## Verification scope

The local R09 checkpoint is f4f9ba0. Both recordings started directly in S2 with the Iron Cross supplied to open the satchel. A temporary Editor driver sent keyboard input for movement and investigations and invoked the Note tab’s click handler. With only the stone read, movement past x = 32 failed to open the door. After both investigations, the five claimed points 01–05 and both Note flags survived the two S3 shots and appeared in the ending trace. The captures stop at the preview page. A fresh E returned to MainMenu. [First Note](References/S2_Playtest_R10/Notes_1_1920.png) · [Both Notes](References/S2_Playtest_R10/Notes_2_1920.png) · [Exterior](References/S2_Playtest_R10/Threshold_1_1920.png) · [Corridor](References/S2_Playtest_R10/Threshold_2_1920.png) · [Ending](References/S2_Playtest_R10/Ending_1920.png)

Unity compiled successfully and returned to the clean MainMenu scene in Edit Mode. The Console retained one Editor Pipeline timeout when the scene reload dialog interrupted the initial Play command. The completed runs produced no new gameplay exceptions. Other messages included the Editor account timeout and the known S3 Windows decoder timestamp correction and color-primaries warning. Both real-speed recordings decoded end to end with non-silent stereo AAC and 30 fps H.264. Capture timestamps preserve elapsed time, including repeated frames during screenshot capture.

The full route from Chapter I, standalone builds, other aspect ratios and a destructive rebuild of the working scene were outside this pass. Owner visual and audio acceptance is pending.
