# S2 Playtest R09 · Forest exit and clue inspections

12 December 2026 · Windows Editor 6000.3.24f1 · TheFairyHill2D

**Owner decision.** At x = 23.65 the back-facing cloak covers the three spirals for the 2.4-second read. A step to either side exposes the carving. Niamh turns at her current position, so the player retains control of this framing. Please judge whether the center overlap is acceptable. The comparisons show left, center and right, with the restored side poses underneath. [1080p comparison](References/S2_Playtest_R09/Pose_comparison_1920.png) · [720p comparison](References/S2_Playtest_R09/Pose_comparison_1280.png)

## Forest exit

The [S2 approach playlist](../Assets/_Project/Data/Storyboards/S2_TombApproach_v8.asset) now contains just `01_ForestEdge`. “Niamh followed the path out of the woods.” keeps its existing placement, size 30 and 3.6-second duration. The [old tomb-door painting](../Assets/_Project/Art/Storyboards/S2_Tomb_Approach/S2_Tomb_Approach_02_TombDoor.png) remains archived. The Chapter II cover follows the forest edge and fades into the grounded slope start at (4.80, −0.26).

The three routes each loaded and unloaded the approach once, displayed one cover, and arrived at the same spawn with one Forest pickup. The picture faded through black into the cover. Forest music reached zero before the cover appeared. The existing loader started its natural two-second fade about 1.62 seconds into the single page and shortened it for early exits.

| Real-speed recording | Forest page elapsed at exit | Forest gain first fell → stopped | Cover appeared | Grounded arrival check |
| --- | ---: | ---: | ---: | ---: |
| [Natural · 1080p](References/S2_Playtest_R09/Natural.mp4) | 3.602 s | 3.429 → 5.415 s | 6.287 s | 9.768 s |
| [Enter · 720p](References/S2_Playtest_R09/Advance.mp4) | 0.826 s | 2.677 → 3.073 s | 3.511 s | 6.943 s |
| [Esc · 1080p](References/S2_Playtest_R09/Escape.mp4) | 1.069 s | 2.959 → 3.291 s | 3.752 s | 7.187 s |

Only the first timing column uses the story clock. The remaining columns use elapsed recording time. Esc was checked through arrival. The natural and Enter runs continued through the S3 ending.

[Single forest page](References/S2_Playtest_R09/Forest_Natural_1920.png) · [Chapter II cover](References/S2_Playtest_R09/Cover_Natural_1920.png) · [Foot of the slope](References/S2_Playtest_R09/Slope_Natural_1920.png)

## Stone pose and restoration

The original [U2 cutout](../Assets/_Project/Resources/Niamh/StoneInspectionBack.png) is 2526 × 4526. Its SHA-256 matched the source, `6092691334A7DABF2D1092414EE7056D43DC4074716375B114DD4E140A2624DD`. Unity imported one 286 × 512 sprite with bilinear filtering, alpha transparency, uncompressed texture data and a bottom pivot at 56% across. It shares the rig’s sorting layer and material. Its measured world height was 2.10 units, about 210 px at 1080p and 140 px at 720p. The pose bottom and player origin were both at y = 1.305.

The [marker](../Assets/_Project/Scripts/Gameplay/TombEntranceMarker.cs) supplies its actual X to the [inspection routine](../Assets/_Project/Scripts/Gameplay/TombEntranceSequence.cs). The [v8 presentation](../Assets/_Project/Scripts/Gameplay/NiamhMotionV8Presentation.cs) accounts for the parent’s flip. Within 0.06 units of center it retains the entry direction to avoid a turn caused by a small physics step. The pose shows with “Three spirals are cut into the stone.” and hides with that caption. The first read revealed the tracks and played the chime before Note 1 appeared. Repeats turned again with no second chime. The saved renderer states, facing and X were restored. Holding E kept movement locked until release. Walking and running resumed afterward.

| Position | 1920 × 1080 | 1280 × 720 | Result |
| --- | --- | --- | --- |
| Left | [22.641](References/S2_Playtest_R09/Stone_Left_1920.png) | [22.641](References/S2_Playtest_R09/Stone_Left_1280.png) | Original sprite, carving visible to the right |
| Center | [23.653](References/S2_Playtest_R09/Stone_Center_1920.png) | [23.653](References/S2_Playtest_R09/Stone_Center_1280.png) | Entered facing right, carving hidden |
| Right | [24.755](References/S2_Playtest_R09/Stone_Right_1920.png) | [24.755](References/S2_Playtest_R09/Stone_Right_1280.png) | Mirrored sprite, carving visible to the left |

At 720p, disabling the sequence during a repeated read cleared the pose, caption and lock. After re-enabling the sequence, reading at x = 23.651 from the right retained the leftward facing. [Interrupted read](References/S2_Playtest_R09/Stone_Interrupt_1280.png) · [Restored rig](References/S2_Playtest_R09/Restored_Interrupt_1280.png) · [Reverse approach](References/S2_Playtest_R09/Stone_CenterFromRight_1280.png)

## Shoeprint timing

`FlashTracks` uses the original normalized brightness curve and outline over two seconds. “Small shoeprints lead inside.” appeared first. Niamh stood upright during the glow, then bent sideways over the prints and straightened. The second Note was set at recovery. Times below are seconds from the beginning of each recording. Sampling once per rendered frame accounts for millisecond differences.

| Run | Caption | Glow on | Glow off | Glow duration | Bend start | Caption off | Control back |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Natural, 1080p | 27.881 | 28.535 | 30.534 | 1.999 | 30.534 | 32.936 | 32.937 |
| Enter, 720p | 29.152 | 29.804 | 31.803 | 1.999 | 31.804 | 34.209 | 34.209 |
| 720p repeat with E held | 35.098 | 35.753 | 37.749 | 1.997 | 37.750 | 40.153 | 40.610 |

Each first inspection measured 5.056 seconds from caption to recovery. On the repeat, the pose and caption ended at 5.055 seconds. The lock lasted until E was released, with no automatic second investigation.

[1080p glow](References/S2_Playtest_R09/Glow_1920.png) · [1080p bend](References/S2_Playtest_R09/Bend_1920.png) · [720p glow](References/S2_Playtest_R09/Glow_1280.png) · [720p bend](References/S2_Playtest_R09/Bend_1280.png)

## Adventure state

Both full runs started in the Forest. An Editor review driver positioned Niamh at x = 45.7 and supplied the learned-pulse flag after she collected the iron cross. Keyboard input collected Forest shamrock 09, used Q at the wall and crossed the normal east exit. The recordings begin on the cleared path. The driver used keyboard input for movement and investigations and invoked the Note tab’s click event after opening the satchel with G.

Forest 09 carried into S2 as a balance of 1. Collecting S2 IDs 05, 01, 02, 03 and 04 raised it to 6. With only the stone Note, walking past x = 32 left the door closed. After the shoeprint investigation, both illustrations and captions were present. Crossing then played “A cold light shone beneath the hill.” over the v3 green-light video, followed by the v7 corridor still. The corridor score played on both shots. Both Note flags, all six scene-qualified claims and the balance of 6 survived to the preview ending. Fresh E returned to MainMenu. [First Note](References/S2_Playtest_R09/Notes_1_1920.png) · [Both illustrated Notes](References/S2_Playtest_R09/Notes_2_1920.png) · [S3 exterior](References/S2_Playtest_R09/Threshold_1_1920.png) · [Corridor](References/S2_Playtest_R09/Threshold_2_1920.png) · [Ending](References/S2_Playtest_R09/Ending_1920.png)


## Verification and limits

The local baseline was main at 454a8a2 with a scoped checkpoint at 576e085. The existing local Core walk speed was 2.3. This pass changed the S2 playlist, marker, sequence and v8 presentation, and added the back sprite and its import metadata. The saved scene, interaction radius, physics, camera framing, stone placement and S3 media match the incoming checkout.

Unity compiled successfully and returned to a clean MainMenu in Edit Mode. The Console retained one exception from a temporary review driver during setup when the Game View lacked keyboard focus. After focus was restored, the three completed runs added no errors. Console warnings covered the Editor account connection and the existing Windows decoder fallback for unspecified S3 video color primaries. The decoder also logged timestamp correction.

All three MP4s decoded end to end with non-silent stereo AAC and 30 fps H.264 video. Frames follow capture timestamps at real speed. Some frames repeat during screenshot capture, with a maximum capture gap of 0.264 seconds. All 43 PNGs passed file verification. The logs reset their time origin at the recording line and continue past capture to record menu return on the two full runs. [Event logs and frame timestamps](References/S2_Playtest_R09/Play_Mode_traces.zip)

Owner review of the overlap, pose and sound remains open. The run from the beginning of Chapter I, a standalone build, physical keyboard testing by the owner and other aspect ratios remain unverified.
