[CmdletBinding()]
param(
    [ValidatePattern('^[A-Za-z0-9][A-Za-z0-9._-]*\.exe$')][string]$SetupFile = 'PowerOw-Setup.exe',
    [ValidatePattern('^[A-Za-z0-9][A-Za-z0-9._-]*\.exe$')][string]$LaunchFailureSetup,
    [ValidateSet('Run', 'Prepare', 'Observe', 'ObserveAll')][string]$Stage = 'Run',
    [ValidateSet('All', 'unsafe-ancestor', 'windows-path', 'intermediate-file', 'occupied-folder', 'helper-launch-failure')][string]$Case = 'All'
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

$pointer = Join-Path $root 'install-locations-current.txt'
$installerFile = $SetupFile
$brokenFile = $LaunchFailureSetup
$observing = $Stage -in 'Observe', 'ObserveAll'
if ($observing) {
    if ($Stage -eq 'Observe' -and $Case -eq 'All') { throw 'Specify the case corresponding to the setup currently open in Explorer.' }
    if ($Stage -eq 'ObserveAll' -and $Case -ne 'All') { throw 'Use -Stage Observe to specify a single case.' }
    $current = (Get-Content -LiteralPath $pointer -Raw).Trim()
    if ((Split-Path -Parent $current) -ne $root -or (Split-Path -Leaf $current) -notmatch '^install-locations-([a-f0-9]{10})$') {
        throw 'Invalid location-audit fixture pointer.'
    }
    $runId = $Matches[1]
    $receiptFile = Join-Path $current 'launch-receipt.json'
    if (!(Get-Item -LiteralPath $receiptFile).IsReadOnly) { throw 'The launch receipt is missing its read-only attribute.' }
    $receipt = Get-Content -LiteralPath $receiptFile -Raw | ConvertFrom-Json
    if ($receipt.RunId -ne $runId -or !$receipt.Cases -or ($Case -ne 'All' -and $Case -notin $receipt.Cases) -or
        $receipt.SetupFile -notmatch '^[A-Za-z0-9][A-Za-z0-9._-]*\.exe$' -or
        ($receipt.LaunchFailureSetup -and $receipt.LaunchFailureSetup -notmatch '^[A-Za-z0-9][A-Za-z0-9._-]*\.exe$')) {
        throw 'The selected setup case does not match the prepared launch receipt.'
    }
    $installerFile = $receipt.SetupFile
    $brokenFile = $receipt.LaunchFailureSetup
} else {
    $runId = [guid]::NewGuid().ToString('N').Substring(0, 10)
}

$setup = Join-Path $root $installerFile
$setupHash = (Get-FileHash -LiteralPath $setup).Hash
$brokenSetup = if ($brokenFile) { Join-Path $root $brokenFile }
$brokenHash = $null
if ($brokenSetup) {
    $brokenHash = (Get-FileHash -LiteralPath $brokenSetup).Hash
    if ($brokenHash -eq $setupHash) { throw 'Supply a separate installer containing the non-executable location helper.' }
}
if ($observing -and ($setupHash -ne $receipt.SetupHash -or $brokenHash -ne $receipt.BrokenHash)) {
    throw 'The installer file changed after the launch shortcuts were prepared.'
}
if ($Case -eq 'helper-launch-failure' -and !$brokenSetup) { throw 'Supply a separate installer containing the non-executable location helper.' }

$evidence = Join-Path $root "install-locations-$runId"
$fixture = Join-Path $env:ProgramFiles "PowerOw Location Test $runId"
$windowsTarget = Join-Path $env:windir "PowerOw-Location-Test-$runId"
$record = Join-Path $evidence 'result.log'
if (!$observing) {
    New-Item -ItemType Directory -Path $evidence | Out-Null
    Set-Content -LiteralPath $pointer -Value $evidence -Encoding UTF8
    Set-Content -LiteralPath $record -Value "Installer SHA-256 $setupHash" -Encoding UTF8
    if ($brokenSetup) { Add-Content -LiteralPath $record -Value "Injected installer SHA-256 $brokenHash" -Encoding UTF8 }
}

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

function Get-SetupArguments([string]$Target, [string]$Log) {
    # A fresh silent installation is intentionally refused before path validation. Use the real wizard.
    '/SP- /NORESTART /LANG=pl /DIR="{0}" /LOG="{1}"' -f $Target, $Log
}

function Test-Refusal([string]$Name, [string]$Installer, [string]$Target, [string]$Message, [string[]]$Diagnostics,
    [switch]$Attached, [int]$WaitSeconds = 35) {
    Assert-NoInstallation
    $log = Join-Path $evidence "$Name.log"
    Write-Result "CASE $Name | $Target"
    if (!$Attached) {
        if (Find-Window 'Instalacja - PowerOw') { throw 'Close the previous setup wizard before starting a new case.' }
        Start-Process -FilePath $Installer -ArgumentList (Get-SetupArguments $Target $log) -WindowStyle Normal
    } else {
        Write-Result "WAITING $(Join-Path $evidence "$Name.lnk")"
    }
    $wizard = Wait-For { Find-Window 'Instalacja - PowerOw' } 'the Polish setup wizard' $WaitSeconds
    $wizardPid = $wizard.Current.ProcessId
    $process = Get-Process -Id $wizardPid
    $null = $process.Handle
    $null = Wait-For {
        (Test-Path -LiteralPath $log) -and
            (Select-String -LiteralPath $log -SimpleMatch "Original Setup EXE: $Installer" -Quiet)
    } "the original setup executable and log for $Name"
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
    $null = Wait-For {
        $focused = $automation::FocusedElement
        if ($focused.Current.ProcessId -eq $wizardPid -and $focused.Current.Name -match '^&?(Yes|Tak)$') {
            Press '{ENTER}'
        }
        Find-Control $wizard '^' 'CheckListBox'
    } 'the additional options page'
    Press '%d'
    $null = Wait-For { Find-Control $wizard '^Instaluj$' } 'the Ready to Install page'
    Press '%i'

    if ($Name -eq 'helper-launch-failure') {
        $native = Wait-For {
            Select-String -LiteralPath $log -Pattern 'Could not start PowerOw\.LocationCheck\.exe \(Windows error (193|216)\): .+' |
                Select-Object -First 1
        } 'the original Windows loader error'
        $code = $native.Matches[0].Groups[1].Value
        $Message = $Message.Replace('{code}', $code)
        $Diagnostics = @("Could not start PowerOw.LocationCheck.exe (Windows error $code)")
    }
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
    $unsafe = Join-Path $fixture 'unsafe-ancestor'
    $unsafeTarget = Join-Path $unsafe 'PowerOw'
    $obstacle = Join-Path $fixture 'intermediate-file'
    $occupied = Join-Path $fixture 'occupied'
    $sentinel = Join-Path $occupied 'outside-of-installation.txt'
    $launchTarget = Join-Path $fixture 'launch-failure'
    $unsupportedMessage = 'Wybierz folder instalacji na stałym dysku lokalnym NTFS lub ReFS, np. w Program Files.'
    $cases = [ordered]@{
        'unsafe-ancestor' = @{
            Installer = $setup
            Target = $unsafeTarget
            Message = 'Wybierz lokalny folder chroniony przed zapisem przez zwykłe konta, np. w Program Files.'
            Diagnostics = @('PowerOw.LocationCheck.exe returned exit code 3',
                ('Location check: validate ancestor permissions for "{0}": The directory grants unsafe access to S-1-5-32-545' -f $unsafe))
        }
        'windows-path' = @{
            Installer = $setup
            Target = $windowsTarget
            Message = $unsupportedMessage
            Diagnostics = @('PowerOw.LocationCheck.exe returned exit code 2',
                ('Location check: check Windows directory for "{0}": The Windows directory and folders below it are excluded.' -f $windowsTarget))
        }
        'intermediate-file' = @{
            Installer = $setup
            Target = Join-Path $obstacle 'PowerOw'
            Message = $unsupportedMessage
            Diagnostics = @('PowerOw.LocationCheck.exe returned exit code 2',
                ('Location check: read directory attributes for "{0}": The path component is a file.' -f $obstacle))
        }
        'occupied-folder' = @{
            Installer = $setup
            Target = $occupied
            Message = 'Wybierz pusty folder lub utwórz nowy dla PowerOw.'
            Diagnostics = @('PowerOw.LocationCheck.exe returned exit code 4',
                ('Location check: check whether the installation directory is empty for "{0}": The directory has contents but no installation marker.' -f $occupied))
        }
    }
    if ($brokenSetup) {
        $cases['helper-launch-failure'] = @{
            Installer = $brokenSetup
            Target = $launchTarget
            Message = 'Windows nie mógł uruchomić narzędzia do sprawdzania folderu instalacji (błąd {code}). Zajrzyj do dziennika instalacji.'
            Diagnostics = @()
        }
    } else {
        if (!$observing) { Write-Result 'SKIP optional injected helper failure: separate installer not supplied.' }
    }
    $selected = if ($Case -eq 'All') { @($cases.Keys) } else { @($Case) }
    if ($Stage -eq 'ObserveAll') { $selected = @($receipt.Cases) }

    if (!$observing) {
        New-TestDirectory $fixture
        New-TestDirectory $unsafe -Writable
        Set-Content -LiteralPath $obstacle -Value "Intermediate ordinary file $runId"
        New-TestDirectory $occupied
        Set-Content -LiteralPath $sentinel -Value "Occupied folder sentinel $runId"
        $receipt = [ordered]@{
            RunId = $runId
            SetupFile = $installerFile
            SetupHash = $setupHash
            LaunchFailureSetup = $brokenFile
            BrokenHash = $brokenHash
            Cases = @($selected)
            ObstacleHash = (Get-FileHash -LiteralPath $obstacle).Hash
            SentinelHash = (Get-FileHash -LiteralPath $sentinel).Hash
            OccupiedAcl = (Get-Acl -LiteralPath $occupied).Sddl
        }
    }

    if ($Stage -eq 'Prepare') {
        foreach ($name in $selected) {
            $definition = $cases[$name]
            $log = Join-Path $evidence "$name.log"
            $link = Join-Path $evidence "$name.lnk"
            $shortcut = $shell.CreateShortcut($link)
            $shortcut.TargetPath = $definition.Installer
            $shortcut.WorkingDirectory = $root
            $shortcut.Arguments = Get-SetupArguments $definition.Target $log
            $shortcut.Description = "PowerOw installer location audit: $name"
            $shortcut.Save()
            Write-Result "Open from Explorer: $link"
        }
        $receiptFile = Join-Path $evidence 'launch-receipt.json'
        $receipt | ConvertTo-Json | Set-Content -LiteralPath $receiptFile -Encoding UTF8
        (Get-Item -LiteralPath $receiptFile).IsReadOnly = $true
        Write-Result "READY $($selected -join ', '). Start -Stage ObserveAll, or run -Stage Observe -Case <name> for one case. Open the shortcut in Explorer and accept UAC."
        return
    }

    foreach ($name in $selected) {
        if (!$cases.Contains($name)) { throw "The launch receipt contains an unknown case: $name" }
        $verified = Join-Path $evidence "$name.verified"
        if (Test-Path -LiteralPath $verified) {
            if ($Stage -eq 'ObserveAll') { continue }
            throw "Case $name has already been verified."
        }
        $definition = $cases[$name]
        $waitSeconds = if ($Stage -eq 'ObserveAll') { 120 } else { 35 }
        Test-Refusal -Name $name @definition -Attached:$observing -WaitSeconds $waitSeconds
        Assert-UnchangedFile $obstacle $receipt.ObstacleHash
        Assert-UnchangedFile $sentinel $receipt.SentinelHash
        if ((Get-Acl -LiteralPath $occupied).Sddl -ne $receipt.OccupiedAcl -or
            @(Get-ChildItem -LiteralPath $occupied -Force).Count -ne 1 -or
            @(Get-ChildItem -LiteralPath $unsafe -Force).Count -ne 0 -or
            (Test-Path -LiteralPath $windowsTarget) -or (Test-Path -LiteralPath $launchTarget)) {
            throw 'A rejected test changed a directory, its contents or access rules.'
        }
        Set-Content -LiteralPath $verified -Value 'PASS' -Encoding UTF8
        if ($observing) { [IO.File]::Delete((Join-Path $evidence "$name.lnk")) }
        Write-Result "PASS $name"
    }

    foreach ($name in $receipt.Cases) {
        if (!(Test-Path -LiteralPath (Join-Path $evidence "$name.verified"))) { return }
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
