# Run from the project root. All source coordinates are in the scaled inspection views.
$ErrorActionPreference = 'Stop'
$art = 'Assets/_Project/Art/Backgrounds/S3_TombCorridor'
$src = 'ArtSource/S3_TombCorridor/R03/Source'
$tmp = 'Temp/S3/Slices'
New-Item -ItemType Directory -Force $tmp | Out-Null
function Cut-StoneEdge($variant,$name,$crop,$path) {
    $file = "$src/S3_fissure_r01_${variant}_download_v1.png"
    magick $file -resize 3040x1520! -crop $crop +repage -resize 480x640! "$tmp/base.png"
    magick -size 480x640 xc:black -fill white -draw "polygon $path" -blur 0x1 "$tmp/edge.png"
    magick -size 480x640 gradient:white-black -evaluate Pow 1.6 "$tmp/fade.png"
    magick "$tmp/edge.png" "$tmp/fade.png" -compose Multiply -composite "$tmp/matte.png"
    $angle = if($name.EndsWith("West")){-90}else{90}
    magick -size 640x480 gradient:black-white -rotate $angle -level 0%,59% "$tmp/blend.png"
    magick "$tmp/matte.png" "$tmp/blend.png" -compose Multiply -composite "$tmp/bank.png"
    magick "$tmp/base.png" "$tmp/bank.png" -alpha off -compose CopyOpacity -composite "PNG32:$art/$name.png"
}
Cut-StoneEdge U1 DeepWest '600x1000+880+394' '0,36 215,12 301,18 396,5 424,28 418,78 453,87 448,148 467,168 441,237 450,298 427,320 438,430 399,472 409,635 0,639'
Cut-StoneEdge U1 DeepEast '600x1000+1708+399' '18,14 79,2 132,13 240,5 479,20 479,639 30,639 57,482 37,402 42,345 14,285 35,237 30,148 43,118 18,86'
Cut-StoneEdge U2 ShallowWest '600x640+800+430' '0,21 187,0 271,18 401,4 404,59 458,81 439,172 464,263 446,346 465,509 411,638 0,639'
Cut-StoneEdge U2 ShallowEast '600x640+1520+414' '8,65 55,32 93,43 130,0 254,18 479,4 479,639 32,639 3,447 29,389 14,342 46,260 36,111'
$slab = "$src/S3_hidden_slab_r01_U3_download_v1.png"
magick $slab -resize 3040x1022! -crop 2832x488+110+296 +repage -resize 1416x244! "$tmp/slab.png"
magick -size 1416x244 xc:black -fill white -draw 'polygon 2,38 12,30 82,7 199,4 1100,6 1359,13 1408,47 1390,150 1364,162 1360,177 1301,215 1260,225 1148,238 885,234 773,230 489,229 212,216 93,202 60,189 51,164 35,156 27,118 5,96' -blur 0x1 "$tmp/solid.png"
magick "$tmp/slab.png" "$tmp/solid.png" -alpha off -compose CopyOpacity -composite "PNG32:$art/HiddenStone.png"
magick "$tmp/solid.png" -alpha off -morphology EdgeIn Disk:8 -blur 0x1 "$tmp/rim.png"
magick -size 1416x244 xc:white "$tmp/rim.png" -alpha off -compose CopyOpacity -composite "PNG32:$art/StoneRim.png"
foreach($key in 'B','C'){
    $crop = if($key -eq 'B'){'314x840+163+22'}else{'468x855+83+45'}
    magick "$src/S3_blue_fire_${key}_r01_U3_download_v1.png" -resize 628x940! -crop $crop +repage -resize 160x320! "$tmp/fire.png"
    magick "$tmp/fire.png" -channel B -separate +channel -level 35%,94% -blur 0x.85 "$tmp/core.png"
    magick -size 160x320 xc:white "$tmp/core.png" -alpha off -compose CopyOpacity -composite "PNG32:$art/Wisp$key.png"
}
magick -size 512x512 xc:none -stroke white -strokewidth 4 -fill none -draw 'circle 256,256 256,14' -blur 0x3 "PNG32:$art/PulseRing.png"

