[CmdletBinding()]
param(
    [ValidatePattern('^[A-Za-z0-9][A-Za-z0-9._-]*\.exe$')][string]$SetupFile = 'PowerOw-Setup.exe',
    [ValidatePattern('^[A-Za-z0-9][A-Za-z0-9._-]*\.exe$')][string]$LaunchFailureSetup
)

$ErrorActionPreference = 'Stop'
$root = 'C:\PowerOwAuditFinal'
$identity = [Security.Principal.WindowsIdentity]::GetCurrent()
$principal = [Security.Principal.WindowsPrincipal]::new($identity)
if ($env:USERNAME -ne 'PowerOwAudit' -or !(Test-Path -LiteralPath "$root\fixture-session") -or
    ![Environment]::Is64BitProcess -or [Diagnostics.Process]::GetCurrentProcess().SessionId -eq 0 -or
    !$principal.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)) {
    throw 'Run this audit elevated in the interactive session of the disposable Windows VM.'
}

$setup = Join-Path $root $SetupFile
$setupHash = (Get-FileHash -LiteralPath $setup).Hash
$brokenSetup = if ($LaunchFailureSetup) { Join-Path $root $LaunchFailureSetup }
if ($brokenSetup) {
    $brokenHash = (Get-FileHash -LiteralPath $brokenSetup).Hash
    if ($brokenHash -eq $setupHash) { throw 'Supply a separate installer containing the non-executable location helper.' }
}

$runId = [guid]::NewGuid().ToString('N').Substring(0, 10)
$evidence = Join-Path $root "install-locations-$runId"
$fixture = Join-Path $env:ProgramFiles "PowerOw Location Test $runId"
$windowsTarget = Join-Path $env:windir "PowerOw-Location-Test-$runId"
New-Item -ItemType Directory -Path $evidence | Out-Null
$record = Join-Path $evidence 'result.log'
Set-Content -LiteralPath (Join-Path $root 'install-locations-current.txt') -Value $evidence -Encoding UTF8
Set-Content -LiteralPath $record -Value "Installer SHA-256 $setupHash" -Encoding UTF8
if ($brokenSetup) { Add-Content -LiteralPath $record -Value "Injected installer SHA-256 $brokenHash" -Encoding UTF8 }

Add-Type -AssemblyName UIAutomationClient,UIAutomationTypes,WindowsBase
$automation = [Windows.Automation.AutomationElement]
$shell = New-Object -ComObject WScript.Shell
$administrators = [Security.Principal.SecurityIdentifier]::new('S-1-5-32-544')
$system = [Security.Principal.SecurityIdentifier]::new('S-1-5-18')
$users = [Security.Principal.SecurityIdentifier]::new('S-1-5-32-545')

function Write-Result([string]$Message) {
    Add-Content -LiteralPath $record -Value $Message -Encoding UTF8
}

function Assert-NoInstallation {
    $paths = @(
        (Join-Path $env:ProgramFiles 'PowerOw'),
        "$env:PUBLIC\Desktop\PowerOw.lnk",
        "$env:ProgramData\Microsoft\Windows\Start Menu\Programs\PowerOw.lnk",
        'HKLM:\SOFTWARE\Proszczok\PowerOw',
        'HKLM:\SOFTWARE\WOW6432Node\Proszczok\PowerOw',
        'HKLM:\SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\Proszczok.PowerOw_is1',
        'HKLM:\SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall\Proszczok.PowerOw_is1'
    )
    foreach ($path in $paths) {
        if (Test-Path -LiteralPath $path) { throw "PowerOw is already present at $path." }
    }
    if ((Get-Process -Name PowerOw -ErrorAction SilentlyContinue) -or
        (Get-ScheduledTask -TaskName PowerOw -ErrorAction SilentlyContinue) -or
        (Get-Service -Name PowerOwGuard -ErrorAction SilentlyContinue)) {
        throw 'PowerOw has a process, logon task or service.'
    }
}

function New-TestDirectory([string]$Path, [switch]$Writable) {
    if (Test-Path -LiteralPath $Path) { throw "Fixture already exists: $Path" }
    $security = [Security.AccessControl.DirectorySecurity]::new()
    $security.SetOwner($administrators)
    $security.SetAccessRuleProtection($true, $false)
    $inheritance = [Security.AccessControl.InheritanceFlags]'ContainerInherit, ObjectInherit'
    $propagation = [Security.AccessControl.PropagationFlags]::None
    $allow = [Security.AccessControl.AccessControlType]::Allow
    foreach ($sid in $administrators, $system) {
        $security.AddAccessRule([Security.AccessControl.FileSystemAccessRule]::new(
            $sid, [Security.AccessControl.FileSystemRights]::FullControl, $inheritance, $propagation, $allow))
    }
    $userRights = if ($Writable) { [Security.AccessControl.FileSystemRights]::Modify }
                  else { [Security.AccessControl.FileSystemRights]::ReadAndExecute }
    $security.AddAccessRule([Security.AccessControl.FileSystemAccessRule]::new(
        $users, $userRights, $inheritance, $propagation, $allow))
    [IO.Directory]::CreateDirectory($Path, $security) | Out-Null

    $actual = Get-Acl -LiteralPath $Path
    $rules = @($actual.GetAccessRules($true, $true, [Security.Principal.SecurityIdentifier]))
    $usersRules = @($rules | Where-Object IdentityReference -eq $users)
    if (!$actual.AreAccessRulesProtected -or $actual.GetOwner([Security.Principal.SecurityIdentifier]) -ne $administrators -or
        $rules.Count -ne 3 -or $usersRules.Count -ne 1 -or $usersRules[0].AccessControlType -ne $allow -or
        ($usersRules[0].FileSystemRights -band $userRights) -ne $userRights -or
        [bool]($usersRules[0].FileSystemRights -band [Security.AccessControl.FileSystemRights]::WriteData) -ne $Writable.IsPresent) {
        throw "Unexpected fixture ACL at $Path."
    }
    Write-Result "Fixture ACL $Path | Users=$($usersRules[0].FileSystemRights) | owner=$administrators"
}

function Wait-For([scriptblock]$Condition, [string]$Description, [int]$Seconds = 20) {
    $clock = [Diagnostics.Stopwatch]::StartNew()
    while ($clock.Elapsed.TotalSeconds -lt $Seconds) {
        try { $item = & $Condition; if ($item) { return $item } }
        catch [Windows.Automation.ElementNotAvailableException] { }
        Start-Sleep -Milliseconds 150
    }
    throw "Timed out waiting for $Description."
}

function Find-Window([string]$Name, [int]$ProcessId = 0) {
    $named = [Windows.Automation.PropertyCondition]::new($automation::NameProperty, $Name)
    foreach ($window in $automation::RootElement.FindAll([Windows.Automation.TreeScope]::Children, $named)) {
        if (!$window.Current.IsOffscreen -and (!$ProcessId -or $window.Current.ProcessId -eq $ProcessId)) { return $window }
    }
}

function Find-Control($Window, [string]$NamePattern, [string]$ClassPattern = '.') {
    foreach ($control in $Window.FindAll([Windows.Automation.TreeScope]::Descendants, [Windows.Automation.Condition]::TrueCondition)) {
        if (!$control.Current.IsOffscreen -and $control.Current.Name -match $NamePattern -and
            $control.Current.ClassName -match $ClassPattern) { return $control }
    }
}

function Read-ControlValue($Control) {
    $pattern = $null
    if ($Control.TryGetCurrentPattern([Windows.Automation.ValuePattern]::Pattern, [ref]$pattern)) { return $pattern.Current.Value }
    if ($Control.TryGetCurrentPattern([Windows.Automation.TextPattern]::Pattern, [ref]$pattern)) { return $pattern.DocumentRange.GetText(-1) }
    return $Control.Current.Name
}

function Press([string]$Keys) {
    $shell.SendKeys($Keys)
    Start-Sleep -Milliseconds 500
}

function Test-Refusal([string]$Name, [string]$Installer, [string]$Target, [string]$Message, [string[]]$Diagnostics) {
    Assert-NoInstallation
    if (Find-Window 'Instalacja - PowerOw') { throw 'Close the previous setup wizard before starting a new case.' }
    $log = Join-Path $evidence "$Name.log"
    Write-Result "CASE $Name | $Target"
    # A fresh silent installation is intentionally refused before path validation. Use the real wizard.
    $arguments = '/SP-', '/NORESTART', '/LANG=pl', "/DIR=`"$Target`"", "/LOG=`"$log`""
    $process = Start-Process -FilePath $Installer -ArgumentList $arguments -WindowStyle Normal -PassThru
    $wizard = Wait-For { Find-Window 'Instalacja - PowerOw' } 'the Polish setup wizard' 35
    $wizardPid = $wizard.Current.ProcessId
    $null = $shell.AppActivate($wizardPid)
    $null = Wait-For { Find-Control $wizard '^Dalej( >)?$' } 'the Welcome page'
    Press '{ENTER}'
    $null = Wait-For { Find-Control $wizard 'Akceptuję warunki umowy' } 'the license page'
    Press '%a'
    Press '%d'
    $null = Wait-For {
        $focused = $automation::FocusedElement
        $focused.Current.ProcessId -eq $wizardPid -and (Read-ControlValue $focused) -eq $Target
    } "the selected destination $Target"
    Press '%d'
    if (Find-Window 'Folder już istnieje' $wizardPid) { Press '%t' }
    $null = Wait-For { Find-Control $wizard '^' 'CheckListBox' } 'the additional options page'
    Press '%d'
    $null = Wait-For { Find-Control $wizard '^Instaluj$' } 'the Ready to Install page'
    Press '%i'

    $reason = Wait-For { Find-Control $wizard ([regex]::Escape($Message)) '^.*$' } "the refusal for $Name" 40
    Write-Result "Accessible refusal: $($reason.Current.Name -replace '[\r\n]+', ' ')"
    foreach ($line in ($Diagnostics + "PrepareToInstall failed: $Message")) {
        if (!(Select-String -LiteralPath $log -SimpleMatch $line -Quiet)) {
            throw "Setup log lacks the expected line for ${Name}: $line"
        }
    }
    Press '{ESC}'
    if (!$process.WaitForExit(7000)) { throw "The failed setup did not close for $Name." }
    if ($process.ExitCode -ne 7) { throw "Expected Preparing to Install exit 7, got $($process.ExitCode) for $Name." }
    Assert-NoInstallation
    Write-Result "Exit 7; no application registration, shortcuts, task or service ($Name)."
}

function Assert-UnchangedFile([string]$Path, [string]$Hash) {
    $item = Get-Item -LiteralPath $Path
    if ($item.PSIsContainer -or ($item.Attributes -band [IO.FileAttributes]::ReparsePoint) -or
        (Get-FileHash -LiteralPath $Path).Hash -ne $Hash) { throw "Fixture file changed at $Path." }
}

try {
    Assert-NoInstallation
    if (Test-Path -LiteralPath $windowsTarget) { throw "Unexpected existing Windows target: $windowsTarget" }
    New-TestDirectory $fixture
    $unsafe = Join-Path $fixture 'unsafe-ancestor'
    New-TestDirectory $unsafe -Writable
    $unsafeTarget = Join-Path $unsafe 'PowerOw'
    $obstacle = Join-Path $fixture 'intermediate-file'
    Set-Content -LiteralPath $obstacle -Value "Intermediate ordinary file $runId"
    $obstacleHash = (Get-FileHash -LiteralPath $obstacle).Hash
    $occupied = Join-Path $fixture 'occupied'
    New-TestDirectory $occupied
    $sentinel = Join-Path $occupied 'outside-of-installation.txt'
    Set-Content -LiteralPath $sentinel -Value "Occupied folder sentinel $runId"
    $sentinelHash = (Get-FileHash -LiteralPath $sentinel).Hash
    $occupiedAcl = (Get-Acl -LiteralPath $occupied).Sddl
    $unsupportedMessage = 'Wybierz folder instalacji na stałym dysku lokalnym NTFS lub ReFS, np. w Program Files.'

    Test-Refusal 'unsafe-ancestor' $setup $unsafeTarget `
        'Wybierz lokalny folder chroniony przed zapisem przez zwykłe konta, np. w Program Files.' `
        @('PowerOw.LocationCheck.exe returned exit code 3',
            ('Location check: validate ancestor permissions for "{0}": The directory grants unsafe access to S-1-5-32-545' -f $unsafe))
    Test-Refusal 'windows-path' $setup $windowsTarget $unsupportedMessage `
        @('PowerOw.LocationCheck.exe returned exit code 2',
            ('Location check: check Windows directory for "{0}": The Windows directory and folders below it are excluded.' -f $windowsTarget))
    Test-Refusal 'intermediate-file' $setup (Join-Path $obstacle 'PowerOw') $unsupportedMessage `
        @('PowerOw.LocationCheck.exe returned exit code 2',
            ('Location check: read directory attributes for "{0}": The path component is a file.' -f $obstacle))
    Test-Refusal 'occupied-folder' $setup $occupied 'Wybierz pusty folder lub utwórz nowy dla PowerOw.' `
        @('PowerOw.LocationCheck.exe returned exit code 4',
            ('Location check: check whether the installation directory is empty for "{0}": The directory has contents but no installation marker.' -f $occupied))
    $launchTarget = Join-Path $fixture 'launch-failure'
    if ($brokenSetup) {
        Test-Refusal 'helper-launch-failure' $brokenSetup $launchTarget `
            'Windows nie mógł uruchomić narzędzia do sprawdzania folderu instalacji (błąd 193). Zajrzyj do dziennika instalacji.' `
            'Could not start PowerOw.LocationCheck.exe (Windows error 193)'
    } else {
        Write-Result 'SKIP optional injected helper failure: separate installer not supplied.'
    }

    Assert-UnchangedFile $obstacle $obstacleHash
    Assert-UnchangedFile $sentinel $sentinelHash
    if ((Get-Acl -LiteralPath $occupied).Sddl -ne $occupiedAcl -or
        @(Get-ChildItem -LiteralPath $occupied -Force).Count -ne 1 -or
        @(Get-ChildItem -LiteralPath $unsafe -Force).Count -ne 0 -or
        (Test-Path -LiteralPath $windowsTarget) -or (Test-Path -LiteralPath $launchTarget)) {
        throw 'A rejected test changed a directory, its contents or access rules.'
    }
    Write-Result 'Both sentinel hashes and the protected occupied folder ACL were unchanged. Rejected destinations were not created.'
    # Remove only the two verified files and the three empty test directories.
    [IO.File]::Delete($sentinel)
    [IO.File]::Delete($obstacle)
    foreach ($directory in $occupied, $unsafe, $fixture) { [IO.Directory]::Delete($directory, $false) }
    Write-Result 'PASS'
} catch {
    Write-Result "FAIL $($_.ScriptStackTrace) | $_"
    throw
}
