# S3 corridor R05 and forest iron cross · 16 December 2026

Received and implemented in the original Windows Unity 6000.3.24f1 project. This report supersedes the R04 two-page response and brief rim flash. The owner approved the cold-light, pickup and ripple design previews. The live game still awaits owner review.

[Corridor film with game audio](References/S3_Corridor_Playtest_R05/Corridor_R05.mp4) · [Forest film with game audio](References/S3_Corridor_Playtest_R05/Forest_R05.mp4) · [Stable frames at both sizes](References/S3_Corridor_Playtest_R05/Comparison.jpg)

## Receipt and preservation

- Local main, origin/main and the live remote main ref all pointed to 7b383551438f4f0e2a27aacccdf4baea04126a6b, following 4ac024e and 63c0dca. Git LFS object verification passed for the archive range. All 207 LFS paths had hydrated working files. No reset, push, LFS upload or design repository change.
- The index was empty. One saved MainMenu was open in Edit Mode. [Console start](References/S3_Corridor_Playtest_R05/Console-start.json) had cursor 31, zero errors and warnings, eight logs. Existing edits to AGENTS, Core, MainMenu and its builder, Opening_Fondamento, the TMP font, VillageGate and handoff notes were kept separate. Neither target level had an outstanding scene diff.
- Checked the R05 feedback board, approved stills, pulse.cjs, ripple render.cjs and local art. Matched all four cold PNGs to their shared SHA-256 values before and after copying. The upright forest master was missing locally, so the additional original came from the referenced TechArtAsset scene folder, verified against its source. [Source hashes](References/S3_Corridor_Playtest_R05/Sources.txt) · [Changed assets, scripts and metadata](References/S3_Corridor_Playtest_R05/Implementation.sha256)
- Local checkpoints are ac64131 (receipt and sources), b435754 (forest), 1587c5e (corridor integration) and a70757b (render corrections). In the first film the room remained visible and the sprite material did not show the mesh rings. The reviewed version supplies a CanvasRenderer for the radial shadow and a URP 2D vertex-color shader for the ripples.
- The [corridor builder](../Assets/Editor/Chapter1/TombCorridorBuilder.cs) rebuilt the two S3 scenes from saved data with both closed. [Scene comparison](References/S3_Corridor_Playtest_R05/SceneDiff.txt) resolves regenerated object IDs by hierarchy, component and material. No changed polygon, camera, spawn, wall, jump or mix settings. The [forest builder](../Assets/Editor/Chapter1/Chapter1SceneBuilder.cs) attached only the card to the saved pickup at (48.50, 0.03), with no level rebuild. The unrelated empty exit prompt acquired Unity's trailing space during save.

## Forest pickup

[Continuous forest film](References/S3_Corridor_Playtest_R05/Forest_R05.mp4) · [Route log](References/S3_Corridor_Playtest_R05/forestFilmFinal5.log) · [Stream details](References/S3_Corridor_Playtest_R05/ForestMedia.json)

The 128 × 128 satchel icon has the right broken cord but insufficient display detail. The 144 × 120 ground sprite is tilted. [BrokenCordImage](../Assets/_Project/Scripts/Gameplay/BrokenCordImage.cs) clips the two ends to unequal lengths in the card mesh on the 731 × 1230 upright master. The source pixels and the other two sprites are unchanged. The 990 × 538 sliced frame, centered 448 px high prop, 44 pt Fondamento caption at y 918 and 23 pt hint are separate UI elements.

[IronCrossPickup](../Assets/_Project/Scripts/Gameplay/IronCrossPickup.cs) credits the item once, disables its trigger and ground art, and retains the pickup sound and music ducking. The existing pause mechanism freezes gameplay. The independent card uses unscaled time and waits for key release. [PlayerController2D](../Assets/_Project/Scripts/Gameplay/PlayerController2D.cs) begins the four-second lesson after return. Opening the satchel can satisfy it earlier, as before.

| Film time | Observation |
| --- | --- |
| 0–3.20 s | Started from x 39 staged before recording, then ran and jumped the gap. [Discovery flash](References/S3_Corridor_Playtest_R05/ForestFinal_discovery.jpg) and pickup at x 47.74 |
| 3.20–7.61 s | [Card](References/S3_Corridor_Playtest_R05/ForestFinal_card.jpg) with .4 s in, 3.6 s hold, .4 s out. No artificial pre-roll on pickup. HUD hidden and movement paused. Returned at x 47.74 |
| 8.71 and 11.47 s | [G lesson](References/S3_Corridor_Playtest_R05/ForestFinal_lesson.jpg) and [satchel](References/S3_Corridor_Playtest_R05/ForestFinal_satchel.jpg) showing the iron cross |
| 14.47–43.40 s | [Q lesson](References/S3_Corridor_Playtest_R05/ForestFinal_Q.jpg) at x 49.00. Q starts the original four gold memory pages. [Red wall cleared](References/S3_Corridor_Playtest_R05/ForestFinal_wall.jpg) |

[Manual 720p](References/S3_Corridor_Playtest_R05/forestManual5.log) held G through dismissal. The card faded, pause remained until release, then a fresh G opened the bag. [Esc 720p](References/S3_Corridor_Playtest_R05/forestEsc5.log) closed the card, waited past the lesson and opened the bag. Both runs used the existing loader for a Village round trip. With the cross owned there was no active pickup on forest re-entry. The helper then called ReturnToMenu. Enter and prologue Escape started a new Village with no cross, pulse, pin or shamrocks. [720p card](References/S3_Corridor_Playtest_R05/forestManual5card.png)

## Corridor

[Continuous S2 through MainMenu film](References/S3_Corridor_Playtest_R05/Corridor_R05.mp4) · [Route log](References/S3_Corridor_Playtest_R05/fullFinal5.log) · [Stream details](References/S3_Corridor_Playtest_R05/CorridorMedia.json)

The [three-frame data](../Assets/_Project/Data/Storyboards/S3_CorridorStory.asset) keeps R04 U1 and U4 positions, 42 pt copy, 20 pt hints, four-second holds and .4 s fades. [TombCorridorSequence](../Assets/_Project/Scripts/Gameplay/TombCorridorSequence.cs) uses page 0, a dedicated text-free insert from frame 1, the 1.75 s live response and page 2. [S3ColdPulse](../Assets/_Project/Scripts/Gameplay/S3ColdPulse.cs) animates the arc, ring and star in the cropped art rect. The pivot at (2864, 1656) maps to (944.12, 547.94) at 1080p using a top-left origin. One brush is about 424 px. The first star peaks at .50 s, the second expands to 8.6× by 1.96 s and the rotation spans 30° clockwise. The arc lasts .92–1.40 s, the ring grows to 1.3× at 1.23 s and 6.9× at 1.96 s. White rises from 1.63 to 2.16 s and cuts to black across the end of the 2.70 s insert.

The two views share one existing two-second answer cue, started at the second expansion (.98 s). The live star and halo follow the rig collar. [The shadow](../Assets/_Project/Scripts/Gameplay/S3PulseShadow.cs) obscures the room while exposing the actual character to the cross light. No second charge, Q input, resource cost or slab reveal. R04 ignition still waits .40 s after U4 and uses .28 s spacing and .34 s rises. The character turns back in place, faces right, unloads the story once and waits for key release. The shared player, gold pulse, S2 handoff and all three hairpin shots remain intact.

### Film timeline

Times below use the movie clock. Subtract about .946 s from the corridor log's first column. The forest log leads its film by .81 s. Timestamps are approximate to a captured frame.

| Movie time | Observed action |
| --- | --- |
| 15.39, 19.91, 24.20 s | Threshold exterior, interior and warm [entry](References/S3_Corridor_Playtest_R05/CorridorFinal_gate.jpg) |
| 25.08–29.91 s | Slam and [U1](References/S3_Corridor_Playtest_R05/CorridorFinal_sealed.jpg) |
| 29.91–32.61 s | 01b [fixed base](References/S3_Corridor_Playtest_R05/CorridorFinal_cold0.jpg), [expansion](References/S3_Corridor_Playtest_R05/CorridorFinal_cold2.jpg), [white](References/S3_Corridor_Playtest_R05/CorridorFinal_cold4.jpg). No caption or navigation |
| 32.77, 33.19 s | Live [four-point flash](References/S3_Corridor_Playtest_R05/CorridorFinal_star.jpg), then [face, hair and collar in the halo](References/S3_Corridor_Playtest_R05/CorridorFinal_halo.jpg) |
| 34.37–39.16 s | [U4](References/S3_Corridor_Playtest_R05/CorridorFinal_firepage.jpg) with painted fires only. Live plumes, sparks, cues and ignition age zero |
| 39.16–39.57 s | [Unlit gameplay view](References/S3_Corridor_Playtest_R05/CorridorFinal_dark.jpg) |
| 39.57, 39.85, 40.12, 40.41, 40.69 s | Live fire sites 1–5. [Turn](References/S3_Corridor_Playtest_R05/CorridorFinal_look.jpg) during ignition. Light components cross the .001 intensity threshold within 9 ms of positive plume scale |
| 41.03–43.84 s | [HUD and control restored](References/S3_Corridor_Playtest_R05/CorridorFinal_still.jpg), then first D input. Niamh remained at x 2.70 throughout the opening |
| 47.60–53.33 s | Narrow support, standing for 3.29 s, left, right, back, jump to x 19.80 |
| 54.44–69.72 s | E [pickup](References/S3_Corridor_Playtest_R05/CorridorFinal_prompt.jpg), [silver pin](References/S3_Corridor_Playtest_R05/CorridorFinal_memory1.jpg), [painting](References/S3_Corridor_Playtest_R05/CorridorFinal_memory2.jpg), [wearing](References/S3_Corridor_Playtest_R05/CorridorFinal_memory3.jpg), [return](References/S3_Corridor_Playtest_R05/CorridorFinal_return.jpg) at x 23.72 and [both relics](References/S3_Corridor_Playtest_R05/CorridorFinal_relics.jpg) |
| 74.03–80.59 s | Wide support, standing for 3.29 s, left, right, back, jump to x 36.71 |
| 81.67–84.07 s | [Ending](References/S3_Corridor_Playtest_R05/CorridorFinal_end.jpg) at x 37.60 and [MainMenu](References/S3_Corridor_Playtest_R05/CorridorFinal_menu.jpg) |

At release there was one camera, listener, player and global light, five active flames, no loaded corridor story or sampled HUD leak. Music source −77210 continued from the threshold to first D without restarting. Both clues, the cross, learned pulse and five shamrocks remained credited.

### Supports and contact effects

[S3RippleStone](../Assets/_Project/Scripts/Gameplay/S3RippleStone.cs) checks the player's actual supporting collider. It reuses HiddenStone and StoneRim with a dark translucent blue tint. The four fixed dots are gone from each slab. Two soft glows provide surface reflection and shoe light. Only the shoe light tracks motion. The mesh stores up to 12 contact locations per slab. Existing rings never move with Niamh. One landing sound occurs on gaining the support, with no repeat on the .42 unit walking stride. Slightly irregular ellipses have 0.16 depth-to-width radius, .21 s stagger, .96 and .95 s durations and .14 unit edge falloff. An idle wave remains. Entry takes .15 s, occupancy keeps the texture visible, and departure fades it over .70 s. A paused game holds the simulation clock. Disable clears history and unloading disposes of the mesh.

[720p controls and backtrack log](References/S3_Corridor_Playtest_R05/keys5.log) shows D held on U1, Enter on 01b and E held through U4 and ignition. At age 1.95 control was still locked until E release. No direction leaked into movement. G paused and resumed on both supports with game time frozen at 21.15327 and 40.6552 respectively. Both were revisited and exited in both directions. The other slab stayed at zero visibility. Esc on the pin still returned with both relics.

[Landing, second ring and walking detail](References/S3_Corridor_Playtest_R05/Steps.jpg) · [Full-frame comparison](References/S3_Corridor_Playtest_R05/Comparison.jpg) with 1080p left and 720p right. The source films use the game camera throughout.

| Slab | 1080p | 720p |
| --- | --- | --- |
| 15.4–16.8 at −1.32 | [Land](References/S3_Corridor_Playtest_R05/CorridorFinal_land0.jpg) · [Stand](References/S3_Corridor_Playtest_R05/CorridorFinal_rest0.jpg) · [Walk](References/S3_Corridor_Playtest_R05/CorridorFinal_right0.jpg) | [Land](References/S3_Corridor_Playtest_R05/keys5land0.png) · [Stand](References/S3_Corridor_Playtest_R05/keys5rest0.png) · [Walk](References/S3_Corridor_Playtest_R05/keys5right0.png) |
| 31–33.6 at −1.60 | [Land](References/S3_Corridor_Playtest_R05/CorridorFinal_land1.jpg) · [Stand](References/S3_Corridor_Playtest_R05/CorridorFinal_rest1.jpg) · [Walk](References/S3_Corridor_Playtest_R05/CorridorFinal_right1.jpg) | [Land](References/S3_Corridor_Playtest_R05/keys5land1.png) · [Stand](References/S3_Corridor_Playtest_R05/keys5rest1.png) · [Walk](References/S3_Corridor_Playtest_R05/keys5right1.png) |

[Nine direct-entry Escape passes](References/S3_Corridor_Playtest_R05/Escape.txt) covered the warm door, U1 fade, 01b at .61 s, white tail, live pulse, stable U4, its outgoing fade, unlit live return and the second live light. Every run reached the shut door, sunlight off, chest .44, curtain zero, story unloaded, five lights and five flame rigs, right-facing stance and restored HUD. Each moved beyond x 5.8 without a lock. The skip path stops the local effects source and cancels future ignition cues. A key can advance the close-up to the white tail without advancing U4.
## Evidence and limits

The original Editor compiled the changes and completed the routes. Two CLI build invocations during domain reload returned HTTP 400 and were retried successfully after compilation. The Editor is back on the saved MainMenu, stopped, with the original 1920 × 1080 Game View. No project copy, automated test suite or standalone build.

The review helpers in Temp used queued Input System keys and game-state observations. For direct S2 entry the helper set the prior forest cross, pulse and cleared-wall flags. It played both S2 clues, released direction on entering the threshold and left the opening untouched. Direct corridor runs supplied those same prerequisites. The forest recording starts after staging x 39, before the gap and pickup. Extra re-entry and reset checks used loader calls plus keyboard events. No physical keyboard, mouse, controller or complete new-game traversal was tested.

Both films are original Game View captures at normal elapsed speed, encoded as 1920 × 1080 H.264 at 30 fps with 48 kHz stereo AAC from the game listener. Both decoded fully without errors. [Forest](References/S3_Corridor_Playtest_R05/ForestCapture.txt) had 1,245 captured frames and [corridor](References/S3_Corridor_Playtest_R05/CorridorCapture.txt) had 2,404, with zero failed readbacks. Sampling gaps up to .178 s and .121 s respectively are held frames. The corridor movie bridges the menu listener switch with 11,680 silent sample frames (.243 s).

Comparing the actual source clips with decoded audio found the strongest [pickup](References/S3_Corridor_Playtest_R05/ForestMix.txt) match at 3.20 s. [Corridor audio](References/S3_Corridor_Playtest_R05/CorridorMix.txt) showed the slam near 25.07 s, one dominant answer at 30.89 s and five ignition matches near 39.57, 39.83, 40.11, 40.38 and 40.66 s. For the quieter stone sound the unweighted comparison also picked up unrelated sounds. [Frequency-weighted matches](References/S3_Corridor_Playtest_R05/LandingMix.txt) peak on the two actual landings near 47.59 and 74.03 s. These matches support the timing observations. They cannot identify every sound in the mix.

[Editor.log excerpt](References/S3_Corridor_Playtest_R05/Editor.txt) covers bytes 584332–693336. [Console additions](References/S3_Corridor_Playtest_R05/Console-events.json) took the cursor from 31 to 44. [Final state](References/S3_Corridor_Playtest_R05/Console.json) shows zero errors, three Unity Account API timeout warnings and ten logs. Four logs were expected discovery messages. Six were transient missing-listener messages, three per extra forest reset before MainMenu loaded. The existing loader disables the Core listener before the menu finishes loading. Core, loader and menu were left unchanged. Editor.log also contains 28 Unity licensing service 404 entries for missing entitlements. No C# or shader compiler errors or gameplay exceptions appeared in the interval.

[Local evidence hashes](References/S3_Corridor_Playtest_R05/Evidence.sha256) cover the linked recordings, stills and session records. Media remain local. Review of timing, visibility, jump feel and audio balance belongs to the owner.
