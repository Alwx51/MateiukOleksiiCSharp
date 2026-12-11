using System.Collections.Specialized;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace _01_Intro
{
    class Program
    {
        static void Literals()
        {
            Console.WriteLine((10).GetType());//int
            Console.WriteLine((1000L).GetType());//long
            Console.WriteLine((10.2f).GetType());//float
            Console.WriteLine((15.55).GetType());//double
            Console.WriteLine((55.444m).GetType());//decimal
            Console.WriteLine((10000000UL).GetType());//unsigned long
            Console.WriteLine("efgwgw");
        }
        static void ConsoleMethods()
        {
            Console.Title = "My first program";
            Console.BackgroundColor = ConsoleColor.Green;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.WriteLine("Hello world");
            int length = "elrohjeoihjeroihneohenionth".Length;
            Console.WriteLine($"Input Encoding: {Console.InputEncoding.ToString()}");
            Console.WriteLine($"Output Encoding: {Console.OutputEncoding.ToString()}");

            Console.WriteLine($"In NUM LUCK turned on: {Console.NumberLock.ToString()}");
            Console.WriteLine($"In CAPS LUCK turned on: {Console.CapsLock.ToString()}");

            string message = Console.ReadLine()!;
            Console.WriteLine("You enter message: "+message);

            Console.Beep(500, 400);
            Console.Clear();

            Console.WriteLine("You enter message: " + message);
            //Console.SetWindowSize(length + 2, 8);
        }
        static void Task1()
        {
            Console.WriteLine("It's easy to win forgiveness for being wrong; \r\nbeing right is what gets you into real trouble.\r\nBjarne Stroustrup");
        }
        static void Task2()
        {
            int num1, num2, num3, num4, num5;
                Console.WriteLine("Enter 1 number: ");
                num1 = int.Parse(Console.ReadLine()!);
                Console.WriteLine("Enter 2 number: ");
                num2 = int.Parse(Console.ReadLine()!);
                Console.WriteLine("Enter 3 number: ");
                num3 = int.Parse(Console.ReadLine()!);
                Console.WriteLine("Enter 4 number: ");
                num4 = int.Parse(Console.ReadLine()!);
                Console.WriteLine("Enter 5 number: ");
                num5 = int.Parse(Console.ReadLine()!);

                int sum,max,min,dobutok;
                sum = num1 + num2 + num3 + num4 + num5;
                dobutok = num1 * num2 * num3 * num4 * num5;
            Console.WriteLine($"Sum: {sum}");
            Console.WriteLine($"Dobutok: {dobutok}");
            if (num1 > num2 && num1 > num3 && num1 > num4 && num1 > num5)
            {
                max = num1;
                Console.WriteLine($"Num1 is max: {num1}");
            }
            else if(num2 > num1 && num2 > num3 && num2 > num4 && num2 > num5)
            {
                max = num2;
                Console.WriteLine($"Num2 is max: {num2}");
            }
            else if(num3 > num1 && num3 > num2 && num3 > num4 && num3 > num5)
            {
                max = num3;
                Console.WriteLine($"Num3 is max: {num3}");
            }
            else if(num4 > num1 && num4 > num2 && num4 > num3 && num4 > num5)
            {
                max = num4;
                Console.WriteLine($"Num3 is max: {num4}");
            }
            else
            {
                max = num5;
                Console.WriteLine($"Num3 is max: {num5}");
            }
            if (num1 < num2 && num1 < num3 && num1 < num4 && num1 < num5)
            {
                min = num1;
                Console.WriteLine($"Num1 is min: {num1}");
            }
            else if(num2 < num1 && num2 < num3 && num2 < num4 && num2 < num5)
            {
                min = num2;
                Console.WriteLine($"Num2 is min: {num2}");
            }
            else if(num3 < num1 && num3 < num2 && num3 < num4 && num3 < num5)
            {
                min = num3;
                Console.WriteLine($"Num3 is min: {num3}");
            }
            else if(num4 < num1 && num4 < num2 && num4 < num3 && num4 < num5)
            {
                min = num4;
                Console.WriteLine($"Num3 is min: {num4}");
            }
            else
            {
                min = num5;
                Console.WriteLine($"Num3 is max: {num5}");
            }
                


        }
        static void Task3()
        {
            Console.WriteLine("Enter ****** number: ");
            string num = Console.ReadLine()!;
            string reversed = $"{num[5]}{num[4]}{num[3]}{num[2]}{num[1]}{num[0]}";
            Console.WriteLine($"Reverse number: {reversed}");
        }
        static void Task4()
        {
            Console.WriteLine("Enter diapazon1: ");
            int diapazon1 = int.Parse(Console.ReadLine()!);
            Console.WriteLine("Enter diapazon2: ");
            int diapazon2 = int.Parse(Console.ReadLine()!);

            if (diapazon1 > diapazon2)
            {
                int a = diapazon1;
                diapazon1 = diapazon2;
                diapazon2 = a;
            }


            int current = 0;
            int next = 1;

            while (current <= diapazon2)
            {

                if (current >= diapazon1)
                {
                    Console.Write($"{current} ");
                }

                int sum = current + next;
                current = next;
                next = sum;
            }
        }
        static void Task5()
        {
            int a = 3;
            int b = 7;
            for (int i = a; i <= b; i++)
            {
                for (int j = 0; j < i; j++)
                {
                    Console.Write(i+ " ");
                }
                Console.WriteLine();
            }
        }
        static void Task6()
        {
            Console.WriteLine("Enter length: ");
            int length = int.Parse(Console.ReadLine()!);
            Console.WriteLine("Enter symbol: ");
            char symbol = char.Parse(Console.ReadLine()!);
            Console.WriteLine("Direction(1-horizontal, 2-vertical): ");
            int direction = int.Parse(Console.ReadLine()!);
            if (direction == 1)
            {
                for (int i = 0; i < length; i++)
                {
                    Console.Write(symbol);
                }
                Console.WriteLine();
            }
            else if(direction == 2)
            {
                for (int i = 0; i < length; i++)
                {
                    Console.WriteLine(symbol);
                }
                Console.WriteLine();
            }
        }
        static void FormatStrings()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("Hello world \nПривіт світ");
            Console.WriteLine(@"Hello world
                                    Привіт світ
                                        Привіт світ
                                            Привіт світ
                                                Привіт світ");
            Console.WriteLine(@"D:\\Study\Ptoject1\start.exe");
            string name = "Bob";
            int day = 19;
            bool isValid = true;
            Console.WriteLine(name+" "+day+10+" "+isValid);
            Console.WriteLine($"Hello {name}.\nI have birthday {day} day of month.");
        }
        static void Main(string[] args)
        {
            //Task1();
            //Task2();
            //Task3();
            //Task4();
            //Task5();
            Task6();
            FormatStrings();


            //Literals();
            ConsoleMethods();
            Console.WriteLine("Hello, World!");

            //Console console = new Console();
            //console.Write();

            Console.WriteLine("Hello");
            Console.Write("Hello\n");
            Console.Write("\tHello");
            Console.Write("\"Hello\"\n");
            Console.Write("\'Hello\'\n");
            Console.Write("\\Hello\\");

            ///object obj = new object();


            //cw + TAB
            Console.WriteLine("\nEnter number : ");
            //string str = Console.ReadLine();

            //int number = int.Parse(str);
            //float num = float.Parse(str);
            //Console.WriteLine(str);
            //Console.WriteLine(str + "!!!");
            //Console.WriteLine(str + 500);
            //Console.WriteLine("You entered : " + number + "!!!");
            //Console.WriteLine("You entered : " + number + 500);
            //Console.WriteLine("You entered : " + (number + 500));
            //Console.WriteLine($"You entered : {number + 500}");

            DateTime now = DateTime.Now;
            Console.WriteLine(now);
            Console.WriteLine(now.ToShortDateString());
            Console.WriteLine(now.ToLongDateString());
            Console.WriteLine(now.ToShortTimeString());
            Console.WriteLine(now.ToLongTimeString());
            Console.WriteLine(now.ToString("yyyy-MM-dd"));

            bool myBool = true;
            short myShort = 6;
            int myInt = 7;
            float myFloat = 3.14f;
            double b = 5.77d;
            decimal d = 2.5875554m;

            int g = (int)8.5;//explicit
            Console.WriteLine($"{myBool} {myShort} {myInt} {myFloat}");


            //Console.BackgroundColor = ConsoleColor.Green;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("Українські символи в консолі....");
            Console.WriteLine("Українські символи в консолі....");
            Console.ResetColor();
            Console.WriteLine("Українські символи в консолі....");
            Console.WriteLine("Українські символи в консолі....");

            int a = 5;//stac
                      //Nullable<int>b = null;

            //int c = null;
            int? digit = null;

            //int * ptr = nullptr;
            //Nullable<int> k = null;
            int? k = null;

            int A = 4;
            //Int32 B = 65;
            int B = 65;
            //----------------- 1 ------------
            string res = "";
            if (digit == null)
            {
                res = "Empty";
            }
            else
                res = "Full";
            //------------------- 2--------------
            res = (digit == null) ? "Empty" : "Full";
            // ------------- 3 ------------- null conditional operator
            res = res ?? "Empty";

            Random random = new Random();
            Console.WriteLine(random.NextDouble());
            Console.WriteLine(Math.Round(random.NextDouble(),2));
            Console.WriteLine(random.Next());
            Console.WriteLine(random.Next(100,500));
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine(random.Next(10, 70));
            }

            if(3>8)
            {
                Console.WriteLine(">");
            }
            else
            {
                Console.WriteLine("<");
            }
            /*
            for (int i = 0; i < 10; i++)
            {

            }
            while (true)
            {

            }
            do
            {


            } while (true);
            switch (switch_on)
            {
                default:
            }
            */
            ConsoleKeyInfo key = Console.ReadKey();
            if(key.Key == ConsoleKey.F12)
                Console.WriteLine("Enter F12");
        }
    }
}