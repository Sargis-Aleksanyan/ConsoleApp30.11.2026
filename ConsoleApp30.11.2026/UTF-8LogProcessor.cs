using System.Text;

namespace ConsoleApp30._11._2026
{
    internal class UTF_8LogProcessor
    {
        public static void Run()
        {
            using(StreamWriter writer = new StreamWriter("log.txt", false, Encoding.UTF8))
            {
                writer.WriteLine("Monday");
                writer.WriteLine("Tuesday ERROR");
                writer.WriteLine("Wednesday");
                writer.WriteLine("Четверг");
                writer.WriteLine("Friday ERROR");
            }

            using (StreamReader reader = new StreamReader("log.txt", Encoding.UTF8))
            {
                string? line;
                int ErrorCount = 0;

                while ((line = reader.ReadLine()) != null)
                {
                    Console.WriteLine(line);

                    if (line.Contains("ERROR"))
                        ErrorCount++;
                }
                Console.WriteLine(ErrorCount);
            }
        }
    }
}
