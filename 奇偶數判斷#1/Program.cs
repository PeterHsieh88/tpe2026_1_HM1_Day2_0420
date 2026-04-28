namespace 奇偶數判斷_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("請輸入一個整數");
            //int input = 0;，不需要
            int a = int.Parse(Console.ReadLine());
            if (a % 2 == 0)
            {
                Console.WriteLine("是偶數");
            }
            else if (a % 2 != 0)
            {
                Console.WriteLine("不是偶數");
            }
            Console.ReadLine();
        }
    }
}
