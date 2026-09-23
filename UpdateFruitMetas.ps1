Add-Type -AssemblyName System.Security

$projectRoot = (Get-Location).Path
$unityRoot = Join-Path $projectRoot 'Assets\Resources\FruitSprites'
$buttonRoot = Join-Path $unityRoot 'Buttons'
$sourceRoot = Join-Path $projectRoot (([char]0x7d20)+([char]0x6750)+([char]0x56fe)+([char]0x7247))
$sourceButtons = Join-Path $sourceRoot (([char]0x6309)+([char]0x94ae))

$fruitNames = @('草莓.png','橙子.png','香蕉.png','西瓜.png','水果背景.png','水果数字乐园标题.png')
$buttonNames = @('开始游戏.png','关卡选择.png','返回.png','暂停.png','继续.png','重置.png','下一关.png','加法.png','除法.png','帮助.png')

function Get-StableGuid([string]$assetPath) {
    $md5 = [Security.Cryptography.MD5]::Create()
    try {
        $bytes = [Text.Encoding]::UTF8.GetBytes(('NumberJC:' + $assetPath.Replace('\','/')))
        return ([BitConverter]::ToString($md5.ComputeHash($bytes))).Replace('-','').ToLowerInvariant()
    } finally { $md5.Dispose() }
}

function Get-OrCreateGuid([string]$metaPath,[string]$assetPath) {
    if (Test-Path -LiteralPath $metaPath) {
        $line = Get-Content -LiteralPath $metaPath | Where-Object { $_ -match '^guid: ([0-9a-f]{32})$' } | Select-Object -First 1
        if ($line) { return $line.Substring(6) }
    }
    return Get-StableGuid $assetPath
}

function Write-FolderMeta([string]$folder,[string]$assetPath) {
    $metaPath = $folder + '.meta'
    $guid = Get-OrCreateGuid $metaPath $assetPath
    @"
fileFormatVersion: 2
guid: $guid
folderAsset: yes
DefaultImporter:
  externalObjects: {}
  userData:
  assetBundleName:
  assetBundleVariant:
"@ | Set-Content -LiteralPath $metaPath -Encoding UTF8
}

function Write-TextureMeta([string]$pngPath,[string]$assetPath,[int]$ppu,[string]$border) {
    $metaPath = $pngPath + '.meta'
    $guid = Get-OrCreateGuid $metaPath $assetPath
    @"
fileFormatVersion: 2
guid: $guid
TextureImporter:
  internalIDToNameTable: []
  externalObjects: {}
  serializedVersion: 13
  mipmaps:
    mipMapMode: 0
    enableMipMap: 0
    sRGBTexture: 1
    linearTexture: 0
    fadeOut: 0
    borderMipMap: 0
    mipMapsPreserveCoverage: 0
    alphaTestReferenceValue: 0.5
    mipMapFadeDistanceStart: 1
    mipMapFadeDistanceEnd: 3
  bumpmap:
    convertToNormalMap: 0
    externalNormalMap: 0
    heightScale: 0.25
    normalMapFilter: 0
    flipGreenChannel: 0
  isReadable: 0
  streamingMipmaps: 0
  streamingMipmapsPriority: 0
  vTOnly: 0
  ignoreMipmapLimit: 0
  grayScaleToAlpha: 0
  generateCubemap: 6
  cubemapConvolution: 0
  seamlessCubemap: 0
  textureFormat: 1
  maxTextureSize: 2048
  textureSettings:
    serializedVersion: 2
    filterMode: 1
    aniso: 1
    mipBias: 0
    wrapU: 1
    wrapV: 1
    wrapW: 1
  nPOTScale: 0
  lightmap: 0
  compressionQuality: 100
  spriteMode: 1
  spriteExtrude: 1
  spriteMeshType: 1
  alignment: 0
  spritePivot: {x: 0.5, y: 0.5}
  spritePixelsToUnits: $ppu
  spriteBorder: $border
  spriteGenerateFallbackPhysicsShape: 1
  alphaUsage: 1
  alphaIsTransparency: 1
  spriteTessellationDetail: -1
  textureType: 8
  textureShape: 1
  singleChannelComponent: 0
  flipbookRows: 1
  flipbookColumns: 1
  maxTextureSizeSet: 0
  compressionQualitySet: 0
  textureFormatSet: 0
  ignorePngGamma: 0
  applyGammaDecoding: 0
  swizzle: 50462976
  cookieLightType: 0
  platformSettings:
  - serializedVersion: 3
    buildTarget: DefaultTexturePlatform
    maxTextureSize: 2048
    resizeAlgorithm: 0
    textureFormat: -1
    textureCompression: 0
    compressionQuality: 100
    crunchedCompression: 0
    allowsAlphaSplitting: 0
    overridden: 0
    ignorePlatformSupport: 0
    androidETC2FallbackOverride: 0
    forceMaximumCompressionQuality_BC6H_BC7: 0
  spriteSheet:
    serializedVersion: 2
    sprites: []
    outline: []
    physicsShape: []
    bones: []
    spriteID: 5e97eb03825dee720800000000000000
    internalID: 0
    vertices: []
    indices:
    edges: []
    weights: []
    secondaryTextures: []
    nameFileIdTable: {}
  mipmapLimitGroupName:
  pSDRemoveMatte: 0
  userData:
  assetBundleName:
  assetBundleVariant:
"@ | Set-Content -LiteralPath $metaPath -Encoding UTF8
}

# Remove only files created by earlier failed encoding runs.
Get-ChildItem -LiteralPath $unityRoot -File -Filter '*.png' | Where-Object { $fruitNames -notcontains $_.Name } | ForEach-Object {
    [IO.File]::Delete($_.FullName); [IO.File]::Delete($_.FullName + '.meta')
}
foreach($folder in @($buttonRoot,$sourceButtons)) {
    Get-ChildItem -LiteralPath $folder -File -Filter '*.png' | Where-Object { $buttonNames -notcontains $_.Name } | ForEach-Object {
        [IO.File]::Delete($_.FullName); [IO.File]::Delete($_.FullName + '.meta')
    }
}

Write-FolderMeta $buttonRoot 'Assets/Resources/FruitSprites/Buttons'
foreach($name in $fruitNames) {
    $ppu = if($name -like '水果*'){100}else{256}
    Write-TextureMeta (Join-Path $unityRoot $name) ('Assets/Resources/FruitSprites/' + $name) $ppu '{x: 0, y: 0, z: 0, w: 0}'
}
foreach($name in $buttonNames) {
    Write-TextureMeta (Join-Path $buttonRoot $name) ('Assets/Resources/FruitSprites/Buttons/' + $name) 100 '{x: 52, y: 52, z: 52, w: 52}'
}

Write-Output 'Fruit and button meta files updated.'

