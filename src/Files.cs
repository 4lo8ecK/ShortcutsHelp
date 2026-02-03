using System;
using System.IO;

namespace ShortcutsHelp.src
{
    internal static class Files
    {
        public static string GetAppDataPath()
        {
            return Environment.GetFolderPath(
                Environment.SpecialFolder.ApplicationData);
        }
        public static bool DirExsists(string path)
        {
            return Directory.Exists(path);
        }
        public static void MkDir(string path)
        {
            if (!DirExsists(path))
            {
                Directory.CreateDirectory(path);
            }
        }


        public static void AddToFile(string path, string data)
        {
            File.AppendAllText(path, data+"\n");
        }
        public static List<string> ReadLines(string path)
        {
            List<string> lines = new List<string>();
            using (StreamReader reader = new StreamReader(path))
            {
                string line;
                while ((line = reader.ReadLine()) != null) 
                {
                    lines.Add(line);
                }
            }
            return lines;
        }
    }
}
