@echo off
cd /d "%~dp0"
set "FW=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319"
if not exist build mkdir build
"%FW%\csc.exe" /nologo /target:winexe /define:TILT /out:build\TiltMeter.exe TiltMeter.cs
exit /b %errorlevel%
