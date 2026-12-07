@echo off
rem Prepare la version a publier : dossier autonome + archive .zip + somme de controle.
rem Double-clic possible : le script se place lui-meme a la racine du depot (D143).
setlocal
cd /d "%~dp0.."

set VERSION=0.11.0
set NAME=CpcBasic-%VERSION%-win-x64
set OUT=release\%NAME%

echo.
echo === Nettoyage ===
if exist release rmdir /s /q release
mkdir "%OUT%"

echo.
echo === Publication de l'editeur (peut prendre une minute) ===
dotnet publish src\CpcIde -c Release -r win-x64 --self-contained true -p:DebugType=None -p:DebugSymbols=false -o "%OUT%"
if errorlevel 1 goto erreur

echo.
echo === Ajout des fichiers d'accompagnement ===
mkdir "%OUT%\examples"
copy "examples\*.bas" "%OUT%\examples\" >nul
if errorlevel 1 goto erreur
rem 0.8.0 : les fichiers de donnees des exemples (IMAGE.BIN pour charge.bas, LOAD, D208)
copy "examples\*.bin" "%OUT%\examples\" >nul
if errorlevel 1 goto erreur
rem D269 : les images compactees des exemples (NOEL.CMP pour noel.bas, UNPACK)
copy "examples\*.cmp" "%OUT%\examples\" >nul
if errorlevel 1 goto erreur
copy docs\COMPATIBILITE-LOCOMOTIVE.md "%OUT%\COMPATIBILITE.md" >nul
if errorlevel 1 goto erreur
copy packaging\LISEZMOI.txt "%OUT%\" >nul
if errorlevel 1 goto erreur
copy LICENSE "%OUT%\" >nul
if errorlevel 1 goto erreur
copy docs\RUNTIME-EXCEPTION.md "%OUT%\EXCEPTION-LIAISON.md" >nul
if errorlevel 1 goto erreur

echo.
echo === Creation de l'archive .zip ===
powershell -NoProfile -Command "Compress-Archive -Path '%OUT%' -DestinationPath 'release\%NAME%.zip' -Force"
if errorlevel 1 goto erreur

echo.
echo === Somme de controle SHA256 (a copier dans la description de la version) ===
certutil -hashfile "release\%NAME%.zip" SHA256

echo.
echo Termine : release\%NAME%.zip
goto fin

:erreur
echo.
echo ERREUR : la preparation a echoue. Copiez les messages ci-dessus.
pause
exit /b 1

:fin
echo.
pause
endlocal
