#!/bin/bash
set -e
U=/home/admin/Unity/Hub/Editor/6000.6.8f1/Editor/Data
D=$(cd "$(dirname "$0")" && pwd)
A=$D/../../PocketCompany/Assets
MAIN=${1:-Smoke}
REF=$U/DotNetSdk/packs/Microsoft.NETCore.App.Ref/8.0.21/ref/net8.0
mkdir -p $D/out
{
  echo "-nologo -langversion:9 -nullable:disable -nowarn:CS8632 -out:$D/out/sim.dll -target:exe -main:Program$MAIN"
  for f in $REF/*.dll; do echo "-r:$f"; done
  find $A/Scripts/Business $A/Scripts/Economy $A/Scripts/Core/Calendar -name "*.cs"
  echo $A/Editor/CompanySmokeTest.cs
  echo $D/Shim.cs
  ls $D/*.cs | grep -v Shim.cs
} > $D/out/sim.rsp
$U/DotNetSdk/dotnet $U/DotNetSdk/sdk/8.0.318/Roslyn/bincore/csc.dll @$D/out/sim.rsp
cat > $D/out/sim.runtimeconfig.json <<J
{"runtimeOptions":{"tfm":"net8.0","framework":{"name":"Microsoft.NETCore.App","version":"8.0.21"}}}
J
$U/DotNetSdk/dotnet $D/out/sim.dll
