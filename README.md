# GIMP3-PhotoGIMP-Portable
<img src="[https://github.com](https://github.com/Diolinux/PhotoGIMP/blob/master/.local/share/icons/hicolor/256x256/256x256.png)" width="96" alt="PhotoGIMP Logo">

Lanceur C# natif et guide pour rendre GIMP 3+ 100 % portable sous Windows avec support du patch PhotoGIMP.

## Fonctionnalités
* **Exécutable natif sans console :** Compilé en exécutable Windows via `csc.exe` (`/target:winexe`), sans aucune fenêtre CMD au démarrage.
* **Isolation complète :** Redirige `GIMP3_DIRECTORY`, `GIMP3_CACHEDIR`, `LOCALAPPDATA`, `XDG_*` et `TEMP` dans un dossier local `Data\`. Aucune trace laissée sur le PC hôte.
* **Structure miroir :** Reproduit l'arborescence standard de Windows (`Data\Roaming\GIMP\3.2`, `Data\Local\GIMP\3.2`, `Data\Temp`).

## Préparation

### 1. Structure des dossiers
Créez un dossier racine (ex. `GIMP_Portable\`) et placez-y :
* `App\` : Le contenu de votre installation officielle de [GIMP 3+](https://www.gimp.org/downloads/) (`bin\`, `etc\`, `lib\`, `share\`).
* `launcher.cs` : Le code source du lanceur.
* `build.bat` *(optionnel)* : Le script permettant de compiler automatiquement le lanceur.
* `photogimp.ico` : L'[icône à intégrer](https://github.com/Diolinux/PhotoGIMP/releases/latest/download/photogimp.ico) à l'exécutable.

### 2. Isoler le cache Fontconfig
Sous Windows, Fontconfig ignore les variables d'environnement. Ouvrez `App\etc\fonts\fonts.conf` et remplacez la balise `<cachedir>` par :
```xml
<cachedir>../Data/Local/GIMP/3.2/fontconfig/cache</cachedir>
```
*(Adaptez `3.2` selon votre branche mineure de GIMP 3).*

### 3. Compiler le lanceur `.exe`
Ouvrez une invite de commandes (`cmd`) dans votre dossier racine et exécutez :
```batch
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /target:winexe /out:GIMP_Portable.exe /win32icon:photogimp.ico launcher.cs
```
*(Retirez `/win32icon:photogimp.ico` si vous n'utilisez pas d'icône personnalisée).*

Ou double-cliquez simplement sur **`build.bat`** pour compiler (il intègre automatiquement `photogimp.ico` s'il est présent dans le dossier).

Vous pouvez ensuite supprimer `launcher.cs` et `build.bat`.

### 4. Appliquer le patch PhotoGIMP
1. Lancez `GIMP_Portable.exe` une première fois pour générer `Data\Roaming\GIMP\3.2\`, puis fermez GIMP.
2. Téléchargez [PhotoGIMP](https://github.com/Diolinux/Photogimp).
3. Copiez le contenu du dossier `3.0` de l'archive directement dans `Data\Roaming\GIMP\3.2\` en écrasant les fichiers existants.
