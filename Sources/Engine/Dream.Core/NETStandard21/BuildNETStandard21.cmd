del Dream.Core.NETStandard21.dll
del Dream.Core.NETStandard21.deps.json
del Dream.Core.NETStandard21.pdb
del Dream.Core.xml
copy ..\Dream.Core.csproj ..\Dream.Core.NETStandard21.csproj
powershell -Command "(Get-Content '..\Dream.Core.NETStandard21.csproj') -replace 'net8.0', 'netstandard2.1' | Set-Content '..\Dream.Core.NETStandard21.csproj'"
dotnet build-server shutdown
rd /s /q "..\obj"
dotnet build "..\Dream.Core.NETStandard21.csproj" -c Release -p:TargetFramework=netstandard2.1 -p:OutputPath=".\NETStandard21" -p:AppendTargetFrameworkToOutputPath=false -p:UseSharedCompilation=false --no-incremental
rd /s /q "..\obj"
del ..\Dream.Core.NETStandard21.csproj
del Dream.Core.xml