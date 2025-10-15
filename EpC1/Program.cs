namespace EpC1
{
    internal class Program
    {
        
        static void Main(string[] args)
        {
            Random random = new Random();

            //int N = Convert.ToInt32(Console.ReadLine());
            int N = 50;
            int[] ron = new int[N];
            int[] ron2 = new int[N];
            Console.WriteLine("\n");
            for (int i = 0; i < N; i++)
            {
                ron[i] = random.Next(0, 100);
                ron2[i] = ron[i];
            }
            for (int i = 0; i < N; i++)
            {
                Console.WriteLine(ron[i]);
            }
            Console.WriteLine("\n");
            for (int i = 0; i < N; i++) 
            {
                int x = 1000;
                int a = 1000;
                int x2 = -1;
                int a2 = 1000;
                for (int j = i; j < N; j++)
                {
                    if (x > ron[j])
                    {
                        x = ron[j];
                        a = j;
                    }
                    if (x2 < ron2[j])
                    {
                        x2 = ron2[j];
                        a2 = j;
                    }
                }
                int y = ron[i];
                ron[a] = y;
                ron[i] = x;

                int y2 = ron2[i];
                ron2[a2] = y2;
                ron2[i] = x2;
            }
            for (int i = 0; i < N; i++)
            {
                Console.WriteLine(ron[i]);
            }
            Console.WriteLine("\n");
            for (int i = 0; i < N; i++)
            {
                Console.WriteLine(ron2[i]);
            }
        }
    }
}
