@echo off
chcp 65001 >nul
title Atualizador - MyASUS Gemini Tool
echo.
echo ========================================
echo  Verificando atualizacoes...
echo ========================================
echo.

cd /d "%~dp0"

git fetch origin main 2>nul
if errorlevel 1 (
    echo Falha ao conectar. Verifique sua internet.
    pause
    exit /b 1
)

for /f "delims=" %%i in ('git rev-parse HEAD') do set LOCAL=%%i
for /f "delims=" %%i in ('git rev-parse origin/main') do set REMOTE=%%i

if "%LOCAL%"=="%REMOTE%" (
    echo Voce ja esta na versao mais recente.
) else (
    echo Nova versao disponivel. Atualizando...
    git pull origin main
    if errorlevel 1 (
        echo Falha na atualizacao.
    ) else (
        echo.
        echo Atualizado com sucesso!
    )
)

echo.
pause
