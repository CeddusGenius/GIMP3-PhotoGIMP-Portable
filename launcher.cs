using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

class Program
{
    static void Main()
    {
        string baseDir = AppDomain.CurrentDomain.BaseDirectory;
        string appExe = Path.Combine(baseDir, @"App\bin\gimp.exe");
        string dataDir = Path.Combine(baseDir, "Data");

        string roamingDir = Path.Combine(dataDir, @"Roaming\GIMP\3.2");
        string localDir = Path.Combine(dataDir, "Local");
        string cacheDir = Path.Combine(localDir, @"GIMP\3.2");
        string tempDir = Path.Combine(dataDir, "Temp");

        Directory.CreateDirectory(roamingDir);
        Directory.CreateDirectory(cacheDir);
        Directory.CreateDirectory(tempDir);

        if (!File.Exists(appExe))
        {
            MessageBox.Show("Introuvable : " + appExe, "GIMP Portable", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        ProcessStartInfo psi = new ProcessStartInfo(appExe);
        psi.WorkingDirectory = Path.GetDirectoryName(appExe);
        psi.UseShellExecute = false;

        psi.EnvironmentVariables["GIMP3_DIRECTORY"] = roamingDir;
        psi.EnvironmentVariables["GIMP3_CACHEDIR"] = cacheDir;
        psi.EnvironmentVariables["LOCALAPPDATA"] = localDir;
        psi.EnvironmentVariables["XDG_CACHE_HOME"] = localDir;
        psi.EnvironmentVariables["XDG_DATA_HOME"] = localDir;
        psi.EnvironmentVariables["TEMP"] = tempDir;
        psi.EnvironmentVariables["TMP"] = tempDir;

        Process.Start(psi);
    }
}
