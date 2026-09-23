Add-Type -AssemblyName System.Drawing

$projectRoot = (Get-Location).Path
$sourceRoot = Join-Path $projectRoot (([char]0x7d20)+([char]0x6750)+([char]0x56fe)+([char]0x7247))
$sourceButtons = Join-Path $sourceRoot (([char]0x6309)+([char]0x94ae))
$unityRoot = Join-Path $projectRoot 'Assets\Resources\FruitSprites'
$unityButtons = Join-Path $unityRoot 'Buttons'
New-Item -ItemType Directory -Force -Path $sourceRoot,$sourceButtons,$unityRoot,$unityButtons | Out-Null

function Color-Hex([string]$hex) { [Drawing.ColorTranslator]::FromHtml($hex) }
function New-Brush([string]$hex) { New-Object Drawing.SolidBrush (Color-Hex $hex) }
function New-Canvas([int]$width,[int]$height) {
    $bitmap = New-Object Drawing.Bitmap $width,$height
    $bitmap.SetResolution(96,96)
    return $bitmap
}
function Save-Asset($bitmap,[string]$name,[bool]$button=$false) {
    $sourceFolder = if($button){$sourceButtons}else{$sourceRoot}
    $unityFolder = if($button){$unityButtons}else{$unityRoot}
    $bitmap.Save((Join-Path $sourceFolder $name),[Drawing.Imaging.ImageFormat]::Png)
    $bitmap.Save((Join-Path $unityFolder $name),[Drawing.Imaging.ImageFormat]::Png)
    $bitmap.Dispose()
}
function Start-Icon([string]$baseColor,[string]$rimColor) {
    $bitmap=New-Canvas 256 256
    $g=[Drawing.Graphics]::FromImage($bitmap); $g.SmoothingMode='AntiAlias'; $g.Clear([Drawing.Color]::Transparent)
    $shadow=New-Brush '#5536222A'; $g.FillEllipse($shadow,25,31,206,206); $shadow.Dispose()
    $rim=New-Brush $rimColor; $g.FillEllipse($rim,22,20,212,212); $rim.Dispose()
    $base=New-Brush $baseColor; $g.FillEllipse($base,32,30,192,192); $base.Dispose()
    $shine=New-Object Drawing.SolidBrush ([Drawing.Color]::FromArgb(80,255,255,255)); $g.FillEllipse($shine,55,47,115,72); $shine.Dispose()
    return @($bitmap,$g)
}

# Strawberry: all decorative parts stay inside the circular silhouette.
$pair=Start-Icon '#ED4960' '#A8213C'; $b=$pair[0]; $g=$pair[1]
$leaf=New-Brush '#48A95B'; $g.FillPolygon($leaf,[Drawing.Point[]]@((New-Object Drawing.Point(73,62)),(New-Object Drawing.Point(103,72)),(New-Object Drawing.Point(128,42)),(New-Object Drawing.Point(151,72)),(New-Object Drawing.Point(184,61)),(New-Object Drawing.Point(165,91)),(New-Object Drawing.Point(92,91)))); $leaf.Dispose()
$seed=New-Brush '#FFE28A'; foreach($p in @(@(75,112),@(112,101),@(151,111),@(91,151),@(132,144),@(170,153),@(116,184))){$g.FillEllipse($seed,$p[0],$p[1],9,14)}; $seed.Dispose(); $g.Dispose(); Save-Asset $b '草莓.png'

# Orange cross-section.
$pair=Start-Icon '#F5A126' '#C56512'; $b=$pair[0]; $g=$pair[1]
$pen=New-Object Drawing.Pen ([Drawing.Color]::FromArgb(210,255,225,140)),6; foreach($angle in 0,45,90,135){$rad=$angle*[Math]::PI/180; $dx=[int](70*[Math]::Cos($rad)); $dy=[int](70*[Math]::Sin($rad)); $g.DrawLine($pen,128-$dx,128-$dy,128+$dx,128+$dy)}; $pen.Dispose(); $center=New-Brush '#FFE8A0'; $g.FillEllipse($center,112,112,32,32); $center.Dispose(); $g.Dispose(); Save-Asset $b '橙子.png'

# Banana motif inside a round yellow fruit badge.
$pair=Start-Icon '#F5D64F' '#C59A23'; $b=$pair[0]; $g=$pair[1]
$path=New-Object System.Drawing.Drawing2D.GraphicsPath; $path.AddBezier(62,72,75,174,151,203,200,100); $path.AddBezier(169,160,102,181,82,91,62,72); $cream=New-Brush '#FFF3A6'; $g.FillPath($cream,$path); $cream.Dispose(); $pen=New-Object Drawing.Pen ([Drawing.Color]::FromArgb(210,151,105,27)),6; $g.DrawPath($pen,$path); $pen.Dispose(); $path.Dispose(); $g.Dispose(); Save-Asset $b '香蕉.png'

# Watermelon cross-section, fully circular.
$pair=Start-Icon '#4CAF62' '#247A43'; $b=$pair[0]; $g=$pair[1]
$rind=New-Brush '#F8E69B'; $g.FillEllipse($rind,45,43,166,166); $rind.Dispose(); $flesh=New-Brush '#ED5C62'; $g.FillEllipse($flesh,55,53,146,146); $flesh.Dispose(); $seed=New-Brush '#49342D'; foreach($p in @(@(91,91),@(124,78),@(158,94),@(81,130),@(119,120),@(160,134),@(103,158),@(142,164))){$g.FillEllipse($seed,$p[0],$p[1],8,14)}; $seed.Dispose(); $g.Dispose(); Save-Asset $b '西瓜.png'

function New-Button([string]$fileName,[string]$label,[string]$baseColor,[string]$darkColor,[string]$symbol) {
    $b=New-Canvas 512 192; $g=[Drawing.Graphics]::FromImage($b); $g.SmoothingMode='AntiAlias'; $g.Clear([Drawing.Color]::Transparent)
    $shadow=New-Object Drawing.SolidBrush ([Drawing.Color]::FromArgb(75,45,31,24)); $g.FillEllipse($shadow,18,26,476,152); $shadow.Dispose()
    $rim=New-Brush $darkColor; $g.FillEllipse($rim,12,12,488,152); $rim.Dispose()
    $base=New-Brush $baseColor; $g.FillEllipse($base,22,20,468,132); $base.Dispose()
    $highlight=New-Object Drawing.SolidBrush ([Drawing.Color]::FromArgb(70,255,255,255)); $g.FillEllipse($highlight,42,30,410,53); $highlight.Dispose()
    $iconBase=New-Brush '#FFF5D8'; $g.FillEllipse($iconBase,38,36,92,92); $iconBase.Dispose()
    $iconFont=New-Object Drawing.Font -ArgumentList 'Microsoft YaHei UI',42,([Drawing.FontStyle]::Bold),([Drawing.GraphicsUnit]::Pixel)
    $textFont=New-Object Drawing.Font -ArgumentList 'Microsoft YaHei UI',42,([Drawing.FontStyle]::Bold),([Drawing.GraphicsUnit]::Pixel)
    $symbolBrush=New-Brush $darkColor; $center=New-Object Drawing.StringFormat; $center.Alignment='Center'; $center.LineAlignment='Center'; $g.DrawString($symbol,$iconFont,$symbolBrush,(New-Object Drawing.RectangleF 38,36,92,92),$center); $symbolBrush.Dispose()
    $textBrush=New-Brush '#FFFFFF'; $g.DrawString($label,$textFont,$textBrush,150,59); $textBrush.Dispose(); $iconFont.Dispose(); $textFont.Dispose(); $center.Dispose(); $g.Dispose(); Save-Asset $b $fileName $true
}

New-Button '开始游戏.png' '开始游戏' '#EF6A65' '#AE3439' '>'
New-Button '关卡选择.png' '关卡选择' '#F3A83B' '#B86B20' '*'
New-Button '返回.png' '返回' '#62B984' '#307B54' '<'
New-Button '暂停.png' '暂停' '#5CB7C9' '#277785' 'II'
New-Button '继续.png' '继续' '#68BD72' '#347D42' '>'
New-Button '重置.png' '重新开始' '#EC7C55' '#A7472E' 'R'
New-Button '下一关.png' '下一关' '#8C79D6' '#56459B' '>'
New-Button '加法.png' '加法模式' '#EE718B' '#A63A55' '+'
New-Button '除法.png' '除法模式' '#6D9DE1' '#3564A4' '/'
New-Button '帮助.png' '玩法帮助' '#E5A94C' '#9B6921' '?'

Write-Output 'Round fruit sprites and UI buttons generated.'

