namespace _05_StructClassRefOut
{
    struct MyStruct
    {
        public int MyProperty { get; set; }
    }
    struct MyStruct1
    {
        public int MyProperty1 { get; set; }
    }
    class Point
    {
        public int X { get; set; }
        public int Y { get; set; }
    }
    struct Time
    {
        public int Hour { get; set; }
        public int Minute { get; set; }
        public int Second { get; set; }
    }

    class Program
    {
        static void MethodWithParams(string name, int count,params int[]marks)
        {
            Console.WriteLine($"Name: {name}");
            Console.WriteLine($"Count marks: {count}");
            Console.WriteLine($"Marks: ");
            foreach(var mark in marks)
            {
                Console.Write(mark+" ");
            }
            Console.WriteLine();
        }
        static void Modify(ref int num,ref string str,ref Point p)
        {
            num += 1;
            str += "!!!";
            p.X++;
            p.Y++;
        }
        static void Main(string[] args)
        {
            Point newPoint = new Point { X = 25, Y = 45 };
            Time time = new Time() { Hour = 16, Minute = 53, Second = 59 };



            //Params
            int[] marks = new int[] { 1, 3, 8, 2, 7, 6, 10 };
            MethodWithParams("Oleg",9,marks);
            MethodWithParams("Oleg",7,8,6,7,5,8,9);
            MethodWithParams("Petryk", 1,2,3,7,5,8,9);
            MethodWithParams("Yosip", 9,9,3,7,5,8,9);

            //ref
            int num = 10;
            string str = "Hello academy";
            Point point = new Point() { X = 10, Y = 11 };
            Console.WriteLine($"Number: {num}");
            Console.WriteLine($"Str: {str}");
            Console.WriteLine($"Point: {point.X} {point.Y}");

            




            point.X = 10;
            point.Y = 12;
            Modify(ref num, ref str, ref point);
            Console.WriteLine($"Number: {num}");
            Console.WriteLine($"Str: {str}");
            Console.WriteLine($"Point: {point.X} {point.Y}");
            //object3D.Point p = new object3D.Point();
            //p.X = 4;
            //p.Y = 5;
            //p.Z = 6;
        }
    }
}
namespace object3D
{

    class Point
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Z { get; set; }
    }
}