param([string]$a)
Add-Type -AssemblyName System.Drawing
function Get-PixelRgb([int]$x,[int]$y){
 $c=$bmp.GetPixel([int]($left+$x*$scale),[int]($top+$y*$scale))
 return ('#{0:X2}{1:X2}{2:X2}' -f $c.R,$c.G,$c.B)
}
function Get-RelativeLight([string]$rgb){
 $channels=foreach($i in 1,3,5){
 $v=[Convert]::ToInt32($rgb.Substring($i,2),16)/255.0
 if($v -le .04045){$v/12.92}else{[Math]::Pow((($v+.055)/1.055),2.4)}
 }
 return .2126*$channels[0]+.7152*$channels[1]+.0722*$channels[2]
}
function Get-PixelRatio($fg,$bg){
 $l1=Get-RelativeLight $fg
 $l2=Get-RelativeLight $bg
 return [Math]::Round(([Math]::Max($l1,$l2)+.05)/([Math]::Min($l1,$l2)+.05),3)
}
$rows=foreach($dir in @("Baseline","Run1","Run2","Run3")){
 if(!(Test-Path "$a\$dir")){continue}
 foreach($img in Get-ChildItem "$a\$dir" -Filter "*.png"|Where-Object {$_.Name -match 'resolve-|retry-terminal|lastedge'}){
  $bmp=[Drawing.Bitmap]::FromFile($img.FullName)
  $scale=[Math]::Min($bmp.Width/1280,$bmp.Height/720)
  $left=($bmp.Width-1280*$scale)/2
  $top=($bmp.Height-720*$scale)/2
  $strip=Get-PixelRgb 200 414
  $zone=Get-PixelRgb 610 414
  $bg=Get-PixelRgb 448 530
  $outside=Get-PixelRgb 100 410
  $max=-1
  for($x=550;$x -lt 735;$x++){
   $rgb=Get-PixelRgb $x 411
   $light=Get-RelativeLight $rgb
   if($light -gt $max){$max=$light;$marker=$rgb}
  }
  $max=-1
  for($x=536;$x -lt 745;$x+=2){
   for($y=512;$y -lt 557;$y+=2){
    $c=$bmp.GetPixel([int]($left+$x*$scale),[int]($top+$y*$scale))
    if(($c.R+$c.G+$c.B) -gt $max){$max=$c.R+$c.G+$c.B;$label=Get-PixelRgb $x $y}
   }
  }
  if($img.Name -match "lastedge"){$marker=Get-PixelRgb 1140 411}
  [pscustomobject]@{run=$dir;image=$img.Name;strip=$strip;zone=$zone;marker=$marker;label=$label;background=$bg;outside=$outside;markerRatio=(Get-PixelRatio $marker $strip);zoneRatio=(Get-PixelRatio $marker $zone);labelRatio=(Get-PixelRatio $label $bg)}
  $bmp.Dispose()
 }
}
$rows|Export-Csv "$a\contrast.csv" -NoTypeInformation
$rows|Select-Object -Last 4|Format-Table -AutoSize