[CmdletBinding()]
param(
  [string] $Configuration = 'Release',
  [switch] $SkipFormat,
  [switch] $SkipOutdated,
  [switch] $SkipClient,
  [switch] $SkipTest,
  [switch] $SkipTestReport,
  [switch] $SkipPublish
)

function Stop-OnError([string]$errorMessage) {
  if ($LASTEXITCODE -eq 0) {
    return
  }

  if (-not [string]::IsNullOrWhiteSpace($errorMessage)) {
    Write-Error $errorMessage
  }

  exit $LASTEXITCODE
}

$stopwatch = New-Object System.Diagnostics.Stopwatch
$stopwatch.Start()

$originalLocation = Get-Location
$projectRoot = "$PSScriptRoot/../"

try {
  Set-Location -Path $projectRoot
  . ./build/buildSettings.ps1

  # Clean the artifacts folders
  Remove-Item -Path './artifacts' -Recurse -ErrorAction SilentlyContinue

  # Restore local dotnet tools
  dotnet tool restore
  Stop-OnError

  # Use dotnet tool because the Nuget doesn't seem to set it on build since migrating to slnx.
  dotnet nbgv cloud

  # Lint and build client
  if (-not $SkipClient) {
    Set-Location -Path $webClientProjectFolder
    pnpm install --frozen-lockfile
    Stop-OnError

    if (-not $SkipFormat) {
      pnpm run lint
      Stop-OnError
    }

    if (-not $SkipOutdated) {
      pnpm outdated
      # Known vulnerabilities in all dependencies, and registry signatures for installed packages.
      pnpm audit
      Stop-OnError
      pnpm audit signatures
      Stop-OnError
    }

    pnpm run build
    Stop-OnError
  }

  # Build solution
  Set-Location -Path $projectRoot

  if (-not $SkipFormat) {
    # The report goes to stderr, so capture both streams.
    $formatOutput = dotnet format --verify-no-changes 2>&1 | ForEach-Object { $_.ToString() }
    $formatExitCode = $LASTEXITCODE
    $formatOutput | Write-Host

    if ($formatExitCode -ne 0) {
      # Don't stop for obsolete (S1133) and TODO (S1135) warnings, as long as they are what made the check fail.
      $formatTolerated = $formatOutput | Where-Object { $_ -match 'S1133|S1135' }
      $formatErrors = $formatOutput | Where-Object { -not [string]::IsNullOrWhiteSpace($_) -and $_ -notmatch 'S1133|S1135' }

      if ($formatErrors -or -not $formatTolerated) {
        Write-Host "Formatting errors found. Please run 'dotnet format' to fix them."
        exit 1
      }
    }
  }

  # Known vulnerabilities (including transitive) fail dotnet restore through NuGet Audit, configured in the Directory.Build.props files.
  dotnet restore
  Stop-OnError

  if (-not $SkipOutdated) {
    dotnet outdated @outdatedArgs
  }

  dotnet build --configuration "$Configuration" --no-restore
  Stop-OnError

  if (-not $SkipTest) {
    # Run tests, gather coverage
    dotnet test "$testProjectFolder" `
      --configuration "$Configuration" `
      --no-build `
      --results-directory './artifacts/testResults' `
      --logger 'trx' `
      --collect:'XPlat Code Coverage'
    Stop-OnError

    if (-not $SkipTestReport) {
      # Generate code coverage report
      dotnet reportgenerator `
        '-reports:./artifacts/testResults/*/coverage.cobertura.xml' `
        '-targetdir:./artifacts/testCoverage' `
        '-reporttypes:Html;MarkdownSummaryGithub' `
        '-filefilters:-*.g.cs'
      Stop-OnError
    }
  }

  if (-not $SkipPublish) {
    # Package build
    dotnet publish "$webProjectFolder" --configuration "$Configuration" --no-build --output $webReleaseFolder
    Stop-OnError
  }

  $projectVersion = (dotnet nbgv get-version -f json | ConvertFrom-Json).NuGetPackageVersion

  $stopwatch.Stop()

  Write-Output "`nBuilt $projectName $projectVersion in $($stopwatch.Elapsed)`n"

} finally {
  Set-Location $originalLocation
}
