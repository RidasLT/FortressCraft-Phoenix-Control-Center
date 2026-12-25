# All offline checks. Independent parts run at the same time. About 15 seconds.
# Usage: pwsh -NoProfile -File tests/Run-Tests.ps1 -Out logs/<date>-<task>/tests [-GiProject <folder of Phoenix Global Illumination>]
# With -GiProject the coexistence test also runs. It reads the exposure sources of that project in place and changes nothing there.
param([Parameter(Mandatory)][string]$Out,[string]$GiProject)
$ErrorActionPreference='Stop'
New-Item -ItemType Directory $Out | Out-Null
$o=(Resolve-Path $Out).Path; $t=$PSScriptRoot; $root=(Resolve-Path "$t/..").Path; $b="$root/build/bin"; $k="$root/build/tests"
New-Item -ItemType Directory -Force $k | Out-Null
dotnet build "$root/src" -c Release --no-incremental *> "$o/plugin-build.txt"; if($LASTEXITCODE){throw 'plugin build'}
$dll="$b/PhoenixControlCenter/Release/netstandard2.1/InferSSD.PhoenixControlCenter.dll"
$gi=if($GiProject){"-p:GiProject=$((Resolve-Path $GiProject).Path -replace '\\','/')"}else{'-p:GiProject='}
'Suites','HostTests','ShareTests','MenuTests' | ForEach-Object -Parallel {
  $x=if($_ -eq 'HostTests'){$using:gi}else{'-p:GiProject='}; dotnet build "$using:t/$_" -c Release --no-incremental $x *> "$using:o/$_-build.txt"; if($LASTEXITCODE){"FAIL build $_"|Add-Content "$using:o/$_-build.txt"} } -ThrottleLimit 4
if(Get-ChildItem $o -Filter *-build.txt | Select-String '^FAIL '){throw 'a test program did not build, nothing was run'}
$jobs=@('Test','FoundationTests','HighlightTests','SoftnessTests','IntensityTests','AdvancedTests','GraphicsTests','SpotRegressionTests','SpotPageMatrix','SpotIntegrationTests' | ForEach-Object {"suite-$_"})+@('host','sweep','share','menu','geometry')
if($GiProject){$jobs+='coexist'}
$jobs | ForEach-Object -Parallel {
  $n=$_; $t=$using:t; $o=$using:o; $b=$using:b; $k=$using:k; $f="$o/$n.txt"; $h="$b/HostTests/Release/net10.0/HostTests.dll"
  switch -Wildcard ($n){
    'suite-*'  { dotnet "$b/Suites/Release/net10.0/Suites.dll" $n.Substring(6) *> $f }
    'host'     { dotnet $h host *> $f }
    'sweep'    { dotnet $h sweep "$t/HostTests/baseline-0.3.17.txt" *> $f }
    'coexist'  { dotnet $h coexist "$t/HostTests/baseline-0.3.17-with-exposure.txt" *> $f }
    'menu'     { dotnet "$b/MenuTests/Release/net10.0/MenuTests.dll" *> $f }
    'geometry' { python -I "$t/menu/geometry.py" *> $f }
    'share'    { dotnet "$b/ShareTests/Release/net10.0/ShareTests.dll" "$k/texts.txt" $using:dll *> $f
                 pwsh -NoProfile -File "$t/ShareTests/Layout.ps1" -Texts "$k/texts.txt" *> "$o/layout.txt" }
  } } -ThrottleLimit 6
$sum=foreach($n in $jobs+'layout'){ "$n : $((Get-Content "$o/$n.txt" | Select-String '^TOTAL|^PASS |^SUITE PASS' | Select-Object -Last $(if($n -like 'suite-*'){2}else{1})) -join ' | ')" }
if(-not $GiProject){$sum+='coexist : not run (no -GiProject)'}
$bad=@(Get-ChildItem $o -Filter *.txt | Select-String '^FAIL |Unhandled exception|Traceback').Count
$sum+="build : $((Get-Content "$o/plugin-build.txt" | Select-String 'Warning\(s\)|Error\(s\)') -join ' ')"
$sum+="FAILURES $bad"; $sum | Set-Content "$o/SUMMARY.txt"; $sum; if($bad -or @($sum -match ' : $').Count){exit 1}
