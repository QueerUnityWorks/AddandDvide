Add-Type -AssemblyName System.Drawing

$root = (Get-Location).Path
$source = Join-Path $root '素材图片'
$unity = Join-Path $root 'Assets\Resources\FruitSprites'
New-Item -ItemType Directory -Force -Path $source,$unity | Out-Null

function Save-Png($bmp, $name) {
    $bmp.Save((Join-Path $source $name), [System.Drawing.Imaging.ImageFormat]::Png)
    $bmp.Save((Join-Path $unity $name), [System.Drawing.Imaging.ImageFormat]::Png)
    $bmp.Dispose()
}
function New-Transparent($size) {
    $b = New-Object System.Drawing.Bitmap $size,$size
    $b.SetResolution(96,96)
    return $b
}
function Brush($color) { return New-Object System.Drawing.SolidBrush ([System.Drawing.ColorTranslator]::FromHtml($color)) }

# Strawberry icon
$b=New-Transparent 256; $g=[Drawing.Graphics]::FromImage($b); $g.SmoothingMode='AntiAlias'; $g.Clear([Drawing.Color]::Transparent)
$g.FillEllipse((Brush '#E63E52'), 37,55,182,173); $g.FillEllipse((Brush '#FF6B75'), 57,68,142,90)
$p=New-Object Drawing.Pen ([Drawing.Color]::FromArgb(180,120,20,25)),8; $g.DrawEllipse($p,37,55,182,173); $p.Dispose()
$g.FillPolygon((Brush '#42A85A'), [Drawing.Point[]]@((New-Object Drawing.Point(128,70)),(New-Object Drawing.Point(91,24)),(New-Object Drawing.Point(122,47)),(New-Object Drawing.Point(128,14)),(New-Object Drawing.Point(140,47)),(New-Object Drawing.Point(177,24))))
$seed=New-Object Drawing.SolidBrush ([Drawing.Color]::FromArgb(255,255,228,150)); foreach($pt in @(@(83,112),@(119,101),@(157,111),@(101,157),@(143,158),@(179,143))){$g.FillEllipse($seed,$pt[0],$pt[1],9,14)}; $seed.Dispose(); $g.Dispose(); Save-Png $b '草莓.png'

# Orange icon
$b=New-Transparent 256; $g=[Drawing.Graphics]::FromImage($b); $g.SmoothingMode='AntiAlias'; $g.Clear([Drawing.Color]::Transparent); $g.FillEllipse((Brush '#F59A23'),34,40,188,188); $g.FillEllipse((Brush '#FFC45D'),55,58,110,70); $p=New-Object Drawing.Pen ([Drawing.Color]::FromArgb(180,180,75,8)),8; $g.DrawEllipse($p,34,40,188,188); $p.Dispose(); $g.FillEllipse((Brush '#4E9F52'),146,29,45,22); $g.FillRectangle((Brush '#7B4B20'),124,24,13,38); $g.Dispose(); Save-Png $b '橙子.png'

# Banana icon
$b=New-Transparent 256; $g=[Drawing.Graphics]::FromImage($b); $g.SmoothingMode='AntiAlias'; $g.Clear([Drawing.Color]::Transparent); $path=New-Object System.Drawing.Drawing2D.GraphicsPath; $path.AddBezier(43,54,76,204,175,226,218,83); $path.AddBezier(199,168,129,245,64,202,43,54); $g.FillPath((Brush '#F7D447'),$path); $pen=New-Object Drawing.Pen ([Drawing.Color]::FromArgb(220,170,115,20)),9; $g.DrawPath($pen,$path); $pen.Dispose(); $path.Dispose(); $g.FillEllipse((Brush '#79502B'),34,43,19,25); $g.FillEllipse((Brush '#79502B'),207,73,18,25); $g.Dispose(); Save-Png $b '香蕉.png'

# Watermelon icon
$b=New-Transparent 256; $g=[Drawing.Graphics]::FromImage($b); $g.SmoothingMode='AntiAlias'; $g.Clear([Drawing.Color]::Transparent); $g.FillPie((Brush '#E95A55'),25,24,206,206,0,180); $g.FillPie((Brush '#F8E58B'),25,24,206,206,0,180); $g.FillPie((Brush '#49A85E'),25,24,206,206,0,180); $g.FillPie((Brush '#E95A55'),37,35,182,182,0,180); $seed=New-Object Drawing.SolidBrush ([Drawing.Color]::FromArgb(255,70,45,38)); foreach($pt in @(@(82,94),@(119,78),@(158,95),@(101,137),@(145,140),@(185,121))){$g.FillEllipse($seed,$pt[0],$pt[1],10,18)}; $seed.Dispose(); $g.Dispose(); Save-Png $b '西瓜.png'

# Wide fruit-themed background and title badge
$b=New-Object Drawing.Bitmap 1920,1080; $g=[Drawing.Graphics]::FromImage($b); $g.SmoothingMode='AntiAlias'; $rect=New-Object Drawing.Rectangle 0,0,1920,1080; $gradient=New-Object System.Drawing.Drawing2D.LinearGradientBrush -ArgumentList $rect,([Drawing.Color]::FromArgb(255,255,247,218)),([Drawing.Color]::FromArgb(255,188,232,205)),35; $g.FillRectangle($gradient,$rect); $gradient.Dispose(); $decor=@(@(100,110,180,'#FFE6A4'),@(1560,90,230,'#FFB7A8'),@(1620,780,260,'#B9E8C3'),@(130,790,220,'#FFD27A'),@(810,450,140,'#FFFFFF')); foreach($d in $decor) { $br=Brush $d[3]; $g.FillEllipse($br,$d[0],$d[1],$d[2],$d[2]); $br.Dispose() }; $g.Dispose(); Save-Png $b '水果背景.png'

$b=New-Object Drawing.Bitmap 1200,300; $g=[Drawing.Graphics]::FromImage($b); $g.SmoothingMode='AntiAlias'; $g.Clear([Drawing.Color]::Transparent); $br=Brush '#FFF4D6'; $g.FillEllipse($br,80,32,1040,236); $br.Dispose(); $font=New-Object Drawing.Font -ArgumentList 'Microsoft YaHei UI',72,([Drawing.FontStyle]::Bold),([Drawing.GraphicsUnit]::Pixel); $brush=Brush '#E05A47'; $g.DrawString('水果数字乐园',$font,$brush,260,96); $brush.Dispose(); $font.Dispose(); $g.Dispose(); Save-Png $b '水果数字乐园标题.png'

Write-Output "Generated fruit assets in $source and $unity"


