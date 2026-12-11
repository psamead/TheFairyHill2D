# S3 Threshold Story R01

On 2026-12-12, the S2 doorway played the exterior loop and corridor still in Unity 6000.3.24f1. Natural playback, manual advance and Esc during the dissolve each reached the existing preview ending once. A fresh E returned to MainMenu in all three runs. The feature compiled and ran in the Windows Editor. Owner visual and listening approval is pending. [Natural playback with game audio](References/S3_Threshold_Story_R01/Natural.mp4)

## Doorway and scene ownership

[TombEntranceSequence.cs](../Assets/_Project/Scripts/Gameplay/TombEntranceSequence.cs) keeps the existing marked-stone and tracks gate. On a successful crossing it takes the input lock, fades out the exterior over 0.9 seconds, and loads [Ch2_S3_ThresholdStory](../Assets/Scenes/Ch2_S3_ThresholdStory.unity) additively. Keeping S2 and Core loaded preserves both Notes and the shamrock claims. The threshold scene owns both pictures, their captions and the corridor score. Its canvas hides the gameplay HUD. The existing Core retains the gameplay camera and listener. [Runtime Hierarchy screenshot](References/S3_Threshold_Story_R01/Story_Hierarchy.png) · [Component tree](References/S3_Threshold_Story_R01/Story_hierarchy.txt)

The shared [OpeningSequencePlayer](../Assets/_Project/Scripts/Gameplay/OpeningSequencePlayer.cs) now accepts an optional opening video. It waits under black for a decoded frame, plays the loop beneath the caption and dissolves it into the still. A ten-second decoder timeout can advance to the still. That fallback was not exercised. The [story data](../Assets/_Project/Data/Storyboards/S3_Threshold_R01.asset) sets the captions, timing and music. The new scene is enabled at build index 9. [Build Settings](../ProjectSettings/EditorBuildSettings.asset)

The story fades picture and score to black and signals completion. S2 unloads it and shows “Beyond the threshold / End of this preview” on the original black ending. After all held navigation inputs are released, a fresh E returns to the menu. Playable content ends at this screen. [Ending screenshot](References/S3_Threshold_Story_R01/Preview_ending.png) · [Scene lists after exit](References/S3_Threshold_Story_R01/Scenes_after_story.txt)

## Artwork and caption checks

Both runtime originals matched the supplied design drop byte for byte by SHA-256. Unity draws the caption and bottom-right navigation once each over the text-free art. Stable Game View captures were compared to the exterior v4 and corridor r05 caption references. Both captions fit on one line and the full 16:9 frame is visible.

| Shot | Stable caption and measured center from top left | 1920 × 1080 | 1280 × 720 |
| --- | --- | --- | --- |
| Exterior v3 | “A cold light shone beneath the hill.” Center at 21.6% across and 20.4% down | [415, 220](References/S3_Threshold_Story_R01/Page_01_1920.png) | [276, 147](References/S3_Threshold_Story_R01/Page_01_1280.png) |
| Corridor v7 | “Her footsteps echoed down the passage.” Center on the right stone ledge | [1380, 366](References/S3_Threshold_Story_R01/Page_02_1920.png) | [920, 244](References/S3_Threshold_Story_R01/Page_02_1280.png) |

Both pages use Fondamento at reference size 36 with pale gold `#EFE3C2FF` and the shared underlay. “ANY KEY — NEXT · ESC — SKIP” uses reference size 20 and `#EFE3C2DF`. Each shot is allotted 4.4 seconds, including 0.4 seconds for its entrance.

- [Exterior MP4](../Assets/_Project/Art/Storyboards/S3_Threshold/S3_01_Threshold_Exterior_v3.mp4) has 58 silent H.264 frames at 1280 × 720 and 24 fps. Unity loops it at 1×. The green light is in the source footage. File SHA-256 is `4FE9FAF1AC9C09FC87A867EE54167EDC3E14041D12878E0A8C89DAF5D443C9F8`.
- [Corridor PNG](../Assets/_Project/Art/Storyboards/S3_Threshold/S3_02_Tomb_Corridor_v7.png) is the full 2560 × 1440 hand-corrected drawing, imported as one sprite. File SHA-256 is `3EA840ADC6888BF653DC3569B1E67083DD09CCC4B19CA37DCC6346A00E04A403`.

## Play Mode routes

Each run began in S2 with the Iron Cross supplied to make the satchel available. Keyboard movement collected five shamrocks. Crossing with zero Notes and crossing after reading only the stone both left the player in S2. Inspecting the tracks after the stone produced the second Note and enabled passage. On the natural route the satchel was also checked at one and two Notes. Before success the HUD read 5 and no S2 pickups remained. After the story, both Note flags, the balance of 5 and all five individual pickup claims were present on every route. [Satchel before entry](References/S3_Threshold_Story_R01/Notes_before_door.png)

| Route | Input and observed result | Evidence |
| --- | --- | --- |
| Natural, 1080p | Held D through the doorway. Exterior and corridor advanced on time. Story unloaded at 10.89 s. | [Natural.mp4](References/S3_Threshold_Story_R01/Natural.mp4) |
| Manual, 720p | Enter advanced the exterior. Held E advanced the final shot at 3.41 s. Story unloaded at 3.82 s and the ending stayed up with E held. | [Manual.mp4](References/S3_Threshold_Story_R01/Manual.mp4) |
| Esc during dissolve, 1080p | Pressed Esc 0.123 s into the corridor dissolve. The dissolve finished, the story completed once and unloaded at 6.79 s. | [Escape.mp4](References/S3_Threshold_Story_R01/Escape.mp4) |

Times in the table start with the recording just before the successful crossing. During the story, movement stayed locked at x = 30.891 despite held D. The HUD was hidden on both stable shots. Each run registered one story load, one completion, one unload and one appearance of the ending. Holding input for another 0.55 seconds and then releasing it left the ending visible. The captures end there. The event logs continue through the fresh E press to MainMenu and its playing menu score. [Route logs, per-frame traces and capture counts](References/S3_Threshold_Story_R01/Play_Mode_traces.zip)

## Loop, audio and Console

At the first sampled reduction in black opacity, Unity already reported a valid exterior frame in all three runs. Natural playback crossed frame 57 → 0 at 4.062 s. Five recorded frames around that seam had mean luma between 92.72 and 92.73 on a 0–255 scale. The footage held its composition and showed no black flash at the wrap. The loop wrapped again 2.418 seconds later during the dissolve.

The exterior music faded out before the corridor score began. On the natural route, the last playing exterior sample was observed at 1.509 s and the corridor source was playing by 1.673 s. [Threshold of the Cairn](../Assets/_Project/Audio/Music/Chapter_II/S3_TombCorridor_BGM_v1_loop.ogg) fades up to gain 0.30 over 1.5 seconds. Its playback samples advanced across the picture change with zero backward jumps on all three routes, including manual advance. Completion fades out the score over 0.4 seconds. After the fresh E, the only playing clip observed was `MENU_BGM_v1_loop`.

All three recordings decoded end to end as 30 fps H.264 with a non-silent stereo AAC mix. Frame selection uses elapsed capture time to preserve real speed. The four stable PNGs were verified at their stated resolutions.

The final Editor reported successful script compilation. The three validation routes produced zero new Console errors or exceptions. Windows Media Foundation reported timestamp correction and warned that the exterior source has unspecified color primaries, so the decoder used its default. The Editor also logged an account-connectivity warning. The supplied media was retained. The stopped Editor was restored to the saved MainMenu scene.

**Pending review.** The owner can judge the green-light seam, caption legibility and music balance in the recordings or by playing the doorway. A standalone build, other video backends and a fresh full-game run from the opening menu were not tested in this pass.

## Git and LFS closeout · 2026-12-12

**Published revision.** GitHub `origin/main` fast-forwarded from `d1fdc708c03ed1fee352c7af5915f5617ba85be0` to `2f9e74410bbe9cd88325d70778ff9f7359af5127`. A fresh `git ls-remote` confirmed that implementation SHA before this documentation follow-up. Its four intervening local checkpoint commits all had the starting remote tree. GitHub’s tree API returned matching blob IDs for all 154 paths in the delivery and matching sizes for all 45 media and archive files. The first Git upload lost its TLS connection before the branch moved. An HTTP/1.1 retry succeeded. [Published implementation and evidence](https://github.com/psamead/TheFairyHill2D/commit/2f9e74410bbe9cd88325d70778ff9f7359af5127)

**Cross-round dependencies.** The delivery includes the S2 scene, builder, active layout and painted layers, both clue Notes, shamrock persistence, the Core HUD bindings, and the forest exit. The shared loader and story player also use the forest-entry, Iron Pulse memory and tomb-approach scenes. Their scripts, data, artwork, audio and Unity metadata are present. The staged tree contained all 160 project assets enumerated by Unity for the seven route scenes and satchel prefab, plus the reviewed script and builder dependencies. All ten enabled build-scene paths matched their registered GUIDs, and all 22 original handoff links resolved in the delivery.

**Media storage.** The repository attributes define byte-preservation rules for two older reference folders. All 45 scoped PNG, MP4, OGG and ZIP files returned an unspecified Git filter. Their committed blobs matched the on-disk bytes (70,187,601 bytes total). Both S3 runtime originals matched the design drop, and all 13 evidence files matched the design handoff. Git LFS reported zero pointers and zero local objects. Pointer and object integrity checks passed. The dry run and actual `git lfs push origin main` completed with zero objects to upload. Git transferred the media under the existing rules.

**Retained locally.** Earlier review folders, superseded S2 artwork and layout, menu Settings artwork and builder changes, the Village gate audio edit, project guidance edits and generated TMP font-atlas changes remain in the working tree. Only the two shamrock HUD bindings were staged from Core. The local walk-speed override (2.3 versus the published 2.4) remains a difference from the tested checkout. The published story font already includes every character in the S3 captions and navigation. No missing route dependency or merge conflict was identified. This closeout checked the published file tree. The Play Mode evidence above comes from the implementation pass.
