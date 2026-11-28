@echo off
chcp 65001 > nul
echo Запуск сервера VetClinic API...

:: Запускаем API в свёрнутом окне
start /min "VetClinic API" dotnet run --project "C:\Work\Vet\src\VetClinic.Api\VetClinic.Api.csproj" -c Release --no-build

:: Ждём 3 секунды, пока сервер поднимется
timeout /t 3 /nobreak > nul

echo Запуск клиентского приложения...
start "" "C:\Work\Vet\src\VetClinic.Wpf\bin\Release\net10.0-windows\VetClinic.Wpf.exe"