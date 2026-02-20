@echo off
REM Unit Test Runner Script for Restaurant Billing System
REM Run this to execute all unit tests

setlocal enabledelayedexpansion

set TEST_DLL="ResturentBillingSystem.Tests\bin\Debug\ResturentBillingSystem.Tests.dll"
set VSTEST_PATH="%ProgramFiles(x86)%\Microsoft Visual Studio\2019\Community\Common7\IDE\CommonExtensions\Microsoft\TestWindow\vstest.console.exe"

if not exist %TEST_DLL% (
    echo Test DLL not found: %TEST_DLL%
    echo Please build the test project first (Ctrl+Shift+B in Visual Studio)
    exit /b 1
)

if not exist %VSTEST_PATH% (
    echo VSTest console not found. Trying alternative path...
    set VSTEST_PATH="%ProgramFiles(x86)%\Microsoft Visual Studio\2022\Community\Common7\IDE\CommonExtensions\Microsoft\TestWindow\vstest.console.exe"
)

if not exist %VSTEST_PATH% (
    echo Cannot find VSTest console. Make sure Visual Studio is installed.
    exit /b 1
)

echo Running unit tests...
%VSTEST_PATH% %TEST_DLL% /Logger:console /Parallel

if %ERRORLEVEL% EQU 0 (
    echo.
    echo Tests passed!
) else (
    echo.
    echo Tests failed with code: %ERRORLEVEL%
)

exit /b %ERRORLEVEL%
