# From repository root, with the two original R03 fissure masters in place.
$ErrorActionPreference = "Stop"
$src = "ArtSource/S3_TombCorridor/R03/Source"
$out = "Assets/_Project/Art/Backgrounds/S3_TombCorridor"
$tmp = 'Temp/S3/WallR04'
New-Item -ItemType Directory -Force $tmp | Out-Null
function Write-FissureWall($variant, $name, $crop, $path) {
    $file = "$src/S3_fissure_r01_${variant}_download_v1.png"
    # Take only vertical fractured planes below the sunlit top of the reference.
    magick $file -resize 3040x1520! -crop $crop +repage -resize 640x768! -modulate 115,68,100 -channel Blue -evaluate Multiply 1.26 +channel -channel Red -evaluate Multiply .84 +channel "$tmp/rock.png"
    magick -size 640x768 xc:black -fill white -draw "polygon $path" -blur 0x1.5 "$tmp/cut.png"
    magick -size 640x768 gradient:white-black -evaluate Pow 1.45 "$tmp/light.png"
    magick "$tmp/rock.png" "$tmp/light.png" -compose Multiply -composite "$tmp/dark.png"
    magick -size 640x768 gradient:white-black -level 6%,48% "$tmp/cut.png" -compose Multiply -composite "$tmp/mask.png"
    magick "$tmp/dark.png" "$tmp/mask.png" -alpha off -compose CopyOpacity -composite -strip "PNG32:$out/$name.png"
}
Write-FissureWall U1 RecessNear '592x934+998+454' '0,12 83,18 146,55 211,64 261,90 298,88 349,113 405,75 466,81 549,31 639,9 639,767 0,767'
Write-FissureWall U2 RecessFar '1040x932+928+468' '0,0 58,12 119,59 164,53 205,83 240,68 286,125 343,147 393,99 474,88 512,45 556,56 639,6 639,767 0,767'
