namespace ConsoleApp30._11._2026
{
    internal class PartialBinaryDownloader
    {
        public static void Run()
        {
            byte[] A = new byte[] { 10, 20, 30, 40 };
            byte[] B = new byte[] { 50, 60, 70, 80 };

            using(FileStream fileStream = new FileStream("data.bin", FileMode.OpenOrCreate, FileAccess.Write))
            {
                fileStream.Position = 0;
                fileStream.Write(A);
                fileStream.Position = 1024;
                fileStream.Write(B);
            }

            byte[] A1 = new byte[A.Length];
            byte[] B1 = new byte[B.Length];
            using(FileStream fileStream = new FileStream("data.bin", FileMode.Open, FileAccess.Read))
            {
                fileStream.Position = 0;
                fileStream.ReadExactly(A1);
                fileStream.Position = 1024;
                fileStream.ReadExactly(B1);
            }

            if(A.SequenceEqual(A1) && B.SequenceEqual(B1))
            {
                Console.WriteLine("They are equal");
            }
            else
            {
                Console.WriteLine("They aren't equal");
            }
        }
    }
}
