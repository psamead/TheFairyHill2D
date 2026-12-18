# R09 · Corridor fire and forest FP02 · 19 December 2026

Received 03:43:50 CST (UTC+8) on main 1ff5dc683e75eb66ad6767e060f44aaaa71e4f54. Original Editor stopped on one saved MainMenu. Console cursor 80 with zero errors, three warnings and zero logs. Scope covers the live and rear fire icons, pickup feedback and FP02 v3.

Read the final section “R09 发布授权”. First deliver the verified Unity report and evidence with 01_Delivery.md last. Next fast-forward Unity main through the normal hook and return 02_Git.md. After remote verification, archive the remaining LFS media and return 03_LFS.md. No advance uploads or design repository Git operations.

525 status lines, empty index. Protect existing edits to AGENTS, menu builder, Core and menu scenes, opening data, font, VillageGate, context and R07 report plus untracked materials. R08 is already in the local history.

## Implementation and baseline

Completed original Editor verification at 03:51 CST, 19 December. Local main checkpoints 07610b4 (intake) and edd7467 (implementation, scene setting, builder and art) precede this report. R08 was already three commits ahead of tracking. Initial index empty. The nine existing tracked edits remain outside these commits. Only the new status paragraph of UnityProjectContext is staged from that shared file. See the separate workstation 02_Git.md and 03_LFS.md for actual publication outcomes after delivery.

The confirmed 19 December brief replaces the unsigned draft. [Intake](References/S3_Corridor_Playtest_R09/Intake.csv) records the 14 staged and nine existing SHA-256 matches before work. Reviewed both design clips, three stills, all six annotations and local rules. No shared runtime dependencies. No changes to layout, chest ability, consumption, counts, audio, controls, gate, hairpin, Core or unrelated stories.

- ChapterHUD and FireCounterIcon retain the three Wisp sprites, white core sprite and Glow from the authored fire. The HUD keeps no scene renderer reference. S3FloatingFire shares its independent random hold, 95 ms crossfade, 9° sway, pulse and spark paths with the front readout. The original 64-unit slot, 46-point label, anchor and reversible 0.35 s arc remain. The flame fits a 97.18-unit height (0.86 × 100 × 1.13), with a 150-unit blue Glow. Midpoint changes the label owner and disables the outgoing effects. Rear position −30, −27, scale 0.65 and alpha 0.45. Rear fire has the complete silhouette and white core with no motion, glow or sparks.
- S3FirePickup animates only the visible children to the moving collar over 0.25 s, keeping the trigger and dim light stationary. On arrival a single world-space circle burst emits 12 blue-white dots for 0.4 s at speed 1–2 and size 0.06–0.12. It fades to cyan. The material is the existing M_FX_SoftDotAdditive. S3CorridorLights, TombCorridorSequence and TombCorridorBuilder agree. The only serialized corridor change is one material reference. No rebuild. Existing claim keys, immediate credit, five ignition cues, pauses and residual light are preserved.
- Copied the wordless Art/FP02_U3_fallen_cross_composite_v3.png to Assets/_Project/Art/Storyboards/Iron_Pulse_Memory/. SHA-256 1c025af7ed9b2153d62eda5e64fed30f6f29bfae54cc2ed49982d3c7e38db8a9. New GUID aec751dec66d4dfba9baee7d00422c15. Matched v2 Single Sprite settings, max 4096, uncompressed, no mipmaps, 100 PPU. Unity read back 2912 × 1632 RGB24. Only the FP02 image in Assets/_Project/Resources/FirstIronPulseStory.asset changed. v2 and its meta remain in place. No additional cross layer. Both [first view](References/S3_Corridor_Playtest_R09/Forest_FP02_Detail.jpg) and [replay](References/S3_Corridor_Playtest_R09/Forest_ReplayFP02_Detail.jpg) show the round center, ground through the ring, torn ends and leaf overlap.

## Original Editor verification

Unity 6000.3.24f1 compiled. Console cursor 80 → 83, errors 0 → 0, warnings 3 → 4 and logs 0 → 2. The additional warning was Account API availability. Both logs were Iron Cross reveals. No gameplay error observed. Restored index 23 and the single clean MainMenu in Edit Mode. No permanent test rewards, automated suite, copy project or build.

The films use original Game View frames and listener audio, with queued Input System keys and raycast uGUI clicks. No physical keyboard or mouse test. Original elapsed time, H.264 1920 × 1080 at 30 fps with held samples, AAC stereo 48 kHz. Zero failed readbacks. Longest sample gaps 0.133 s and 0.157 s. Audio retained at original speed with 100 ms forest and 160 ms corridor lead-in and silent tails for capture timing. Minor timing differences remain possible. [Both full decodes](References/S3_Corridor_Playtest_R09/MediaCheck.txt) passed. AudioCheck lists correlation candidates including incidental matches, not listening judgments. The first pickup cue matches at 1.17 s and the five ignition cues at 24.52–25.82 s. No added sounds.

### [Forest_R09.mp4](References/S3_Corridor_Playtest_R09/Forest_R09.mp4)

Staged the player at x 45.6 before capture. D triggered the original cross at 1.17 s, card at 2.26, G and Memories showed the initial lock, then D and Q reached the memory. FP02 v3 ran from 22.23 to 26.24 s with its original two English lines, 4 s data duration and aspect preserved. FP03 and FP04 continued normally. G → Memories → Iron Cross showed [FP02 again](References/S3_Corridor_Playtest_R09/Forest_ReplayFP02.jpg) near 50 s. The bag returned paused at x 49. The [720p pass](References/S3_Corridor_Playtest_R09/Forest720_FP02.png) skipped at FP02 with Esc, unlocked the wall and replayed with Space and Esc.

### [Corridor_R09.mp4](References/S3_Corridor_Playtest_R09/Corridor_R09.mp4)

Started in S2 with prior cross, pulse, cleared wall and iron memory flags supplied. D collected five real shamrocks. The chapter loader took the same Core to S3 for a natural opening. Six unsaved S3 copies of ShamrockLight used unique R09_TEMP IDs at x 15.98, 21.43, 22.67, 23.88, 25.20 and 28.94. A, D, Space and G drove actual collider pickups and pause. No direct resource or readout changes.

| Film seconds | Clover / fire | Observation |
|---|---|---|
| 4.44–26.25 | 5 / 0 | Five fires lit before release. No automatic pickup. |
| 27.49–31.83 | 5 / 1 | First flip, [approach](References/S3_Corridor_Playtest_R09/Corridor_Approach_Detail.jpg), [burst](References/S3_Corridor_Playtest_R09/Corridor_Burst_Detail.jpg), dwell and recross with no repeat. |
| 33.22 | 5 / 2 | Airborne second pickup. The front type stayed fire. |
| 34.69 | 6 / 2 | New clover on the stone. [Reverse arc](References/S3_Corridor_Playtest_R09/Corridor_ToGrassMiddle.jpg) returned grass to the front. |
| 37.13–39.41 | 6 / 3 | Third claim. G froze the clock at 41.48002 and hid the counter mid-flight. Burst after resume at 38.49. |
| 39.78–42.01 | 10 / 3 | Four real temporary triggers, [two digits](References/S3_Corridor_Playtest_R09/Corridor_ten.jpg). |
| 42.403–42.502 | 11 / 4 | Fire 4 followed by a clover within 0.10 s. Arc reversed before halfway, clover 11 remained. |
| 45.92–46.49 | 11 / 5 | Last fire in front. Five distinct bursts, each observed with 12 particles. |

[Counts](References/S3_Corridor_Playtest_R09/Counts.csv) gives point IDs, before and after totals and target ownership. [Display](References/S3_Corridor_Playtest_R09/Display.csv) records actual layer changes. [Icon samples](References/S3_Corridor_Playtest_R09/CorridorIcons.csv) include hidden frames. Of 423 visible samples, 212 showed fire glow and four sparks, 211 showed clover glow and zero sparks. All three flame shapes appeared. The leading timestamp in each event file is driver time. Claim, display, burst and snap entries also provide seconds from capture or from the 720p sampling start.

At 1280 × 720 the direct loader changed levels during both pickups. Esc skipped the S3 introduction. The fire retained front position at [1 / 1 in S2](References/S3_Corridor_Playtest_R09/Check720_Equal.png) and continued animating after S3 unloaded. The interrupted flight ended on unload with no stray burst. Re-entering both points left totals unchanged. Fire 1 plume scale was zero, residual intensity 0.295. Nine temporary S3 grass points reached [10 / 1](References/S3_Corridor_Playtest_R09/Check720_Ten.png). Staged near the pin for a skip and S2 replay, then re-entered S3 with the pin inactive and totals unchanged.

Owner visual, feel and listening acceptance remains open. [Evidence hashes](References/S3_Corridor_Playtest_R09/SHA256SUMS.txt) describe the workstation and shared package. The Git media archive is scoped to the official films and runtime assets. No upstream input package or temporary logs belong in the commit.
