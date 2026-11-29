@echo off
rem setup-db.bat : creates LibraryDb on the chosen server, updates App.config.
rem All ASCII. SQL is executed by the helper below, compiled with Roslyn csc.
rem Helper source lives in Database\DbSetup.txt (NOT .cs): the app build compiles
rem every .cs in the project, and a second Main would break it with CS0017.
setlocal
cd /d "%~dp0"
copy /y Database\DbSetup.txt "%TEMP%\DbSetup.cs" >nul
if errorlevel 1 goto :nosrc
echo === LibraryApp DB setup ===
echo Where is SQL Server?
echo  1 - .\SQLEXPRESS on this PC (default, your SSMS server)
echo  2 - (localdb)\MSSQLLocalDB on this PC
echo  3 - other server, e.g. college: 192.168.1.10\SQLEXPRESS
set /p CH=Type 1, 2 or 3, press Enter [1]: 
if "%CH%"=="" set CH=1
if "%CH%"=="1" set "SERVER=.\SQLEXPRESS"
if "%CH%"=="2" set "SERVER=(localdb)\MSSQLLocalDB"
if "%CH%"=="3" set /p SERVER=Type server address, press Enter: 
echo.
echo How to log in to that server?
echo  1 - Windows account, no password (default)
echo  2 - SQL login and password, e.g. sa
set /p AU=Type 1 or 2, press Enter [1]: 
if not "%AU%"=="2" set AU=1
set "DBUSER="
set "DBPASS="
if "%AU%"=="2" set /p DBUSER=SQL login: 
if "%AU%"=="2" set /p DBPASS=SQL password: 
echo.
echo Server: %SERVER%
echo Login type: %AU% (1=Windows, 2=SQL login)
echo.

set "CSC="
for /f "delims=" %%i in ('where csc.exe 2^>nul') do if not defined CSC set "CSC=%%i"
if not defined CSC if exist "%CD%\MSBuild\Current\Bin\Roslyn\csc.exe" set "CSC=%CD%\MSBuild\Current\Bin\Roslyn\csc.exe"
set "VSWHERE=%ProgramFiles(x86)%\Microsoft Visual Studio\Installer\vswhere.exe"
if not defined CSC if exist "%VSWHERE%" for /f "usebackq delims=" %%i in (`"%VSWHERE%" -latest -products * -requires Microsoft.Component.MSBuild -find MSBuild\**\Bin\Roslyn\csc.exe 2^>nul`) do set "CSC=%%i"
for %%v in (2022 2019) do for %%e in (Community Professional Enterprise BuildTools) do if not defined CSC if exist "%ProgramFiles(x86)%\Microsoft Visual Studio\%%v\%%e\MSBuild\Current\Bin\Roslyn\csc.exe" set "CSC=%ProgramFiles(x86)%\Microsoft Visual Studio\%%v\%%e\MSBuild\Current\Bin\Roslyn\csc.exe"
if not defined CSC goto :nocsc

"%CSC%" /nologo /warn:4 /out:"%TEMP%\dbsetup.exe" /r:System.dll /r:System.Core.dll /r:System.Data.dll /r:System.Xml.dll "%TEMP%\DbSetup.cs"
if errorlevel 1 goto :fail
rem No trailing backslash inside quotes: it escapes the quote and breaks the path.
"%TEMP%\dbsetup.exe" "%SERVER%" "%AU%" "%DBUSER%" "%DBPASS%" "%CD%"
if errorlevel 1 goto :fail
goto :done

:nosrc
echo [ERROR] Database\DbSetup.txt not found.
goto :done
:nocsc
echo [ERROR] Roslyn csc.exe not found. Run this from Developer Command Prompt.
goto :done
:fail
echo [ERROR] Setup failed. See messages above.
:done
echo.
pause