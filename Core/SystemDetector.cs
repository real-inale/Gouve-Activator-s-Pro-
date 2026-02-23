using System;

namespace GouveActivatorPro.Core
{
    public enum WindowsVersion
    {
        Windows10,
        Windows11
    }

    public static class SystemDetector
    {
        public static WindowsVersion DetectWindowsVersion()
        {
            try
            {
                var osVersion = Environment.OSVersion;
                int majorVersion = osVersion.Version.Major;
                int minorVersion = osVersion.Version.Minor;
                int buildNumber = osVersion.Version.Build;

                // Windows 11 tem build number >= 22000
                if (buildNumber >= 22000)
                    return WindowsVersion.Windows11;
                else if (majorVersion == 10)
                    return WindowsVersion.Windows10;
                else
                    return WindowsVersion.Windows10; // Default
            }
            catch
            {
                return WindowsVersion.Windows10;
            }
        }

        public static bool IsAdministrator()
        {
            try
            {
                var identity = System.Security.Principal.WindowsIdentity.GetCurrent();
                var principal = new System.Security.Principal.WindowsPrincipal(identity);
                return principal.IsInRole(System.Security.Principal.WindowsBuiltInRole.Administrator);
            }
            catch
            {
                return false;
            }
        }
    }
}
