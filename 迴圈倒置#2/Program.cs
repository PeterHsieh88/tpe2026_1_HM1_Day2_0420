namespace 迴圈倒置_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("請輸入一整數");
            //String input = Console.ReadLine();
            //int number = int.Parse(input);
            //int a = 0;
            //Console.WriteLine("結果如下");
            //for (int i = number; i >= 1; i--)
            //{
            //    for (int j = 0; j <= a; j++)
            //    {
            //        Console.Write(i);
            //    }
            //    Console.WriteLine();
            //    a++;
            //}
            Console.WriteLine("請輸入一整數");
            int num = int.Parse(Console.ReadLine());
            int layer = 0;
            Console.WriteLine("結果為");
            for (int i = num; i >= 1; i--)
            {
                for (int j = 0; j <= layer; j++)
                {
                    Console.Write(i);
                }
                layer++;
                Console.WriteLine();
            }
            
            

        }


    }
}
