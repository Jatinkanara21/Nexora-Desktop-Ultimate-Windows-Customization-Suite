param(
    [Parameter(Mandatory = $true)]
    [string[]] $Files
)

$certificate = $env:NEXORA_SIGNING_CERT_BASE64
$password = $env:NEXORA_SIGNING_CERT_PASSWORD
if ([string]::IsNullOrWhiteSpace($certificate) -or [string]::IsNullOrWhiteSpace($password)) {
    Write-Host "No signing certificate configured; leaving binaries unsigned."
    exit 0
}

$windowsKits = [Environment]::GetEnvironmentVariable("ProgramFiles(x86)")
$kitBin = Join-Path $windowsKits "Windows Kits\10\bin"
$signtool = Get-ChildItem $kitBin -Filter signtool.exe -Recurse -ErrorAction Stop |
    Where-Object { $_.FullName -match '\\x64\\signtool.exe$' } |
    Sort-Object FullName -Descending |
    Select-Object -First 1
if ($null -eq $signtool) {
    throw "Windows SDK signtool.exe was not found; cannot sign release files."
}

$pfx = Join-Path $env:RUNNER_TEMP "nexora-release-signing.pfx"
try {
    [IO.File]::WriteAllBytes($pfx, [Convert]::FromBase64String($certificate))
    foreach ($file in $Files) {
        if (!(Test-Path $file)) { throw "Signing target does not exist: $file" }
        & $signtool.FullName sign /f $pfx /p $password /fd SHA256 /tr http://timestamp.digicert.com /td SHA256 $file
        if ($LASTEXITCODE -ne 0) { throw "Authenticode signing failed: $file" }
        & $signtool.FullName verify /pa /v $file
        if ($LASTEXITCODE -ne 0) { throw "Authenticode verification failed: $file" }
    }
}
finally {
    if (Test-Path $pfx) { Remove-Item $pfx -Force }
}
