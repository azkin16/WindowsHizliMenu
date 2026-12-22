$ErrorActionPreference = "Stop"

Write-Host "[1/3] Calisan eski HizliMenu islemleri kapatiliyor..." -ForegroundColor Cyan
Get-Process -Name "HizliMenu*","Hizli*" -ErrorAction SilentlyContinue | Stop-Process -Force
Get-CimInstance Win32_Process -ErrorAction SilentlyContinue | Where-Object { 
    ($_.CommandLine -like "*HizliMenu*" -or $_.Name -like "*Hizli*") -and 
    $_.CommandLine -notlike "*DerleVeKur*" -and 
    $_.ProcessId -ne $PID 
} | ForEach-Object {
    Stop-Process -Id $_.ProcessId -Force -ErrorAction SilentlyContinue
}
Start-Sleep -Milliseconds 600

$cscCandidates = @(
    "C:\Program Files (x86)\Microsoft Visual Studio\18\BuildTools\MSBuild\Current\Bin\Roslyn\csc.exe",
    "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe",
    "C:\Windows\Microsoft.NET\Framework\v4.0.30319\csc.exe"
)

$csc = $null
foreach ($c in $cscCandidates) {
    if (Test-Path $c) {
        $csc = $c
        break
    }
}

if (-not $csc) {
    Write-Error "CSharp derleyicisi csc.exe bulunamadi!"
    exit 1
}

if (-not (Test-Path "C:\HizliMenu")) {
    New-Item -ItemType Directory -Path "C:\HizliMenu" -Force | Out-Null
}

$localSource = Join-Path $PSScriptRoot "KaynakKod.cs"
if (Test-Path $localSource) {
    Copy-Item $localSource "C:\HizliMenu\KaynakKod.cs" -Force
}

Write-Host "[2/3] Kaynak kod derleniyor ($csc)..." -ForegroundColor Cyan
$source = "C:\HizliMenu\KaynakKod.cs"
$outExe = "C:\HizliMenu\HizliMenu.exe"

$compileArgs = @(
    "/target:winexe",
    "/optimize+",
    "/platform:anycpu",
    "/out:$outExe",
    "/r:System.dll,System.Drawing.dll,System.Windows.Forms.dll,System.IO.Compression.dll,System.IO.Compression.FileSystem.dll",
    "`"$source`""
)

$proc = Start-Process -FilePath $csc -ArgumentList $compileArgs -NoNewWindow -Wait -PassThru
if ($proc.ExitCode -ne 0 -or -not (Test-Path $outExe)) {
    Write-Error "Derleme basarisiz oldu! Cikis kodu: $($proc.ExitCode)"
    exit 1
}

if (Test-Path "C:\HizliMenu\HizliMenuV4.exe") {
    Remove-Item "C:\HizliMenu\HizliMenuV4.exe" -Force -ErrorAction SilentlyContinue
}

$vbsCode = @'
Dim objShell, i, argStr, arg, cmd
Set objShell = CreateObject("WScript.Shell")
argStr = ""
For i = 0 To WScript.Arguments.Count - 1
    If i > 0 Then argStr = argStr & ", "
    arg = Replace(WScript.Arguments(i), "'", "''")
    Do While Left(arg, 1) = "-"
        arg = Mid(arg, 2)
    Loop
    argStr = argStr & "'" & arg & "'"
Next
cmd = "powershell.exe -NoProfile -InputFormat None -ExecutionPolicy Bypass -STA -Command ""[System.Reflection.Assembly]::Load([byte[]][System.IO.File]::ReadAllBytes('C:\HizliMenu\HizliMenu.exe')); [HizliMenuApp.Program]::Main([string[]]@(" & argStr & "))"""
objShell.Run cmd, 0, False
'@
[System.IO.File]::WriteAllText("C:\HizliMenu\HizliMenu.vbs", $vbsCode, [System.Text.Encoding]::ASCII)

Write-Host "[3/3] Gorev Cubugu kisayollari hazirlaniyor (Masaustune kisayol atilmaz)..." -ForegroundColor Cyan
$wsh = New-Object -ComObject WScript.Shell
$desktop = [Environment]::GetFolderPath('Desktop')
$taskbar = Join-Path ([Environment]::GetFolderPath('ApplicationData')) 'Microsoft\Internet Explorer\Quick Launch\User Pinned\TaskBar'
$wscriptExe = "C:\Windows\System32\wscript.exe"

# Masaustunu tertemiz tut (Masaustunde kalan tum HizliMenu kisayollarini sil)
Get-ChildItem $desktop -Filter "*H*zl*Men*.lnk" | Remove-Item -Force -ErrorAction SilentlyContinue
Get-ChildItem $desktop -Filter "*Hizli*Menu*.lnk" | Remove-Item -Force -ErrorAction SilentlyContinue
Get-ChildItem $desktop -Filter "Hastane.lnk" | Remove-Item -Force -ErrorAction SilentlyContinue

# Gorev Cubugu klasorunu garanti et
if (-not (Test-Path $taskbar)) {
    New-Item -ItemType Directory -Path $taskbar -Force | Out-Null
}

# 1. HIZLI MENU GOREV CUBUGU KISAYOLU
$sc1 = $wsh.CreateShortcut((Join-Path $taskbar "HizliMenu.lnk"))
$sc1.TargetPath = $wscriptExe
$sc1.Arguments = "`"C:\HizliMenu\HizliMenu.vbs`""
$sc1.WorkingDirectory = "C:\HizliMenu"
$sc1.IconLocation = "shell32.dll,43"
$sc1.Description = "Windows 11 Hizli Menu"
$sc1.Save()

# V4 Uyumluluk Kisayolu
$sc2 = $wsh.CreateShortcut((Join-Path $taskbar "HizliMenuV4.lnk"))
$sc2.TargetPath = $wscriptExe
$sc2.Arguments = "`"C:\HizliMenu\HizliMenu.vbs`""
$sc2.WorkingDirectory = "C:\HizliMenu"
$sc2.IconLocation = "shell32.dll,43"
$sc2.Description = "Windows 11 Hizli Menu"
$sc2.Save()

# 3. BASLANGIC KISAYOLU (Arka Plan Hotkey Dinleyici)
$startup = [Environment]::GetFolderPath('Startup')
$scBoot = $wsh.CreateShortcut((Join-Path $startup "HizliMenuHotKey.lnk"))
$scBoot.TargetPath = $wscriptExe
$scBoot.Arguments = "`"C:\HizliMenu\HizliMenu.vbs`" hotkey"
$scBoot.WorkingDirectory = "C:\HizliMenu"
$scBoot.IconLocation = "shell32.dll,43"
$scBoot.Description = "Hizli Menu Arka Plan Hotkey Dinleyici"
$scBoot.Save()

$ayarCfg = "C:\HizliMenu\ayarlar.cfg"
if (Test-Path $ayarCfg) {
    $cfgText = Get-Content $ayarCfg -Raw -Encoding UTF8
    if ($cfgText -match "KisayolTus=Q") {
        $cfgText = $cfgText -replace "KisayolTus=Q", "KisayolTus=A"
        Set-Content $ayarCfg $cfgText -Encoding UTF8
    }
}

# Hotkey arkaplan servisini hemen baslat (WMI uzerinden bagimsiz baslatilir)
Write-Host "[OK] Arka plan hotkey dinleyicisi baslatiliyor..." -ForegroundColor Cyan
Invoke-CimMethod -ClassName Win32_Process -MethodName Create -Arguments @{CommandLine = 'wscript.exe "C:\HizliMenu\HizliMenu.vbs" hotkey'} | Out-Null

Write-Host "`n=======================================================" -ForegroundColor Green
Write-Host "   DERLEME VE KURULUM BASARIYLA TAMAMLANDI!" -ForegroundColor Green
Write-Host "=======================================================" -ForegroundColor Green
Write-Host '[OK] Masaustu temiz tutuldu - hicbir masaustu kisayolu olusturulmadi.' -ForegroundColor Yellow
Write-Host '[OK] Gorev Cubuguna dogrudan Hizli Menu simgesi eklendi/guncellendi.' -ForegroundColor Green
Write-Host '[OK] Alt bardaki simgeye tikladiginizda koyu temali Hizli Menu acilir.' -ForegroundColor Cyan
Write-Host '[OK] Ayarlar ekranina menunun altindaki Duzenle seceneginden ulasabilirsiniz.' -ForegroundColor Cyan
Write-Host '[OK] Global Klavye Kisayolu (Ctrl + Shift + A) aktif ve dinlemede.' -ForegroundColor Green



