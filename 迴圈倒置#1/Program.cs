namespace 迴圈倒置_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("請輸入一串數字以','分割");
            String input = Console.ReadLine();
            String[] numberArr = input.Split(',');
            Console.Write("結果:");
            //for (int i = numberArr.Length - 1; i >= 0; i--)
            //{
            //    Console.Write(numberArr[i]);
            //    if (i > 0)
            //    {
            //        Console.Write(",");
            //    }
            //}
            for (var i = 0; i < numberArr.Length / 2; i++)
            {
                var lastnum = numberArr.Length - 1 - i;
                var temp = numberArr[lastnum];
                numberArr[lastnum] = numberArr[i];
                numberArr[i] = temp;
            }

            Console.WriteLine(string.Join(",",numberArr) );

        }
    }
}
