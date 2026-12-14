# Corridor source and derived assets

The five shared PNG originals are local master files. Check [their hashes](../../Docs/References/S3_Corridor_Section1_R01/Sources.txt) against the 14 December design drop. Keep these originals outside Assets. Never rescale them in place.

- The wall blends U3 into U1 along the R04 transition interval. The frame mask takes the right post and lintel from gate U3. The separate moving slab samples the warm stone. R04 seam samples flatten U3 and U4 into strips before the layout crops and slopes them into two road sprites at 200 px/u.
- The course vectors in [the layout](../../Assets/_Project/Data/Layouts/S3_TombCorridor_layout_r01.json) give left x, right x, left height, right height in that order. Change the data first. To rebake art, run the following from the project root with the Editor open and stopped. Restore the hairpin or regenerate synthesized sounds only if their sources change.

On 14 December 2026 the owner selected Oisin's silver hairpin v3 for the pickup and the first memory. The approved 960 × 480 export comes from the design share at TechnicalArt/unity_drop/2026-12-14_S3_Corridor_Hairpin_R02/Assets/_Project/Art/Backgrounds/S3_TombCorridor/Hairpin.png. Keep the existing .meta and separate petal flash. Hairpin.svg and Hairpin_R01_placeholder.png document the retired wood prototype.

```powershell
unity command --project-path (Get-Location).Path run_script --file ArtSource/S3_TombCorridor/Slices.cs --entry Slices.Bake
Copy-Item -LiteralPath 'ArtSource/S3_TombCorridor/S3_Oisin_hairpin_r05_v3_landscape.png' -Destination 'Assets/_Project/Art/Backgrounds/S3_TombCorridor/Hairpin.png'
python ArtSource/S3_TombCorridor/Tones.py
```

The audio recipe uses NumPy and the R04/R06 frequency envelopes. Refresh imported assets. Preserve any hand adjustments in the layout and builder before rebuilding. With the corridor closed, use Fairy Hills → Chapter II → Rebuild Tomb Corridor from Layout. Keep the generated scene and existing GUIDs together. Review both ledge directions and the light seam in the actual Game View.
