@echo off
rem Inicia o app com o Node 22 portatil e o Angular CLI do projeto (ignora o ng global).
cd /d "%~dp0"
set "NODE22=%TEMP%\node22\node_modules\node\bin\node.exe"
if not exist "%NODE22%" (
  echo Baixando Node 22 portatil...
  call npm install node@22 --prefix "%TEMP%\node22" --silent
)
set NG_CLI_ANALYTICS=false
"%NODE22%" node_modules\@angular\cli\bin\ng.js serve --open
