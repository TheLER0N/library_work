@echo off
rem accounts.bat : list users, reset password, change login. Uses App.config connection.
rem Helper source is Database\AccManage.txt (NOT .cs) so the app build stays intact.
setlocal
cd /d "%~dp0"
copy /y Database\AccManage.txt "%TEMP%\AccManage.cs" >nul
if errorlevel 1 goto :nosrc

set "CSC="
for /f "delims=" %%i in ('where csc.exe 2^>nul') do if not defined CSC set "CSC=%%i"
if not defined CSC if exist "%CD%\MSBuild\Current\Bin\Roslyn\csc.exe" set "CSC=%CD%\MSBuild\Current\Bin\Roslyn\csc.exe"
set "VSWHERE=%ProgramFiles(x86)%\Microsoft Visual Studio\Installer\vswhere.exe"
if not defined CSC if exist "%VSWHERE%" for /f "usebackq delims=" %%i in (`"%VSWHERE%" -latest -products * -requires Microsoft.Component.MSBuild -find MSBuild\**\Bin\Roslyn\csc.exe 2^>nul`) do set "CSC=%%i"
for %%v in (2022 2019) do for %%e in (Community Professional Enterprise BuildTools) do if not defined CSC if exist "%ProgramFiles(x86)%\Microsoft Visual Studio\%%v\%%e\MSBuild\Current\Bin\Roslyn\csc.exe" set "CSC=%ProgramFiles(x86)%\Microsoft Visual Studio\%%v\%%e\MSBuild\Current\Bin\Roslyn\csc.exe"
if not defined CSC goto :nocsc

rem PasswordHasher.cs compiled together so the reset uses the exact same PBKDF2 as the app.
"%CSC%" /nologo /warn:4 /out:"%TEMP%\accman.exe" /r:System.dll /r:System.Core.dll /r:System.Data.dll /r:System.Xml.dll "%TEMP%\AccManage.cs" Security\PasswordHasher.cs
if errorlevel 1 goto :fail
"%TEMP%\accman.exe" "%CD%"
goto :done

:nosrc
echo [ERROR] Database\AccManage.txt not found.
goto :done
:nocsc
echo [ERROR] Roslyn csc.exe not found. Run this from Developer Command Prompt.
goto :done
:fail
echo [ERROR] Build of accounts tool failed. See messages above.
:done
echo.
pause