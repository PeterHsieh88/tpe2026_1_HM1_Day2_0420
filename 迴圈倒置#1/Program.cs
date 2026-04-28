namespace 迴圈倒置_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("請輸入一串數字以','分割");
            //String input = Console.ReadLine();
            //String[] numberArr = input.Split(',');
            //Console.Write("結果:");
            //for (int i = numberArr.Length-1; i>=0; i--)
            //{
            //    Console.Write(numberArr[i]);
            //    if (i > 0)
            //    {
            //        Console.Write(",");
            //    }
            //}
            Console.WriteLine("請輸入一串數字以','分割");
            String input = Console.ReadLine();
            String[] numArr = input.Split(',');
            Console.Write("結果:");
            for (int i = numArr.Length-1; i >= 0; i--)
            {
                Console.Write(numArr[i]);
            }
        }
    }
}
