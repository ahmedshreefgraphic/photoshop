using System;
using System.IO;
using System.Reflection;

namespace RawDevelopShell
{
    internal static class AppPaths
    {
        public static string DataDir
        {
            get
            {
                return Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "RawDevelopStudio");
            }
        }

        public static string AssetsDir
        {
            get { return Path.Combine(DataDir, "assets"); }
        }

        public static string HtmlPath
        {
            get { return Path.Combine(AssetsDir, "index.html"); }
        }

        /// <summary>
        /// Writes the embedded index.html to disk, byte for byte, and returns the folder.
        /// The editor is always opened from this copy, so the file inside the app is
        /// exactly the file that was shipped.
        /// </summary>
        public static string EnsureAssets()
        {
            Directory.CreateDirectory(AssetsDir);

            Assembly asm = Assembly.GetExecutingAssembly();
            using (Stream s = asm.GetManifestResourceStream("index.html"))
            {
                if (s == null)
                {
                    throw new InvalidOperationException("index.html is missing from the program.");
                }

                string tmp = HtmlPath + ".tmp";
                using (FileStream f = File.Create(tmp))
                {
                    s.CopyTo(f);
                }

                try
                {
                    File.Move(tmp, HtmlPath, true);
                }
                catch (IOException)
                {
                    // Another copy of the program is running and holds the file.
                    try { File.Delete(tmp); } catch { }
                }
            }

            return AssetsDir;
        }
    }
}
