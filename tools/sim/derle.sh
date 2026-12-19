#!/bin/bash
# NuGet'siz derleme: Roslyn csc + paylasilan .NET calisma zamani referanslari
cd "$(dirname "$0")"
CSC=$(ls /usr/lib/dotnet/sdk/*/Roslyn/bincore/csc.dll | head -1)
RT=$(ls -d /usr/lib/dotnet/shared/Microsoft.NETCore.App/8.* | head -1)
REFS=""; for f in $RT/*.dll; do case $(basename $f) in Microsoft.VisualBasic*|*Native*) ;; *) REFS="$REFS -r:$f";; esac; done
mkdir -p out
dotnet $CSC -nologo -noconfig -nostdlib -optimize+ -langversion:9.0 -target:exe $REFS -out:out/sim.dll ../../PirilHali/Assets/PirilHali/Scripts/Core/PHCarpet.cs Program.cs 2>&1 | grep -v "warning" | head -30
V=$(basename $RT)
printf '{"runtimeOptions":{"tfm":"net8.0","framework":{"name":"Microsoft.NETCore.App","version":"%s"}}}' "$V" > out/sim.runtimeconfig.json
