param([switch]$SnapshotOnly, [switch]$BuildOnly)
$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
$compiler = Join-Path $env:windir 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$source = Get-ChildItem src/*.cs | Where-Object Name -ne 'Test.cs' | ForEach-Object FullName
$release = 'releases_v1.0.7'
New-Item -ItemType Directory -Force $release | Out-Null
$resources = foreach ($item in 'CauNoiHay.txt','DiaDanh.json','NgayLe.txt','LICENSE') {
    "/resource:dist\$item,$item"
}
if (!$SnapshotOnly) {
$stage=Join-Path $release ("build-"+[guid]::NewGuid()+".exe")
& $compiler /nologo /target:winexe /platform:x64 /optimize+ /codepage:65001 /win32icon:src\AmLich_App.ico "/out:$stage" /resource:mod.wh_v1.7.9.cpp,vietcalendar-for-pc.wh.cpp /r:System.Security.dll /r:System.Net.Http.dll /r:System.Web.Extensions.dll /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll $resources $source
if ($LASTEXITCODE) { exit $LASTEXITCODE }
$signToolPath='C:\Program Files (x86)\Windows Kits\10\bin\10.0.26100.0\x64\signtool.exe'
$signTool=if(Test-Path -LiteralPath $signToolPath){Get-Item -LiteralPath $signToolPath}else{$null}
$now=Get-Date
$certEntry=@('CurrentUser','LocalMachine') | ForEach-Object {
    $store=$_
    Get-ChildItem "Cert:\$store\My" -ErrorAction SilentlyContinue | Where-Object {
        $_.Subject -match '(?:^|,\s*)CN=Le Quoc Viet(?:,|$)' -and $_.HasPrivateKey -and $_.NotBefore -le $now -and $_.NotAfter -gt $now
    } | ForEach-Object { [pscustomobject]@{ Cert = $_; IsMachine = ($store -eq 'LocalMachine') } }
} | Sort-Object { $_.Cert.NotAfter } -Descending | Select-Object -First 1
$cert=if($certEntry){$certEntry.Cert}else{$null}
if($cert -and $signTool){
    foreach($server in 'http://timestamp.digicert.com','http://timestamp.sectigo.com',''){
        $argsSign=@('sign','/sha1',$cert.Thumbprint,'/s','My','/fd','SHA256','/d','"Âm Lịch"')
        if($certEntry.IsMachine){$argsSign+=@('/sm')}
        if($server){$argsSign+=@('/tr',$server,'/td','SHA256')}
        $proc=Start-Process $signTool.FullName -ArgumentList ($argsSign+@($stage)) -WindowStyle Hidden -PassThru
        if(!$proc.WaitForExit(60000)){$proc.Kill();throw 'Ký số quá thời gian chờ.'}
        if($proc.ExitCode -eq 0){break}
    }
    $sig=Get-AuthenticodeSignature $stage
    if($sig.SignerCertificate.Thumbprint -ne $cert.Thumbprint -or $sig.Status -in 'NotSigned','HashMismatch'){throw 'Xác minh chữ ký thất bại.'}
    & $signTool.FullName verify /pa /v $stage
    $signStatus="Đã ký: $($cert.Thumbprint), hết hạn $($cert.NotAfter), $($sig.Status)"
}else{$signStatus='CHƯA KÝ — thiếu chứng chỉ ký mã Le Quoc Viet hoặc thiếu SignTool.'}
$target=Join-Path $release "AmLich_App_v1.0.7.exe"
if(Test-Path $target){[IO.File]::Replace((Resolve-Path $stage).Path,(Resolve-Path $target).Path,(Join-Path (Resolve-Path $release).Path ("previous-"+[guid]::NewGuid()+".bak")))}else{Move-Item $stage $target}
(Get-FileHash $target).Hash+"  "+(Split-Path $target -Leaf) | Set-Content (Join-Path $release 'HASHES.txt')
Add-Content (Join-Path $release 'KiemTraBuild.txt') $signStatus -Encoding utf8
& $compiler /nologo /codepage:65001 /out:src/Test.exe src\Test.cs src\LunarCalendar.cs
if ($LASTEXITCODE) { exit $LASTEXITCODE }
& ./src/Test.exe src/CapNgay.txt
if ($LASTEXITCODE) { exit $LASTEXITCODE }
}
if ($BuildOnly -or (Test-Path -LiteralPath '.source-snapshot')) {exit 0}
$snapshot = Join-Path $release 'src'
$inputs = @('build.ps1','HUONG_DAN.md','KE_HOACH.md','YEU_CAU.md','mod.wh_v1.7.9.cpp','Ngày Lễ Việt Nam.docx','tests\KiemThu.ps1')
$inputs += Get-ChildItem src -File | Where-Object Extension -ne '.exe' | ForEach-Object { "src\$($_.Name)" }
$inputs += 'CauNoiHay.txt','DiaDanh.json','NgayLe.txt','LICENSE' | ForEach-Object { "dist\$_" }
$reference=Get-ChildItem 'Tham_khao\windhawk-vietnamese-calendar-lunar-amlich-pc' -Filter '*.cpp' -Recurse | Select-Object -First 1
$inputs += $reference.FullName.Substring($PSScriptRoot.Length+1)
foreach ($relative in $inputs) {
    $target=Join-Path $snapshot $relative
    New-Item -ItemType Directory -Force (Split-Path $target) | Out-Null
    Copy-Item -LiteralPath $relative -Destination $target -Force
    if ((Get-FileHash -LiteralPath $relative).Hash -ne (Get-FileHash -LiteralPath $target).Hash) { throw "Lỗi sao chép $relative" }
}
New-Item -ItemType File -Path (Join-Path $snapshot '.source-snapshot') -Force | Out-Null


