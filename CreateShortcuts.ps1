# PowerShell скрипт для создания ярлыков TacticalSketcherApp
# Запустите этот скрипт от имени администратора

param(
    [string]$InstallPath = $PSScriptRoot,
    [string]$AppName = "TacticalSketcherApp"
)

# Путь к исполняемому файлу
$exePath = Join-Path $InstallPath "TacticalSketcherApp.exe"

# Проверка существования exe файла
if (!(Test-Path $exePath)) {
    Write-Host "Ошибка: Файл $exePath не найден!" -ForegroundColor Red
    exit 1
}

# Создание ярлыка на рабочем столе
$desktopPath = [Environment]::GetFolderPath("Desktop")
$desktopShortcut = Join-Path $desktopPath "$AppName.lnk"

$shell = New-Object -ComObject WScript.Shell
$shortcut = $shell.CreateShortcut($desktopShortcut)
$shortcut.TargetPath = $exePath
$shortcut.WorkingDirectory = $InstallPath
$shortcut.Description = "Тактическое планирование и рисование"
$shortcut.Save()

Write-Host "✓ Ярлык создан на рабочем столе: $desktopShortcut" -ForegroundColor Green

# Создание ярлыка в меню Пуск
$startMenuPath = [Environment]::GetFolderPath("StartMenu")
$startMenuShortcut = Join-Path $startMenuPath "$AppName.lnk"

$shortcut = $shell.CreateShortcut($startMenuShortcut)
$shortcut.TargetPath = $exePath
$shortcut.WorkingDirectory = $InstallPath
$shortcut.Description = "Тактическое планирование и рисование"
$shortcut.Save()

Write-Host "✓ Ярлык создан в меню Пуск: $startMenuShortcut" -ForegroundColor Green

Write-Host ""
Write-Host "🎉 Установка завершена!" -ForegroundColor Cyan
Write-Host "Теперь вы можете запускать $AppName через ярлыки на рабочем столе или в меню Пуск." -ForegroundColor Cyan










