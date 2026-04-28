namespace 閏年判斷
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("請輸入一個中華民國年份，判斷是否為閏年");
            
            string year = Console.ReadLine();
            int input = int.Parse(year);
            int addyears = input + 1911;
            if ((addyears % 4 == 0 && addyears % 100 !=0) || (addyears % 400 ==0 && addyears % 1000 ==0))
            {
                Console.WriteLine("是閏年");
            }
            else
            {
                Console.WriteLine("是平年");
            }
        }
    }
}
