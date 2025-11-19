namespace Linq008
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string namelist1 = @"C:\List\Namelist1.txt";
            StreamReader reader = new StreamReader(namelist1);
            string readerlist = reader.ReadToEnd();
            Console.WriteLine(readerlist);
            string[] subs = readerlist.Split();
            int sublength = subs.Length;
            Array.Sort(subs);
            foreach (string s in subs)
            {
                sublength--;
                Console.WriteLine(subs[sublength]);
            }
            reader.Close();
        }
    }
}
