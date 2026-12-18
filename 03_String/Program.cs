using System.Data;
using System.Globalization;
using System.Text;

string name;
name = "Yosip";
Console.OutputEncoding = Encoding.UTF8;
string l_name = "Slipiy";
string f_name = name + " " + l_name;
Console.WriteLine($"Fullname: {f_name}");

char[] letters = { 'H', 'e', 'l', 'l', 'o' };
string greeting = new string(letters);
Console.WriteLine($"Greeting: {greeting}");

string[] words = { "Hello ", " my ", " dear ", " friend ", "!" };
string message =  string.Join(" - ", words);
foreach(string w in words)
{
    Console.Write(w+" ");
}
Console.WriteLine(); 
Console.WriteLine($"Message: {message}");
string [] splitedWords = message.Split(" - ");
foreach (var item in splitedWords)
{
    Console.WriteLine(item);
}
string line = "Lorem Ipsum is simply dummy text of the printing and typesetting industry. Lorem Ipsum has been the industry's standard dummy text ever since 1966, when designers at Letraset and James Mosley, the librarian at St Bride Printing Library in London, took a 1914 Cicero translation and scrambled it to make dummy text for Letraset's Body Type sheets.";
string [] split_line = line.Split(new char[] { ' ', '\n', '.', ',', '!', '?' },
    StringSplitOptions.RemoveEmptyEntries);
Console.WriteLine($"Size arr: {split_line.Length}");
foreach (string item in split_line)
{
    Console.WriteLine($"|{item}|");
}

DateTime dateNow = DateTime.Now;
Console.WriteLine(dateNow);
Console.WriteLine(dateNow.ToShortDateString());
Console.WriteLine(dateNow.ToShortTimeString());
Console.WriteLine(dateNow.ToLongTimeString());
Console.WriteLine(dateNow.ToLongDateString());
Console.WriteLine(dateNow.ToString("hh:mm:ss"));
Console.WriteLine(dateNow.ToString("dd-MM-yyyy"));


DateTime vacation = new DateTime(2026, 12, 18);
TimeSpan difference = vacation - dateNow;
Console.WriteLine(difference);
Console.WriteLine($"Millisec: {difference.Milliseconds}");
Console.WriteLine($"Sec: {difference.Seconds}");
Console.WriteLine($"Min: {difference.Minutes}");
Console.WriteLine($"Hours: {difference.Hours}");
Console.WriteLine($"Days: {difference.Days}");
Console.WriteLine($"Total millisec: {difference.TotalMilliseconds}");
Console.WriteLine($"Total sec: {difference.TotalSeconds}");
Console.WriteLine($"Total min: {difference.TotalMinutes}");
Console.WriteLine($"Total hours: {difference.TotalHours}");
Console.WriteLine($"Total days: {difference.TotalDays}");


dateNow.AddDays(17);
dateNow.AddHours(7);
dateNow.AddMinutes(54);
dateNow.AddSeconds(25);
Console.WriteLine(dateNow);

decimal money = 35.08m;

//CultureInfo culture = new CultureInfo("de-DE");
CultureInfo culture = new CultureInfo("en-US");
Console.WriteLine(money);
Console.WriteLine($"{money:f2}");
Console.WriteLine($"{money:f4}");
Console.WriteLine($"{money:c2}");
Console.WriteLine($"Price of product {money.ToString("C2",culture)}");

string nullStr = null;
if (nullStr != null)
    nullStr.ToLower();

nullStr?.ToLower();
string emptyStr = "";

if(string.IsNullOrEmpty(emptyStr)&&string.IsNullOrEmpty(nullStr))
    Console.WriteLine("Is null or empty");
string str = "         ";
if(string.IsNullOrWhiteSpace(str))
    Console.WriteLine("Is null or whitespaces");

string str1 = "This is text";
string str2 = "This is text";

if(string.Compare(str1,str2)==0)
    Console.WriteLine("Str is same");
else
    Console.WriteLine("In not same");

string str3 = "This is tes_ting ";
if(str3.Contains("test"))
    Console.WriteLine("Is test in line");
else
    Console.WriteLine("No test in line");

string str4 = "Every morning I am brush my teeth";
string substring = str4.Substring(6, 7);
Console.WriteLine(substring);


int number = 23;
string result = String.Format("Number: {0:d5}", number);
Console.WriteLine(result);
Console.WriteLine($"Number: {number:d5}");

double number2 = 25.44;
Console.WriteLine($"Number 2: {number2}");
Console.WriteLine($"Number 2: {number2:f3}");

long phone = 3809745487123;
string p1 = String.Format("{0:+# (###) ###-##-##}", phone);
Console.WriteLine(p1);

Console.WriteLine($"Name: {"Ivan",-10}, Age: {23,-6}");
Console.WriteLine($"Name: {"Veronika",-10}, Age: {18,-6}");

string s1 = "hello";
string s2 = "world";
string s3 = s1 + " " + s2;
string s4 = String.Concat(s3, "!!!");
Console.WriteLine(s4);

string line1 = "Hello world";
Console.WriteLine(line1.IndexOf('o'));
Console.WriteLine(line1.IndexOf("wor"));
Console.WriteLine(line1.IndexOf('f'));

string str6 = "   ?    Me tendo to be honest!!!!   ";
str6 = str6.Trim(new char[] { '?', ' ', '!' });
//str6 = str6.TrimStart(new char[] { '?', ' ', '!' });
//str6 = str6.TrimEnd(new char[] { '?', ' ', '!' });
Console.WriteLine($"Line after trimming: /{str6}/");

//s1.Insert(index)

foreach (char letter in s1)
{
    Char.IsLower(letter);
}


//1
//string l = "Hello world";
//int index;
//string line2;
//Console.WriteLine(l);
//Console.Write("Enter index: ");
//index = int.Parse(Console.ReadLine()!);
//Console.Write("Enter string: ");
//line2 = Console.ReadLine()!;
//string l2 = l.Insert(index, line2);
//Console.WriteLine(l2);
//2
//string lin2;
//Console.Write("Enter palindrom: ");
//lin2 = Console.ReadLine()9!;
//string reverse = "";
//for (int i = lin2.Length-1; i >= 0; i--)
//{
//    reverse += lin2[i];
//}
//if(reverse == lin2)
//    Console.WriteLine("Palindrom");
//else
//    Console.WriteLine("Not palindrom");
//3
string lin3 = "fwinwrheedKJHGLEKJUHOjzoJioFJwop";
int lower = 0;
double lower_procent = 0;
double upper_procent = 0;
int upper = 0;
int length = lin3.Length;
Console.WriteLine(lin3);
foreach (char letter in lin3)
{
    if (Char.IsLower(letter))
        lower++;
    else if (Char.IsUpper(letter))
        upper++;
}
lower_procent = (100.0 * lower) / length;
upper_procent = 100.0 - lower_procent;
Console.WriteLine($"length {length}");
Console.WriteLine($"Lower {lower}");
Console.WriteLine($"Upper {upper}");
Console.WriteLine($"Lower procent {lower_procent:f2}");
Console.WriteLine($"Upper procent {upper_procent:f2}");
//4
string[] lines = { "Hello", "my", "dear", "friend", "teach" };
for (int i = 0; i < lines.Length; i++)
{
    if (lines[i].Length == 5)
    {
        lines[i] = lines[i].Substring(0, lines[i].Length - 3) + "$$$";
    }
    Console.Write(lines[i]+" ");

}
Console.WriteLine();
//5
string[] gamingWords = { "Steam", "play", "level", "mouse", "screen", "win", "update" };
string message1 = string.Join(" ", gamingWords);
Console.WriteLine(message1);
int index1;
Console.Write("Enter index: ");
index1 = int.Parse(Console.ReadLine()!);
for (int i = 0; i < gamingWords.Length; i++)
{
    if (i == index1)
    {
        gamingWords[i] = gamingWords[i].Substring(0, 1);
        Console.WriteLine(gamingWords[i]);
    }
}
//6
string lin4 = "   Hello   world    from   CSharp   programming   ";
lin4 = lin4.Trim(' ');
Console.WriteLine(lin4);
string[] splited = lin4.Split(' ', StringSplitOptions.RemoveEmptyEntries);
string message2 = string.Join("*", splited);
Console.WriteLine(message2);
//7
StringBuilder builder = new StringBuilder();
string mess;
while (true)
{
    Console.WriteLine("Enter any text: ");
    mess = Console.ReadLine()!;
    //if(mess.Contains("."))
    //{
    //    builder.Append(mess);
    //    Console.WriteLine(builder);
    //    break;
    //}
    //else
    //{
    //    builder.Append(mess);
    //}
    if (mess.EndsWith("."))
    {
        builder.Append(mess);
        Console.WriteLine(builder);
        break;
    }
    else
    {
        builder.Append(mess);
    }

}

