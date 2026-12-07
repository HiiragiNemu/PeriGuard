<#
.SYNOPSIS
    使用 Windows 内置 .NET Framework 4.x csc.exe 一键编译 PeriGuard.exe（无需安装 Visual Studio 或 .NET SDK）
#>
[CmdletBinding()]
param(
    [switch]$CreateDesktopShortcut,
    [switch]$EnableAutoStart,
    [switch]$RunAfterBuild
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$src  = Join-Path $root 'src\PeriGuard.cs'
$ico  = Join-Path $root 'assets\PeriGuard.ico'
$out  = Join-Path $root 'PeriGuard.exe'

$csc = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path $csc)) {
    $csc = 'C:\Windows\Microsoft.NET\Framework\v4.0.30319\csc.exe'
}
if (-not (Test-Path $csc)) {
    throw '未找到 Windows 内置 csc.exe (.NET Framework 4.x)。'
}

Get-Process -Name PeriGuard -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue
Start-Sleep -Milliseconds 300

$args = @(
    '/nologo',
    '/target:winexe',
    '/platform:x64',
    '/optimize+',
    '/utf8output',
    "/out:$out",
    '/r:System.dll',
    '/r:System.Core.dll',
    '/r:System.Drawing.dll',
    '/r:System.Windows.Forms.dll'
)
if (Test-Path $ico) { $args += "/win32icon:$ico" }
$args += $src

Write-Host '[*] 正在编译 PeriGuard.exe...' -ForegroundColor Cyan
& $csc @args
if ($LASTEXITCODE -ne 0) { throw "编译失败 (ExitCode=$LASTEXITCODE)" }

$fi = Get-Item $out
Write-Host ("[+] 编译成功: {0} ({1:N1} KB)" -f $fi.FullName, ($fi.Length / 1KB)) -ForegroundColor Green

if ($CreateDesktopShortcut) {
    $desk = [Environment]::GetFolderPath('Desktop')
    $lnk  = Join-Path $desk 'PeriGuard.lnk'
    $ws   = New-Object -ComObject WScript.Shell
    $sc   = $ws.CreateShortcut($lnk)
    $sc.TargetPath       = $out
    $sc.WorkingDirectory = $root
    $sc.IconLocation     = "$out,0"
    $sc.Description      = 'PeriGuard 无线外设电量 & 鼠标增强控制面板'
    $sc.Save()
    Write-Host "[+] 已创建桌面快捷方式: $lnk" -ForegroundColor Green
}

if ($EnableAutoStart) {
    Set-ItemProperty -Path 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Run' -Name 'PeriGuard' -Value "`"$out`" --minimized"
    Write-Host '[+] 已开启开机自动启动 (静默驻留托盘)' -ForegroundColor Green
}

if ($RunAfterBuild) {
    Start-Process -FilePath 'explorer.exe' -ArgumentList "`"$out`""
    Write-Host '[+] 已启动 PeriGuard.exe' -ForegroundColor Green
}
