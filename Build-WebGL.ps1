# Run from the project root with the Unity editor closed.
param([switch]$PackageOnly)
$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
$output = "$PSScriptRoot/Logs/Publish"
New-Item -ItemType Directory -Force $output | Out-Null
if (!$PackageOnly) {
    $version = ((Get-Content ProjectSettings/ProjectVersion.txt)[0] -split ' ')[1]
    $unity = "$env:ProgramFiles/Unity/Hub/Editor/$version/Editor/Unity.exe"
    & $unity -batchmode -quit -projectPath "$PSScriptRoot" -buildTarget WebGL -executeMethod NumberWebBuild.Run -logFile "$output/build.log" | Out-Null
    if ($LASTEXITCODE -ne 0) { throw "Unity build failed. See $output/build.log" }
}
$index = "$output/WebGL/index.html"
$html = [IO.File]::ReadAllText($index)
if (!$html.Contains('id="portrait-layout"')) {
    $css = @'
<style id="portrait-layout">
body { background: #172c30; overflow: hidden; }
#unity-container { position: fixed !important; inset: 0; transform: none !important;
  width: 100% !important; height: 100% !important; display: grid; place-items: center; }
#unity-canvas { width: min(100vw, 56.25vh) !important; height: min(100vh, 177.7778vw) !important; }
#unity-footer { display: none; }
</style>
'@
    [IO.File]::WriteAllText($index, $html.Replace('</head>', "$css</head>"))
}
Compress-Archive -Path "$output/WebGL/*" -DestinationPath "$output/Number-JC-WebGL.zip" -Force
