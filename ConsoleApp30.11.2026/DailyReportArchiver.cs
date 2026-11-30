namespace ConsoleApp30._11._2026
{
    internal class DailyReportArchiver
    {
        public static void Run()
        {
            string folderPath = "reports";

            Directory.CreateDirectory(folderPath);

            string filepath = Path.Combine(folderPath, "daily_report.txt");

            string reportContent = string.Join(Environment.NewLine,
            [
                "Date: 2026-11-30",
                "Tasks completed: 12",
                "Status: All systems operational"
            ]);

            File.WriteAllText(filepath, reportContent);

            string readContent = File.ReadAllText(filepath);

            if (readContent == reportContent)
            {
                Console.WriteLine("Saved Ok");
            }
            else
            {
                Console.WriteLine("Verification failed");
            }
        }
    }
}
