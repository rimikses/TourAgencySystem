using System;
using System.Collections.Generic;
using System.IO;

namespace TourAgencySystem
{
    public static class AppSettings
    {
        private static readonly string SettingsFile = "appsettings.txt";

        public static string LastUsername
        {
            get
            {
                try
                {
                    if (File.Exists(SettingsFile))
                    {
                        string[] lines = File.ReadAllLines(SettingsFile);
                        if (lines.Length > 0)
                            return lines[0];
                    }
                }
                catch { }
                return "";
            }
            set
            {
                try
                {
                    List<string> lines = new List<string> { value, LastRole.ToString() };
                    File.WriteAllLines(SettingsFile, lines);
                }
                catch { }
            }
        }

        public static int LastRole
        {
            get
            {
                try
                {
                    if (File.Exists(SettingsFile))
                    {
                        string[] lines = File.ReadAllLines(SettingsFile);
                        if (lines.Length > 1 && int.TryParse(lines[1], out int result))
                            return result;
                    }
                }
                catch { }
                return 0;
            }
            set
            {
                try
                {
                    List<string> lines = new List<string> { LastUsername, value.ToString() };
                    File.WriteAllLines(SettingsFile, lines);
                }
                catch { }
            }
        }
    }
}