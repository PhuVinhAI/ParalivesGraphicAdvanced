# Compile - ubuntu

```bash
mkdir -p bin/Debug
mcs -target:library -out:bin/Debug/ParalivesGraphicAdvanced.dll -nostdlib \
    -r:$(ls libs/*.dll | grep -v 0Harmony20 | tr '\n' ',' | sed 's/,$//') \
    Plugin.cs Properties/AssemblyInfo.cs
```
