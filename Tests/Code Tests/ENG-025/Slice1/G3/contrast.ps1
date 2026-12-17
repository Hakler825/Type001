param($root)
Add-Type -AssemblyName System.Drawing
function Luminance($color){
 $a=foreach($n in $color.R,$color.G,$color.B){$s=$n/255;if($s -le 0.04045){$s/12.92}else{[Math]::Pow((($s+.055)/1.055),2.4)}}
 .2126*$a[0]+.7152*$a[1]+.0722*$a[2]
}
function Pixel($x,$y){$im.GetPixel([int]($x*$scale),[int]($top+$y*$scale))}
"Run,Frame,Size,MarkerStrip,MarkerZone,TextBackground"
foreach($run in 'R4-1','R4-2','R4-3'){
 foreach($id in 'early60','hit60'){
 $im=[Drawing.Bitmap]::FromFile("$root\$run\$id.png")
 $scale=$im.Width/1280;$top=($im.Height-720*$scale)/2
 $marker=0;$label=0
 foreach($x in 140..1140){$marker=[math]::Max([double]$marker,[double](Luminance (Pixel $x 440)))}
 foreach($x in 550..730){foreach($y in 510..560){$c=Pixel $x $y;if($c.R -gt 70 -or $c.G -gt 70){$label=[math]::Max([double]$label,[double](Luminance $c))}}}
 $ratios=foreach($x in 300,674){[math]::Round(($marker+.05)/((Luminance (Pixel $x 440))+.05),2)}
 $text=[math]::Round(($label+.05)/((Luminance (Pixel 400 525))+.05),2)
 "$run,$id,$($im.Width)x$($im.Height),$($ratios[0]),$($ratios[1]),$text"
 $im.Dispose()
 }
}
