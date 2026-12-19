@echo off
setlocal EnableExtensions
cd /d "%~dp0"
set "CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not exist "%CSC%" exit /b 1
if not exist out mkdir out
if not exist out exit /b 1

set "COMMON=/nologo /codepage:65001 /optimize+ /platform:anycpu"
set "APP=/r:System.Drawing.dll /r:System.Windows.Forms.dll /resource:EyeRest.ico,EyeRest.EyeRest.ico"
set "SOURCES=Program.cs TimerEngine.cs Illustration.cs Routine.cs Voice.cs"
for %%F in (audio\*.wav) do call :resource "%%F"
"%CSC%" %COMMON% /target:winexe /win32icon:EyeRest.ico /out:out\EyeRest.exe %APP% %SOURCES%
if errorlevel 1 exit /b 1
if /i not "%~1"=="test" exit /b 0

"%CSC%" %COMMON% /out:out\TimerTests.exe TimerEngine.cs tests\TimerTests.cs
if errorlevel 1 exit /b 1
out\TimerTests.exe
if errorlevel 1 exit /b 1
"%CSC%" %COMMON% /main:EyeRest.WindowTests /out:out\WindowTests.exe %APP% %SOURCES% tests\WindowTests.cs
if errorlevel 1 exit /b 1
out\WindowTests.exe
exit /b %errorlevel%

:resource
set "APP=%APP% /resource:%~1,%~nx1"
exit /b 0
