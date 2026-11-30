if ($Stage -ne 'StartupManagement' -or $env:USERNAME -ne 'PowerOwAudit' -or !(Test-Path -LiteralPath "$root\fixture-session")) {
    throw 'Use GuestUiAudit.ps1 -Stage StartupManagement in the disposable VM.'
}

$regRoot = 'Software\Microsoft\Windows\CurrentVersion'
$approved = "$regRoot\Explorer\StartupApproved"
$package = 'Proszczok.PowerOw.NotificationProbe'
$desktopPackage = 'PowerOw QA MSIX Desktop'
$uwpPackage = 'PowerOw QA MSIX UWP'
$packageNames = $desktopPackage,$uwpPackage
$baseSources = @(
    @{ Label = 'UserRun'; Hive = 'CurrentUser'; View = 'Registry64'; Site = 'Run' }
    @{ Label = 'MachineRun'; Hive = 'LocalMachine'; View = 'Registry64'; Site = 'Run' }
    @{ Label = 'MachineRun32'; Hive = 'LocalMachine'; View = 'Registry32'; Site = 'Run32' }
    @{ Label = 'Startup'; Hive = 'CurrentUser'; Site = 'StartupFolder'; Folder = 'Startup' }
    @{ Label = 'CommonStartup'; Hive = 'LocalMachine'; Site = 'StartupFolder'; Folder = 'CommonStartup' }
)
foreach ($probe in $baseSources) {
    $probe.Title = 'PowerOw QA ' + $probe.Label
    $probe.File = Join-Path $root ($probe.Title + '.exe')
    $probe.RunLog = Join-Path $root ("startup-ran-$($probe.Label).txt")
    $probe.Identity = $probe.Title
    if ($probe.Folder) {
        $probe.Identity += '.lnk'
        $probe.Link = Join-Path ([Environment]::GetFolderPath($probe.Folder)) $probe.Identity
    }
}
$taskName = 'PowerOw QA disabled scheduled task'
$serviceName = 'PowerOwQA-StartupSwitch'
$policyPath = "HKLM:\$regRoot\Policies\System"
$policyName = 'SupportUwpStartupTasks'
$certFile = Join-Path $root 'StartupProbe.cer'

function Open-ProbeKey($probe, [bool]$approval, [bool]$write) {
    $view = if ($approval) { 'Registry64' } else { $probe.View }
    $path = if ($approval) { "$approved\$($probe.Site)" } else { "$regRoot\Run" }
    $hive = [Microsoft.Win32.RegistryKey]::OpenBaseKey($probe.Hive, $view)
    try { $hive.OpenSubKey($path, $write) }
    finally { $hive.Dispose() }
}

function Clear-Probes {
    foreach ($probe in $baseSources) {
        if ($probe.Link) { Remove-Item -LiteralPath $probe.Link -ErrorAction SilentlyContinue }
        else {
            $registration = Open-ProbeKey $probe $false $true
            if ($registration) { try { $registration.DeleteValue($probe.Identity, $false) } finally { $registration.Dispose() } }
        }
        $approvalKey = Open-ProbeKey $probe $true $true
        if ($approvalKey) { try { $approvalKey.DeleteValue($probe.Identity, $false) } finally { $approvalKey.Dispose() } }
        Remove-Item -LiteralPath $probe.File,$probe.RunLog -ErrorAction SilentlyContinue
    }
    Unregister-ScheduledTask -TaskName $taskName -Confirm:$false -ErrorAction SilentlyContinue
    if (Get-Service -Name $serviceName -ErrorAction SilentlyContinue) { & sc.exe delete $serviceName | Out-Null }
    Get-AppxPackage -Name $package | Remove-AppxPackage
    if (Test-Path -LiteralPath $certFile) {
        $cert = New-Object Security.Cryptography.X509Certificates.X509Certificate2 $certFile
        Remove-Item -LiteralPath "Cert:\LocalMachine\TrustedPeople\$($cert.Thumbprint)" -ErrorAction SilentlyContinue
    }
}

function Open-WindowsStartup {
    $settingsProcess = Get-Process SystemSettings -ErrorAction SilentlyContinue
    if ($settingsProcess) {
        $settingsProcess | Stop-Process
        $settingsProcess | Wait-Process -Timeout 6 -ErrorAction SilentlyContinue
        Start-Sleep -Milliseconds 1500
    }
    for ($attempt = 0; $attempt -lt 4; $attempt++) {
        try { Start-Process 'ms-settings:startupapps'; break }
        catch { if ($attempt -eq 3) { throw }; Start-Sleep -Milliseconds 1500 }
    }
    $settingsWindow = Wait-For { Window-With '^(Settings|Ustawienia)$' } 'Windows Startup settings window'
    $null = Wait-For { Find-In $settingsWindow $desktopPackage } 'Windows Startup settings populated' 30
    return $settingsWindow
}

function Toggle-In($window, [string]$name) {
    $condition = [Windows.Automation.PropertyCondition]::new($elementType::NameProperty, $name)
    foreach ($item in $window.FindAll([Windows.Automation.TreeScope]::Descendants, $condition)) {
        $toggle = $null
        if ($item.TryGetCurrentPattern([Windows.Automation.TogglePattern]::Pattern, [ref]$toggle)) { return $toggle }
    }
    throw "Windows Settings toggle is missing for $name."
}

function Assert-WindowsSettings([bool]$on, [bool]$change, [string[]]$alreadySet = @()) {
    $settingsWindow = Open-WindowsStartup
    foreach ($name in @($baseSources.Title) + $packageNames) {
        $toggle = Toggle-In $settingsWindow $name
        if ($change -and $name -notin $alreadySet -and ($toggle.Current.ToggleState -eq 'On') -ne $on) { $toggle.Toggle() }
        $null = Wait-For { ($toggle.Current.ToggleState -eq 'On') -eq $on } "Windows switch for $name" 9
        Write-Result "Windows Settings: $name = $($toggle.Current.ToggleState)."
    }
}

function Focus-Probe([string]$name, [string]$state) {
    Press '^f'
    $null = Expect-Focus '^Szukaj wpisów autostartu$'
    Press $name
    Press '{TAB}'
    Press '{HOME}'
    $pattern = '^' + [regex]::Escape($name) + '\s*•\s*' + $state
    $null = Expect-Focus $pattern
}

function Select-StartupSource([int]$index) {
    Press '^f'
    $null = Expect-Focus '^Szukaj wpisów autostartu$'
    Press '+{TAB}'
    Press '+{TAB}'
    $null = Expect-Focus '^Źródło autostartu$'
    Press '{HOME}'
    for ($i = 0; $i -lt $index; $i++) { Press '{DOWN}' }
}

function Invoke-WindowsSwitch([string]$label) {
    $before = @(Get-Content -LiteralPath $speech -Encoding UTF8).Count
    Press '+{F10}'
    for ($i = 0; $i -lt 10 -and !(Current-Speech $label); $i++) { Press '{DOWN}' }
    Expect-NewSpeech $before $label
    if (!(Current-Speech $label)) { throw "NVDA focus is not on $label." }
    Press '{ENTER}'
}

function Test-EnableProbes {
    Open-Application
    Press '{F5}'
    foreach ($name in @($baseSources.Identity) + $packageNames) {
        $before = @(Get-Content -LiteralPath $speech -Encoding UTF8).Count
        Focus-Probe $name 'Wyłączony w Windows'
        Expect-NewSpeech $before 'Wyłączony w Windows'
        if ($name -eq $baseSources[0].Identity) { Press '^e' }
        else { Invoke-WindowsSwitch "'Włącz ponownie'" }
        $null = Expect-Focus ('^' + [regex]::Escape($name) + '\s*•\s*Włączony w Windows')
    }
    Assert-WindowsSettings $true $false
}

if ($ManagementPhase -eq 'Cleanup') { Clear-Probes; return }
if ($ManagementPhase -eq 'VerifyLogon') {
    foreach ($probe in $baseSources) {
        $null = Wait-For { Test-Path -LiteralPath $probe.RunLog } "program started at logon: $($probe.Title)" 55
        Write-Result ("Started at logon: $($probe.Title) " + (Get-Content -LiteralPath $probe.RunLog -Raw).Trim())
    }
    Clear-Probes
    return
}
if ($ManagementPhase -eq 'EnableAfterRestart') {
    foreach ($probe in $baseSources) {
        if (Test-Path -LiteralPath $probe.RunLog) { throw "$($probe.Title) ran while disabled." }
    }
    Write-Result "None of the five disabled programs started after logging in."
    Test-EnableProbes
    return
}

try {
    Clear-Probes
    foreach ($probe in $baseSources) {
        $cs = Join-Path $root 'StartupToggleProbe.cs'
        @"
using System;
using System.IO;
using System.Reflection;
[assembly: AssemblyTitle("$($probe.Title)")]
static class Probe {
    static void Main() { File.AppendAllText(@"$($probe.RunLog)", DateTime.UtcNow.ToString("O") + Environment.NewLine); }
}
"@ | Set-Content -LiteralPath $cs -Encoding UTF8
        & "$env:SystemRoot\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe "/out:$($probe.File)" $cs
        if ($LASTEXITCODE) { throw "Fixture compile failed for $($probe.Title)." }
        if ($probe.Link) {
            $shortcut = $shell.CreateShortcut($probe.Link)
            $shortcut.TargetPath = $probe.File
            $shortcut.Save()
        } else {
            $key = Open-ProbeKey $probe $false $true
            try { $key.SetValue($probe.Identity, ('"{0}"' -f $probe.File)) }
            finally { $key.Dispose() }
        }
    }
    Remove-Item -LiteralPath $cs
    $action = New-ScheduledTaskAction -Execute $env:ComSpec -Argument '/d /c exit 0'
    Register-ScheduledTask -TaskName $taskName -Action $action -Trigger (New-ScheduledTaskTrigger -AtLogOn -User $env:USERNAME) `
        -Settings (New-ScheduledTaskSettingsSet -Disable) -Force | Out-Null
    New-Service -Name $serviceName -BinaryPathName ('"{0}"' -f $baseSources[0].File) -StartupType Disabled | Out-Null
    Import-Certificate -FilePath $certFile -CertStoreLocation Cert:\LocalMachine\TrustedPeople | Out-Null
    Add-AppxPackage -Path (Join-Path $root 'StartupProbe.msix')

    # First activation must write the initial user consent as well as the state.
    Open-Application
    Press '{F5}'
    foreach ($name in $packageNames) {
        Focus-Probe $name 'Wyłączony w Windows'
        Press '^e'
        $null = Expect-Focus ('^' + $name + '\s*•\s*Włączony w Windows')
    }
    Assert-WindowsSettings $true $true $packageNames
    Assert-WindowsSettings $false $true
    $hashes = @{}
    foreach ($probe in $baseSources) {
        $key = Open-ProbeKey $probe $true $false
        try { Write-Result "$($probe.Hive) $($probe.Site) $($probe.Identity) $([BitConverter]::ToString($key.GetValue($probe.Identity)))" }
        finally { $key.Dispose() }
        if ($probe.Link) { $hashes[$probe.Identity] = (Get-FileHash -LiteralPath $probe.Link).Hash }
    }
    Test-EnableProbes

    # A registered classic entry can start with no StartupApproved record.
    $approvalKey = Open-ProbeKey $baseSources[0] $true $true
    try { $approvalKey.DeleteValue($baseSources[0].Identity, $true) }
    finally { $approvalKey.Dispose() }
    Open-Application
    Press '{F5}'
    foreach ($name in @($baseSources.Identity) + $packageNames) {
        Focus-Probe $name 'Włączony w Windows'
        Invoke-WindowsSwitch "'Wyłącz w Windows'"
        $null = Expect-Focus ('^' + [regex]::Escape($name) + '\s*•\s*Wyłączony w Windows')
    }
    Assert-WindowsSettings $false $false
    foreach ($probe in $baseSources) {
        if ($probe.Link) {
            if ((Get-FileHash -LiteralPath $probe.Link).Hash -ne $hashes[$probe.Identity]) { throw 'Startup shortcut changed.' }
        } else {
            $key = Open-ProbeKey $probe $false $false
            try { if ($key.GetValue($probe.Identity) -ne ('"{0}"' -f $probe.File)) { throw 'Startup command changed.' } }
            finally { $key.Dispose() }
        }
    }
    Write-Result 'All five original startup registrations preserved.'

    Open-Application
    Focus-Probe $taskName 'Wyłączony w Windows'
    Press '^e'
    $null = Wait-For { (Get-ScheduledTask -TaskName $taskName).Settings.Enabled } 'task enabled in Task Scheduler'
    Disable-ScheduledTask -TaskName $taskName | Out-Null
    Write-Result 'Enabled the externally disabled logon task through PowerOw and verified Task Scheduler.'

    Select-StartupSource 3
    Focus-Probe $serviceName 'Wyłączony w Windows'
    Press '^e'
    Wait-Speech 'uruchamianie automatyczne'
    $null = Expect-Focus '^(No|Nie)$'
    Press '{ENTER}'
    if ((Get-Service $serviceName).StartType -ne 'Disabled') { throw 'Declining the service confirmation changed the service.' }
    Press '^e'
    Accept-Confirmation
    $null = Wait-For { (Get-Service $serviceName).StartType -eq 'Automatic' } 'service configured to start automatically'
    Set-Service -Name $serviceName -StartupType Disabled
    Write-Result 'NVDA read the service confirmation and Windows reported Automatic after acceptance.'
    Select-StartupSource 0

    $originalPolicy = (Get-ItemProperty -LiteralPath $policyPath -Name $policyName -ErrorAction SilentlyContinue).$policyName
    try {
        New-ItemProperty -LiteralPath $policyPath -Name $policyName -Value 0 -PropertyType DWord -Force | Out-Null
        Press '{F5}'
        Start-Sleep -Seconds 2
        Focus-Probe $uwpPackage 'Wyłączony w Windows'
        Press '^e'
        $null = Expect-Focus ('^' + $uwpPackage + '\s*•\s*Wyłączony w Windows')
        Write-Result 'PowerOw left the UWP switch unchanged while computer policy disallowed it.'
    }
    finally {
        if ($null -eq $originalPolicy) { Remove-ItemProperty -LiteralPath $policyPath -Name $policyName }
        else { Set-ItemProperty -LiteralPath $policyPath -Name $policyName -Value $originalPolicy }
    }
    Write-Result "Defender real-time protection=$((Get-MpComputerStatus).RealTimeProtectionEnabled)."
}
catch {
    Clear-Probes
    throw
}
