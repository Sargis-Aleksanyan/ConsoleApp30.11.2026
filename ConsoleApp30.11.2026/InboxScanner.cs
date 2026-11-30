namespace ConsoleApp30._11._2026
{
    internal class InboxScanner
    {
        public static void Run()
        {
            string folderpath = "inbox";

            Directory.CreateDirectory(folderpath);

            int count = 0;

            foreach(string path in Directory.EnumerateFiles(folderpath))
            {
                Console.WriteLine(Path.GetFileName(path));
                FileInfo info = new FileInfo(path);
                Console.WriteLine(info.Length);
                count++;
            }

            Console.WriteLine(count);
        }
    }
}
