@echo off
setlocal

set "CSC=C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"

if not exist "%CSC%" (
    echo [ERREUR] Compilateur C# introuvable : %CSC%
    pause
    exit /b 1
)

if not exist "launcher.cs" (
    echo [ERREUR] Fichier launcher.cs introuvable dans ce dossier.
    pause
    exit /b 1
)

if exist "photogimp.ico" (
    echo Compilation avec l'icone photogimp.ico...
    "%CSC%" /target:winexe /out:GIMP_Portable.exe /win32icon:photogimp.ico launcher.cs
) else (
    echo Compilation sans icone personnalisee...
    "%CSC%" /target:winexe /out:GIMP_Portable.exe launcher.cs
)

if %errorlevel% equ 0 (
    echo.
    echo [OK] GIMP_Portable.exe a ete genere avec succes !
    echo Vous pouvez maintenant supprimer launcher.cs et build.bat.
) else (
    echo.
    echo [ERREUR] Echec de la compilation.
)

pause
endlocal
