namespace weatherapp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the number of days to simulate:");
            int days = int.Parse(Console.ReadLine());
            //Üstteki satır girilen değeri string'den int'e çevirir


            int[] temperature = new int[days];
            //Sıcaklık değerlerini günlerle eşleştirir


            string[] conditions = { "Sunny", "Rainy", "Cloudy", "Snowy" };
            string[] weatherConditions = new string[days];
            //Bu da aynı şekilde günlerle hava durumunu eşleştirir


            Random random = new Random();
            for (int i = 0; i < days; i++){
                temperature[i] = random.Next(-10, 40);
                weatherConditions[i] = conditions[random.Next(conditions.Length)];
            }
            //Sıcaklık ve hava durumlarına belirlenen sınırlar içerisinde rastgele değerler atar

            for (int i = 0; i < days; i++)
            {
                Console.WriteLine($"Day {i + 1}: {temperature[i]}°C, Condition: {weatherConditions[i]}");
            }
            //Burada kullanıcının girdiği gün başına konsol, rastgele atanmış sıcaklık ve hava durumunu sunar

            Console.WriteLine($"Average Temperature is: {CalculateAverage(temperature)}");
            Console.WriteLine($"The max temp was: {temperature.Max()}");
            Console.WriteLine($"The min temp was: {temperature.Min()}");
            Console.WriteLine($"Most common condition is: {MostCommonCondition(weatherConditions)}");
            // Bu satırda en sık görülen hava durumunu yazdırır.

            Console.ReadKey();
        }
        static string MostCommonCondition(string[] conditions)
        {
            int count = 0;
            string mostCommon = conditions[0];
            for (int i = 0; i < conditions.Length; i++)
            {
                int tempCount = 0;
                for(int j = 0; j < conditions.Length; j++)
                {
                    if (conditions[j] == conditions[i])
                    {
                        tempCount++;
                    }

                    //Burada j döngü sayısına bağlı olarak "conditions" içindeki hangi küme ile eşit olup
                    //olmadığını kontrol ederek o hava durumunun ne sıklıkla yaşandığını sayar.


                }
                if (tempCount > count)
                {
                    count = tempCount;
                    mostCommon = conditions[i];
                }
                //Burada her günü tekrarlayarak hangi hava durumunun kaç kere olduğuna göre
                //bir değer alır. En sık olan durumu bulduğunda o hava durumunu mostCommon'a atar.
            }
            return mostCommon;
        }
        static double CalculateAverage(int[] temperature)
        {
            double sum = 0;

            for(int i = 0; i< temperature.Length; i++)
            {
                sum += temperature[i];
            }
            double average = sum / temperature.Length;
            return average;
            // Kümedeki değerlere toplama bölme işlemi yaparak ortalama sıcaklığı bulur
        }
        static int MinTemperature(int[] temperature){
            int min = temperature[0];
            foreach (int temp in temperature)
            {
                if (temp < min)
                {
                    min = temp;
                }
                //Burası yukarıda kullanılmış temperature.Min()'in farklı hali. 
            }
            return min;
        }
    }
}
