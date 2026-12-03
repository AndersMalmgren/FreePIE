@echo off
setlocal
cd /d "%~dp0.."

rem The installer takes everything in the Release output, remove what earlier builds left there
if exist FreePIE.GUI\bin\Release rmdir /s /q FreePIE.GUI\bin\Release

dotnet build FreePIE.sln -c Release -v:minimal -nologo || goto end
dotnet build BuildTools\Installer\Bundle\FreePIE.Bundle.wixproj -c Release -v:minimal -nologo || goto end

echo.
echo MSI:   %CD%\BuildTools\Installer\Package\bin\Release\FreePIE.msi
echo Setup: %CD%\BuildTools\Installer\Bundle\bin\Release\FreePIE.Setup.exe

:end
pause
