namespace _20._4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the path to the file containing the grades:");
            string inputFile = "";
            while (string.IsNullOrEmpty(inputFile))
            {
                inputFile = Console.ReadLine();
                if (!File.Exists(inputFile))
                {
                    Console.WriteLine("File not found. Please enter a valid file path:");
                    inputFile = "";
                }
            }
            var file = new StreamReader(inputFile);
            int count = 0;
            float somma = 0;

            while (!file.EndOfStream)
            {
                string line = file.ReadLine();
                float voto;
                if (!float.TryParse(line, out voto))
                {
                    Console.WriteLine($"voto errato {voto}\n");
                }
                else
                {
                    Console.WriteLine(voto);
                    somma += voto;
                    count++;
                }
            }

            float media = somma / count;
            Console.WriteLine($"The average grade is: {media}");
            file.Close();
        }
    }
}
