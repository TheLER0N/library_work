@echo off
rem Build LibraryApp without the VS IDE. Run from anywhere; script cds to project root.
rem ASCII-only text: cmd.exe reads .bat in OEM codepage, UTF-8 Russian breaks parsing.
setlocal enabledelayedexpansion
set "STARTDIR=%CD%"
cd /d "%~dp0"

set "CSC="
rem 1) csc.exe on PATH - present in Developer Command Prompt.
for /f "delims=" %%i in ('where csc.exe 2^>nul') do if not defined CSC set "CSC=%%i"
rem 2) Roslyn near MSBuild in the folder the prompt was opened from, e.g. C:\BuildTools.
if not defined CSC if exist "%STARTDIR%\MSBuild\Current\Bin\Roslyn\csc.exe" set "CSC=%STARTDIR%\MSBuild\Current\Bin\Roslyn\csc.exe"
rem 3) vswhere - finds VS / Build Tools in any install location.
set "VSWHERE=%ProgramFiles(x86)%\Microsoft Visual Studio\Installer\vswhere.exe"
if not defined CSC if exist "%VSWHERE%" for /f "usebackq delims=" %%i in (`"%VSWHERE%" -latest -products * -requires Microsoft.Component.MSBuild -find MSBuild\**\Bin\Roslyn\csc.exe 2^>nul`) do set "CSC=%%i"
rem 4) Default install paths.
for %%v in (2022 2019) do for %%e in (Community Professional Enterprise BuildTools) do if not defined CSC if exist "%ProgramFiles(x86)%\Microsoft Visual Studio\%%v\%%e\MSBuild\Current\Bin\Roslyn\csc.exe" set "CSC=%ProgramFiles(x86)%\Microsoft Visual Studio\%%v\%%e\MSBuild\Current\Bin\Roslyn\csc.exe"

if not defined CSC goto :nocsc

if not exist bin\Release mkdir bin\Release
set "ROOT=%CD%\"
> build.rsp (
  echo /nologo /target:winexe /langversion:7.3 /optimize+ /warn:4
  echo /out:bin\Release\LibraryApp.exe
  echo /r:System.dll /r:System.Core.dll /r:System.Data.dll /r:System.Drawing.dll
  echo /r:System.Windows.Forms.dll /r:System.Configuration.dll /r:System.Xml.dll
)
rem Relative paths in the response file: stays ASCII even when the project path is Cyrillic.
for /f "delims=" %%f in ('dir /s /b *.cs ^|    findstr /v /i /c:"\obj\" /c:"\bin\" /c:"\Database\"') do (
  set "p=%%f"
  echo "!p:%ROOT%=!">> build.rsp
)

"%CSC%" @build.rsp
if errorlevel 1 goto :fail
rem Config must sit next to the exe, otherwise the connection string is not found.
copy /y App.config bin\Release\LibraryApp.exe.config >nul
echo.
echo [OK] bin\Release\LibraryApp.exe
pause
exit /b 0

:nocsc
echo [ERROR] Roslyn csc.exe not found.
echo Open "Developer Command Prompt for VS" and run this script again,
echo or build the solution in Visual Studio with F5.
pause
exit /b 1

:fail
echo [ERROR] Build failed. See compiler messages above.
pause
exit /b 1