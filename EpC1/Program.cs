namespace EpC1
{
    internal class Program
    {
        
        static void Main(string[] args)
        {
            //***************
            //    klasa: Random 
            //    opis: funkcja do losowania liczb w wybranym zakresie
            //    pola: brak
            //    autor: Patryk Szykuła
            //****************
            Random random = new Random();

            //***************
            //    klasa: N
            //    opis: szczytuje liczbe z klawiatury jako liczba liczb w tablicy
            //    pola: N
            //    autor: Patryk Szykuła
            //****************
            int N = 50;
            //int N = Convert.ToInt32(Console.ReadLine());

            //***************
            //    klasa: kreator tablic
            //    opis: tworzy tablice których dłógość wynosi N
            //    pola: ron, ron2
            //    autor: Patryk Szykuła
            //****************
            int[] ron = new int[N];
            int[] ron2 = new int[N];
            Console.WriteLine("\n");

            //***************
            //    klasa: Hazard
            //    opis: losuje liczby z zakresu od 0 do 100 i przypisuje je do tablicy
            //    pola: brak
            //    autor: Patryk Szykuła
            //****************
            for (int i = 0; i < N; i++)
            {
                ron[i] = random.Next(0, 100);
                ron2[i] = ron[i];
            }
            //***************
            //    klasa: wypisator 1
            //    opis: wypisuje nieuporządkowaną tablice
            //    pola: brak
            //    autor: Patryk Szykuła
            //****************
            for (int i = 0; i < N; i++)
            {
                Console.WriteLine(ron[i]);
            }
            Console.WriteLine("\n");


            for (int i = 0; i < N; i++) 
            {
                //***************
                //    klasa: Segregator 1- od najmniejszej
                //    opis: segreguje liczby od najmniejszej do największej
                //    pola: x - tymczasowa zmienna do której zapisana jest najmnjejsza liczba
                //  a - tymczasowa zmienna która zapisuje pozycje najmniejszej liczby w tablicy
                //  y - tymczasowa zmienna która zapisuje liczbe która przytrzymuje wartość liczby która stała na pozycji do której zostanie przypisana wartość najmniejsza
                //    autor: Patryk Szykuła
                //****************
                int x = 1000;
                int a = 1000;
                for (int j = i; j < N; j++)
                {
                    if (x > ron[j])
                    {
                        x = ron[j];
                        a = j;
                    }
                }
                int y = ron[i];
                ron[a] = y;
                ron[i] = x;

                //***************
                //    klasa: Segregator 2- od największej
                //    opis: segreguje liczby od największej do najmniejszej
                //    pola: x - tymczasowa zmienna do której zapisana jest największa liczba
                //  a - tymczasowa zmienna która zapisuje pozycje największej liczby w tablicy
                //  y - tymczasowa zmienna która zapisuje liczbe która przytrzymuje wartość liczby która stała na pozycji do której zostanie przypisana wartość największa
                //    autor: Patryk Szykuła
                //****************
                int x2 = -1;
                int a2 = 1000;
                for (int j = i; j < N; j++)
                {
                    if (x2 < ron2[j])
                    {
                        x2 = ron2[j];
                        a2 = j;
                    }
                }
                int y2 = ron2[i];
                ron2[a2] = y2;
                ron2[i] = x2;

            }
            //***************
            //    klasa: wypisator 2
            //    opis: wypisuje tablice w kolejności od najmniejszej do największej
            //    pola: brak
            //    autor: Patryk Szykuła
            //****************
            for (int i = 0; i < N; i++)
            {
                Console.WriteLine(ron[i]);
            }
            Console.WriteLine("\n");
            //***************
            //    klasa: wypisator 3
            //    opis: wypisuje tablice w kolejności od największej najmniejszej
            //    pola: brak
            //    autor: Patryk Szykuła
            //****************
            for (int i = 0; i < N; i++)
            {
                Console.WriteLine(ron2[i]);
            }
        }
    }
}
