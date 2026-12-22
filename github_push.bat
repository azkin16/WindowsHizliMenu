@echo off
chcp 65001 >nul
cd /d "%~dp0"

echo ==========================================
echo   WinHizliMenu - GitHub Push Araci
echo ==========================================
echo.

git status -s
echo.

set /p MSG="Commit mesaji (bos birakilirsa otomatik tarih atanir): "
if "%MSG%"=="" (
    for /f "tokens=1-3 delims=." %%a in ("%date%") do set TARIH=%%c-%%b-%%a
    set MSG=Guncelleme %date% %time:~0,5%
)

echo.
echo [1/3] Degisiklikler ekleniyor...
git add -A

echo [2/3] Commit olusturuluyor: "%MSG%"
git commit -m "%MSG%"

echo [3/3] GitHub'a gonderiliyor...
git push

echo.
if %errorlevel% equ 0 (
    echo [OK] GitHub push basariyla tamamlandi!
) else (
    echo [HATA] Push sirasinda bir sorun olustu.
)
pause
