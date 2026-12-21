# Run this script as a server administrator from the scripts directory
[CmdletBinding(SupportsShouldProcess = $true, ConfirmImpact = 'Medium')]
param()

$originalLocation = Get-Location
$projectRoot = "$PSScriptRoot/../"

try {
  Set-Location -Path $projectRoot
  . ./build/buildSettings.ps1

  if (-not (Test-Path -Path $webReleaseFolder)) {
    throw 'No artifacts to deploy. Run build.ps1 before deploying.'
  }

  if ($PSCmdlet.ShouldProcess("$webDirectoryTest", "Deploy $shortAppName.Web to Test.")) {
    if (-not (Test-Path -Path $webSettingsTest)) {
      throw "No settings file found at $webSettingsTest"
    }

    New-Item -Path "$webDirectoryTest\app_offline.htm" -Force

    Start-Sleep 5

    ROBOCOPY "$webReleaseFolder" "$webDirectoryTest" /MIR /XF "$webDirectoryTest\app_offline.htm" /XD "App_Data"
    Copy-Item -Path $webSettingsTest -Destination $webDirectoryTest
    Remove-Item -Path "$webDirectoryTest\app_offline.htm"

    # The app and its background jobs don't start until it gets a request.
    $baseUrl = (Get-Content -Path $webSettingsTest -Raw | ConvertFrom-Json).BaseUrl

    # Give IIS a moment to notice that app_offline.htm is gone.
    Start-Sleep 5

    try {
      Invoke-WebRequest -UseBasicParsing -Uri "$($baseUrl.TrimEnd('/'))/health" -TimeoutSec 120 | Out-Null
    } catch {
      Write-Warning "The app did not answer $baseUrl/health successfully. Check that it started. $_"
    }
  }

} finally {
  Set-Location $originalLocation
}
