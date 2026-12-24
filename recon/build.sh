#!/bin/bash
# Fast 2-second Roslyn compile-check of Assets/Scripts/Assembly-CSharp against
# Unity 2023.2.22f1's BCL + UnityEngine modules + real UPM ScriptAssemblies + Assets/Plugins.
# Also updates il2kit's args.rsp so `il2kit build` and `il2kit errsites` work.
set -e
P="$(cd "$(dirname "$0")/.." && pwd)"
W="/home/aj/megabonk-work/il2kit-work"
UE="/home/aj/Unity/Hub/Editor/2023.2.22f1/Editor/Data/Managed/UnityEngine"
BCL="/home/aj/Unity/Hub/Editor/2023.2.22f1/Editor/Data/NetStandard/ref/2.1.0"
SHIMS="/home/aj/Unity/Hub/Editor/2023.2.22f1/Editor/Data/NetStandard/compat/2.1.0/shims"
CSC="/home/aj/Unity/Hub/Editor/2023.2.22f1/Editor/Data/DotNetSdkRoslyn/csc.dll"
SA="/home/aj/megabonk-work/upm-resolve/Library/ScriptAssemblies"
PC="/home/aj/megabonk-work/upm-resolve/Library/PackageCache"
DOTNET="/home/aj/.local/bin/dotnet"
mkdir -p "$W"
{
  echo "-target:library -nostdlib -noconfig -langversion:9.0 -unsafe -nowarn:0169,0649,0414,0108,0114 -deterministic"
  echo "-define:UNITY_2023_2_OR_NEWER;UNITY_2023_1_OR_NEWER;UNITY_2022_3_OR_NEWER;UNITY_2021_3_OR_NEWER;UNITY_5_3_OR_NEWER;UNITY_STANDALONE_LINUX;UNITY_STANDALONE"
  echo "-out:\"$W/Assembly-CSharp.dll\""
  echo "-r:\"$BCL/netstandard.dll\""
  for d in "$SHIMS/netstandard"/*.dll; do echo "-r:\"$d\""; done
  for f in mscorlib System System.Core System.Data System.Drawing System.Numerics System.Runtime.Serialization System.Xml System.Xml.Linq; do
    echo "-r:\"$SHIMS/netfx/$f.dll\""
  done
  for d in "$UE"/UnityEngine*.dll; do echo "-r:\"$d\""; done
  for d in "$SA"/*.dll; do
    case "$(basename "$d")" in Assembly-CSharp*.dll|*Editor*.dll|*Test*.dll) continue;; esac
    echo "-r:\"$d\""
  done
  for d in "$PC"/com.unity.nuget.newtonsoft-json@*/Runtime/Newtonsoft.Json.dll; do
    [ -f "$d" ] && echo "-r:\"$d\""
  done
  for d in "$P/Assets/Plugins"/*.dll; do
    [ -f "$d" ] || continue
    case "$(basename "$d")" in __Generated.dll|System.*.dll) continue;; esac
    echo "-r:\"$d\""
  done
  find "$P/Assets/Scripts/Assembly-CSharp" -name '*.cs' | sort | sed "s|^$P/||; s/.*/\"&\"/"
} > "$W/args.rsp"

cd "$P"
set +e
DOTNET_CLI_TELEMETRY_OPTOUT=1 "$DOTNET" "$CSC" @"$W/args.rsp" > "$W/out.txt" 2>&1
rc=$?
grep ': error ' "$W/out.txt" | sort -u > "$W/errs.txt"
grep ': warning ' "$W/out.txt" | sort -u > "$W/warns.txt"
{
  echo "rc=$rc errors=$(wc -l < "$W/errs.txt") warnings=$(wc -l < "$W/warns.txt")"
  grep -o 'error CS[0-9]*' "$W/errs.txt" | sort | uniq -c | sort -rn | head -20
} | tee "$W/summary.txt"
exit $rc
