#!/bin/bash
U=/home/admin/Unity/Hub/Editor/6000.6.8f1/Editor/Data
D=$(cd "$(dirname "$0")" && pwd)
cd $D/../../PocketCompany
mkdir -p $D/out
{ grep -v '"Assets/' Library/Bee/artifacts/2400b0aE.dag/Assembly-CSharp.rsp | grep -v "^-out:\|^-refout:"; echo "-out:$D/out/game.dll"; find Assets/Scripts -name "*.cs" | sed 's/.*/"&"/'; } > $D/out/game.rsp
$U/DotNetSdk/dotnet $U/DotNetSdk/sdk/8.0.318/Roslyn/bincore/csc.dll @$D/out/game.rsp 2>&1 | grep -E "error" | sort -u | head -30
echo "game compile done"
