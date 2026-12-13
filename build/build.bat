@echo off
setlocal

for %%I in ("%~dp0..") do set "ROOT=%%~fI"
set "PROJECT=%ROOT%\src\AsciiArt\AsciiArt.csproj"
set "OUT=%ROOT%\Release\AsciiArt"
set "ZIP=%ROOT%\Release\AsciiArt-win-x64.zip"

where dotnet >nul 2>nul
if errorlevel 1 (
    echo The .NET SDK was not found.
    echo Install the .NET 10 SDK from https://dotnet.microsoft.com/download/dotnet/10.0
    pause
    exit /b 1
)

if not exist "%ROOT%\Release" mkdir "%ROOT%\Release"
if exist "%OUT%" rmdir /s /q "%OUT%"
if exist "%ZIP%" del /q "%ZIP%"

dotnet publish "%PROJECT%" -c Release -r win-x64 --self-contained true ^
    -p:PublishSingleFile=true ^
    -p:IncludeNativeLibrariesForSelfExtract=true ^
    -p:EnableCompressionInSingleFile=true ^
    -p:DebugType=none ^
    -o "%OUT%"

if errorlevel 1 goto failed
if not exist "%OUT%\AsciiArt.exe" goto failed
if not exist "%OUT%\Fonts\catalog.txt" goto failed

powershell -NoProfile -Command "Compress-Archive -Path '%OUT%\*' -DestinationPath '%ZIP%' -Force"

echo.
echo Done.
echo   exe: %OUT%\AsciiArt.exe
echo   zip: %ZIP%
pause
exit /b 0

:failed
echo.
echo Build failed.
pause
exit /b 1
