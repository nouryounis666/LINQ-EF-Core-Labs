namespace LINQ_Lab
{
    public static class MethodsImplementations
    {
        public static void MyWhere(this List<int> numbers, Func<int, bool> filter)
        {
            foreach (var item in numbers)
            {
                if (filter(item))
                {
                    Console.WriteLine(item);
                }
            }
        }
        public static void MyTake(this List<int> numbers, int count)
        {
            int counter = 0;
            foreach (var item in numbers)
            {
                if (counter == count)
                    break;

                Console.WriteLine(item);
                counter++;
            }
        }
        public static void MyTakeWhile(this List<int> numbers, Func<int, bool> condition)
        {
            foreach (var item in numbers)
            {
                if (condition(item) == false)
                    break;

                Console.WriteLine(item);
            }
        }
        public static void MySkip(this List<int> numbers, int skipCount)
        {
            int counter = 0;
            foreach (var item in numbers)
            {
                if (counter < skipCount)
                {
                    counter++;
                    continue;
                }
                Console.WriteLine(item);
            }
        }
        public static void MySelect(this List<int> numbers, Func<int, string> selector)
        {
            foreach (var item in numbers)
            {
                Console.WriteLine(selector(item));
            }
        }
        public static int MyLast(this List<int> numbers)
        {
            int lastItem = 0;
            foreach (var item in numbers)
            {
                lastItem = item;
            }
            return lastItem;
        }
        public static int MyFirstOrDefault(this List<int> numbers, Func<int, bool> filter)
        {
            foreach (var item in numbers)
            {
                if (filter(item))
                    return item;
            }
            return 0;
        }
        public static void MyChunk(this List<int> numbers, int size)
        {
            for (int i = 0; i < numbers.Count; i += size)
            {
                for (int j = i; j < i + size && j < numbers.Count; j++)
                {
                    Console.WriteLine(numbers[j]);
                }
                Console.WriteLine();
            }
        }
        public static int MyCount(this List<int> numbers)
        {
            int total = 0;
            foreach (var item in numbers)
            {
                total++;
            }
            return total;
        }
        public static int MySum(this List<int> numbers)
        {
            int sum = 0;
            foreach (var item in numbers)
            {
                sum += item;
            }
            return sum;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Test Methods
            List<int> numbers = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10];

            Console.WriteLine("MyWhere:");
            numbers.MyWhere(x => x > 5);

            Console.WriteLine("\nMyTake:");
            numbers.MyTake(3);

            Console.WriteLine("\nMyTakeWhile:");
            numbers.MyTakeWhile(x => x < 5);

            Console.WriteLine("\nMySkip:");
            numbers.MySkip(3);

            Console.WriteLine("\nMySelect:");
            numbers.MySelect(x => "Number: " + x);

            Console.WriteLine("\nMyLast:");
            Console.WriteLine(numbers.MyLast());

            Console.WriteLine("\nMyFirstOrDefault:");
            Console.WriteLine(numbers.MyFirstOrDefault(x => x > 5));

            Console.WriteLine("\nMyChunk:");
            numbers.MyChunk(3);

            Console.WriteLine("MyCount:");
            Console.WriteLine(numbers.MyCount());

            Console.WriteLine("\nMySum:");
            Console.WriteLine(numbers.MySum());

            #endregion        
        }
    }
}
