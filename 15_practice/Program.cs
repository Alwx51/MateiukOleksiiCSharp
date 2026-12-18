using System.Data;

namespace _15_practice
{
    internal class Program
    {
        partial class Worker
        {
            private string name;
            public string Name
            {
                get { return name; }
                set
                {
                    if (string.IsNullOrWhiteSpace(value))
                    {
                        value = value.Trim();
                        name = value;
                    }
                    else
                        throw new Exception("name contains spaces");

                }
            }
            private string surname;
            public string Surname
            {
                get { return surname; }
                set
                {
                    if (string.IsNullOrWhiteSpace(value))
                    {
                        value = value.Trim();
                        surname = value;
                    }
                    else
                        throw new Exception("surname contains spaces");

                }
            }
            private string father_name;
            public string Futher_name
            {
                get { return father_name; }
                set
                {
                    if (string.IsNullOrWhiteSpace(value))
                    {
                        value = value.Trim();
                        father_name = value;
                    }
                    else
                        throw new Exception("father_name contains spaces");

                }
            }
            private int age;
            public int Age
            {
                get { return age; }
                set
                {
                    if (value < 100 && value > 0)
                        age = value;
                    else
                        throw new Exception("age < 0 or age > 100");

                }
            }
            private int salary;
            public int Salary
            {
                get { return salary; }
                set
                {
                    if (value < 0)
                        salary = value;
                    else
                        throw new Exception("salary < 0");

                }
            }
            private DateTime date;
            public DateTime Date
            {
                get { return date; }
                set
                {
                    
                    if (value<DateTime.Now)
                        date = value;
                    else
                        throw new Exception("date < date.now");
                }
                //2000-12-15
            }


        }
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }
}
