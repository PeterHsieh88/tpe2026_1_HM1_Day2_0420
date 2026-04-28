 namespace 奇偶數判斷_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("請輸入一串數字以','分割");
            //String input = Console.ReadLine();
            //String[] number = input.Split(',');
            //List<int> alist = new List<int>();
            //List<int> blist = new List<int>();
            //foreach (string f in number)
            //{
            //    int num = int.Parse(f);
            //    if (num % 2 == 0)
            //    {
            //        alist.Add(num);
            //    }
            //    else
            //    {
            //        blist.Add(num);
            //    }
            //}
            //alist.Sort();
            //blist.Sort();
            //Console.Write("偶數:");
            //foreach (int a in alist)
            //{
            //    Console.Write( a + ",");
            //}
            //Console.WriteLine();
            //Console.Write("奇數:");
            //foreach (int b in blist)
            //{
            //    Console.Write( b + ",");
            //}
            Console.WriteLine("寫出一串數字用','分隔");
            String input = Console.ReadLine();
            string[] numArr =input.Split(',');
    
            List<int> alist = new List<int>();
            List<int> blist = new List<int>();
            foreach (string numtext in numArr)
            {
                int num = int.Parse(numtext);
                if (num % 2 == 0)
                {
                    alist.Add(num);
                }
                else if (num % 2 != 0)
                {
                    blist.Add(num);
                }
            }
            alist.Sort();
            blist.Sort();
            Console.Write("偶數是:");
            foreach (int anum in alist)
            {
                Console.Write(anum +",");
            }
            Console.WriteLine();
            Console.Write("偶數是:");
            foreach (int bnum in blist)
            {
                Console.Write(bnum+ ",");
            }

            // Andy版本
            //var sortedOddResult = oddList.OrderBy((num) => num);
            //var sortedEvenResult = evenList.OrderBy(num => num);

            //Console.WriteLine($"奇數: {string.Join(",", sortedOddResult)}");
            //Console.WriteLine($"偶數: {string.Join(",", sortedEvenResult)}");
        }
    }
}
