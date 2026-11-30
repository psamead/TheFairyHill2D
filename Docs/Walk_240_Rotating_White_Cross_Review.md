# Walk speed 2.40 and rotating white impact cross

30 November 2026. Captured in Unity 6000.3.24f1 using scripted keyboard input through the normal player controller. Owner visual review is pending.

## Village

[Village recording, 60 fps](References/Walk_240_Rotating_White_Cross/Village.mp4). At 0.25 s D starts a 5.60-unit/s run. At 0.67 s left Shift selects Walk at 2.40. Releasing it at 2.03 s restores Run. The reverse-direction trial at 2.55 s uses right Shift. The same near-boot edge moved 0.480 units over the paving in the 0.817–1.017 s stance sample, down from 0.510 at 2.55. Forward slip remains. The existing animation cadence and 0.20-second landing recovery carry over.

At 6.25 s the capture positions Niamh beside the tall wall for a repeatable approach. She jumps under player control, releases direction, and stands grounded at (18.649, 1.692). At rest the visible boot bottoms were at y=1.694, about 0.007 units above the box top. At 8.35 s her center reaches x=20.233 at the edge (box ends at x=20.226). At 8.37 s she is descending at x=20.281. There was no sustained invisible ledge. The hand-tuned scene and matching layout retain offset (2.0096788, 0.84369564) and size (2.8335285, 1.6873913).

## Forest

[Forest recording, 40 fps](References/Walk_240_Rotating_White_Cross/Forest.mp4) · [Three timestamped crops of the same impact](References/Walk_240_Rotating_White_Cross/Impact.jpg). The forest also loaded walk 2.40 and run 5.60. The narrow white strokes and wider star arms share the same rotated shader coordinates, center and angular speed (1.65 rad/s). The contact sprite draws both. Smoke and sparks begin with dissolution. The separate iron-cross hint stars belong to the pickup.

The source matched the hand anchor on contact. The beam hit (56.321, 6.038) at 1.625 s, expanded and contracted, and held for 3.000 s before dissolution at 4.625 s. The collider opened at 6.550 s and the player reached x=59.528 at the exit.

## Files and verification

PlayerController2D.cs sets the default walking speed. Core_Persistent.unity supplies the serialized speed to both scenes. FirstIronPulse.shader adds the narrow white core on each rotating arm. The publication includes the village scene and builder layout and the Chapter 1 assets and scripts used on the recorded menu-to-forest route.

Script compilation passed and Unity reported no current error on the impact shader. The final Console counted three errors and five warnings. The tooling log included an unavailable refresh command and two capture errors when an earlier recording was interrupted on leaving Play Mode. The completed village and forest MP4s decoded end to end at 1280 × 720 with stereo game audio.
