@echo off
title MedIA-Local - Instalador y Lanzador
color 0B
cls
echo.
echo  =========================================================================
echo    MedIA-Local - Sistema de Triaje Medico con IA Local
echo    Sebastián Alexander Luciano Aquino (MT-2024-00100)
echo    INF-4350 - Tecnologias de la IA - UFHEC Campus Metropolitano
echo  =========================================================================
echo.

:: ── PASO 1: Verificar si Ollama ya está instalado ─────────────────────────
where ollama >nul 2>&1
if %ERRORLEVEL% == 0 (
    echo  [OK] Ollama ya esta instalado.
    goto :INICIAR_OLLAMA
)

:: ── PASO 2: Instalar Ollama desde el instalador descargado ────────────────
echo  [INFO] Ollama no detectado. Instalando Ollama...
echo.

set INSTALLER="%~dp0..\OllamaSetup.exe"
if exist %INSTALLER% (
    echo  Ejecutando instalador de Ollama. Sigue las instrucciones en pantalla.
    echo  IMPORTANTE: Acepta y haz clic en "Install" cuando aparezca la ventana.
    echo.
    %INSTALLER%
    timeout /t 5 /nobreak >nul
) else (
    echo  [AVISO] Instalador no encontrado. Saltando paso de instalacion.
    echo  Puedes descargar Ollama manualmente desde: https://ollama.com
    goto :MODO_SIMULACION
)

:: ── PASO 3: Verificar instalación ─────────────────────────────────────────
where ollama >nul 2>&1
if %ERRORLEVEL% NEQ 0 (
    echo  [AVISO] Ollama no pudo instalarse. Continuando en Modo Simulacion.
    goto :MODO_SIMULACION
)

:INICIAR_OLLAMA
echo.
echo  ─────────────────────────────────────────────────────────────────────────
echo  [PASO] Iniciando servidor Ollama local (http://localhost:11434)...
echo  ─────────────────────────────────────────────────────────────────────────

:: Iniciar Ollama en background si no está corriendo
curl -s http://localhost:11434/api/tags >nul 2>&1
if %ERRORLEVEL% NEQ 0 (
    echo  Iniciando Ollama en segundo plano...
    start /min "" ollama serve
    timeout /t 4 /nobreak >nul
)

:: ── PASO 4: Descargar modelo llama3 si no existe ──────────────────────────
echo.
echo  [PASO] Verificando modelo llama3 en Ollama...
ollama list | find "llama3" >nul 2>&1
if %ERRORLEVEL% NEQ 0 (
    echo  El modelo llama3 no esta descargado todavía.
    echo  Descargando modelo llama3 (~4.7 GB). Esto solo ocurre una sola vez.
    echo  Por favor espera, puede tomar varios minutos...
    echo.
    ollama pull llama3
) else (
    echo  [OK] Modelo llama3 disponible y listo.
)
goto :ABRIR_GUI

:MODO_SIMULACION
echo.
echo  ─────────────────────────────────────────────────────────────────────────
echo  [MODO SIMULACION] La app funcionara con respuestas simuladas locales.
echo  ─────────────────────────────────────────────────────────────────────────

:ABRIR_GUI
echo.
echo  ─────────────────────────────────────────────────────────────────────────
echo  [INICIANDO] Abriendo interfaz grafica MedIA-Local...
echo  ─────────────────────────────────────────────────────────────────────────
echo.
cd /d "%~dp0PrototipoCsharpGUI"
dotnet run --project .
echo.
echo  La aplicacion fue cerrada.
pause
