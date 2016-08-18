param([Parameter(Mandatory)][string]$Output)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$siteSource = [IO.Path]::GetFullPath((Join-Path $root 'sitbeta'))
$target = [IO.Path]::GetFullPath($Output)
if (Test-Path -LiteralPath $target) { throw 'Use a new output directory.' }
if ($target.StartsWith($root + [IO.Path]::DirectorySeparatorChar, [StringComparison]::OrdinalIgnoreCase)) {
    throw 'Use a temporary directory outside the checkout.'
}
$site = Join-Path $target 'site'
New-Item -ItemType Directory -Path $site -Force | Out-Null
Get-ChildItem -LiteralPath $siteSource -Force | Where-Object {
    $_.Name -notin @('.git', 'demo', 'vendor', 'bin', 'obj', '.vs')
} | Copy-Item -Destination $site -Recurse -Force
if (Test-Path -LiteralPath (Join-Path $siteSource 'Bin')) {
    Copy-Item -LiteralPath (Join-Path $siteSource 'Bin') -Destination (Join-Path $site 'Bin') -Recurse
}
$package = $env:SIT_ITEXTSHARP_PACKAGE
if ([string]::IsNullOrWhiteSpace($package)) {
    $package = Join-Path $target 'itextsharp.5.4.4.nupkg'
    Invoke-WebRequest -Uri 'https://api.nuget.org/v3-flatcontainer/itextsharp/5.4.4/itextsharp.5.4.4.nupkg' -OutFile $package
}
$dependency = Join-Path $target 'itextsharp'
[IO.Compression.ZipFile]::ExtractToDirectory($package, $dependency)
$pdfLibrary = Join-Path $dependency 'lib/itextsharp.dll'
if ((Get-FileHash -LiteralPath $pdfLibrary -Algorithm SHA256).Hash.ToLowerInvariant() -ne
    '128edec9e2ab1cb4cf7e803fa08d3e84a40e3db94d4738be430b3817206279d3') {
    throw 'The package does not match the archived iTextSharp binary.'
}
Copy-Item -LiteralPath $pdfLibrary -Destination (Join-Path $site 'Bin')
$package = $env:SIT_WKHTMLTOX_PACKAGE
if ([string]::IsNullOrWhiteSpace($package)) {
    $package = Join-Path $target 'tuespechkin.wkhtmltox.anycpu.0.12.3.2.nupkg'
    Invoke-WebRequest -Uri 'https://api.nuget.org/v3-flatcontainer/tuespechkin.wkhtmltox.anycpu/0.12.3.2/tuespechkin.wkhtmltox.anycpu.0.12.3.2.nupkg' -OutFile $package
}
$deployment = Join-Path $target 'wkhtmltox'
[IO.Compression.ZipFile]::ExtractToDirectory($package, $deployment)
$binding = Get-ChildItem -LiteralPath $deployment -Filter 'TuesPechkin.Wkhtmltox.AnyCPU.dll' -Recurse
if (@($binding).Count -ne 1 -or
    (Get-FileHash -LiteralPath $binding.FullName -Algorithm SHA256).Hash.ToLowerInvariant() -ne '31f7d04d7787e84be123f6734a7a7f83193c1d8a04cde9e2d1da49c470694d94') {
    throw 'The package does not match the archived PDF deployment.'
}
Copy-Item -LiteralPath $binding.FullName -Destination (Join-Path $site 'Bin')

Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'Web.config.example') -Destination (Join-Path $site 'Web.config') -Force
$library = Join-Path $target 'componentes'
$references = Join-Path $library 'references'
New-Item -ItemType Directory -Path $references -Force | Out-Null
Copy-Item -LiteralPath (Join-Path $root 'vendor/componentes') -Destination (Join-Path $library 'source') -Recurse
Copy-Item -LiteralPath (Join-Path $site 'Bin/MySql.Data.dll') -Destination $references
$project = Get-ChildItem -LiteralPath (Join-Path $library 'source') -Filter '*.csproj'
if (@($project).Count -ne 1) { throw 'The recovered library project was not found.' }
dotnet build $project.FullName --configuration Release -m:1
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
Copy-Item -LiteralPath (Join-Path $library 'source/bin/Release/net48/SDG.Componentes.dll') -Destination (Join-Path $site 'Bin')
$compiler = Join-Path $env:WINDIR 'Microsoft.NET/Framework/v4.0.30319/aspnet_compiler.exe'
$editions = Get-Content -LiteralPath (Join-Path $PSScriptRoot 'archived-pages.json') -Raw | ConvertFrom-Json
foreach ($edition in $editions) {
    $source = [IO.Path]::GetFullPath((Join-Path $site $edition.path))
    $archived = [IO.Path]::GetFullPath((Join-Path (Join-Path $target 'excluded-pages') $edition.path))
    if (!$source.StartsWith($site + [IO.Path]::DirectorySeparatorChar, [StringComparison]::OrdinalIgnoreCase) -or
        !$archived.StartsWith((Join-Path $target 'excluded-pages') + [IO.Path]::DirectorySeparatorChar,
                             [StringComparison]::OrdinalIgnoreCase)) {
        throw 'The archived page path is outside the temporary build.'
    }
    $acceptedHashes = @($edition.sha256) + @($edition.lineEndingsSha256)
    if ((Get-FileHash -LiteralPath $source -Algorithm SHA256).Hash.ToLowerInvariant() -notin $acceptedHashes) {
        throw "The archived page does not match its recorded edition. $($edition.path)"
    }
    New-Item -ItemType Directory -Path (Split-Path -Parent $archived) -Force | Out-Null
    Move-Item -LiteralPath $source -Destination $archived
}
& $compiler -v / -p $site -f -d (Join-Path $target 'compiled')
exit $LASTEXITCODE
