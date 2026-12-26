@echo off
rem Build SuggestWords without opening Visual Studio.
setlocal
pushd "%~dp0"

where msbuild >nul 2>nul
if not errorlevel 1 goto use_msbuild

where dotnet >nul 2>nul
if not errorlevel 1 goto use_dotnet

echo [x] Neither MSBuild nor dotnet was found.
echo     Install Visual Studio 2022 or the .NET SDK, or just open SuggestWords.sln.
goto done

:use_msbuild
echo [i] Building with MSBuild ...
msbuild "SuggestWords.sln" /p:Configuration=Release /p:Platform="Any CPU" /m
goto done

:use_dotnet
echo [i] Building with dotnet build ...
dotnet build "SuggestWords.sln" -c Release
goto done

:done
echo.
echo Executable: src\SuggestWords\bin\Release\net48\SuggestWords.exe
popd
endlocal
