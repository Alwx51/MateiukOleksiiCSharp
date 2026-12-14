using System.Text;

string str = "Hello";
Console.WriteLine($"Size: {str.Length}");
str += "bla ";
str += "bla ";
str += "bla ";
Console.WriteLine($"Size: {str.Length}");
str += "bla ";
str += "bla ";
str += "bla ";
str += "bla";
str += "bla";
str += "bla";
str += "bla";
Console.WriteLine(str);

StringBuilder builder = new StringBuilder();
Console.WriteLine($"Size: {builder.Length}");
Console.WriteLine($"Capacity: {builder.Capacity}");

builder.Append("Hello");
builder.Append("Hello");
builder.AppendLine("Hello");//   \n
builder.AppendLine("Hello");//   \n
Console.WriteLine(builder);
Console.WriteLine($"Size: {builder.Length}");
Console.WriteLine($"Capacity: {builder.Capacity}");

string s1 = "Hello";
s1 = "hella";