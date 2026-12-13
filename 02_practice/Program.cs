using System.Text;

Console.OutputEncoding = Encoding.UTF8;
//1
int[] arr = new int[10];
Random random = new Random();
int parni = 0;
int ne_parni = 0;
int unique = 0;
bool isUnique = true;
for (int i = 0; i < arr.Length; i++)
{
    //array[i] = int.Parse( Console.ReadLine()!);
    arr[i] = random.Next(0, 100);
    Console.Write(arr[i] + " ");
    if (arr[i] % 2 == 0)
        parni++;
    else if(arr[i] % 2 == 1)
        ne_parni++;

}
Console.WriteLine();
for (int i = 0; i < arr.Length; i++)
{
    for (int j = i+1; j < arr.Length; j++)
    {
        if (arr[i] == arr[j])
        {
            isUnique = false;
        }
    }
    if (isUnique)
        unique++;

}

Console.WriteLine($"Parni: {parni}");
Console.WriteLine($"Ne parni: {ne_parni}");
Console.WriteLine($"Unique: {unique}");


//2
//int index;
//int count = 0;
//Console.WriteLine("Enter index: ");


//index = int.Parse(Console.ReadLine()!);
//if (index < 0)
//    index = -index;
//for (int i = 0; i < arr.Length; i++)
//{
//    if (arr[i]<index)
//    {
//        count++;
//    }
//}
//Console.WriteLine(count);
//3
int[] A = new int[5];
double[,] B = new double[3, 4];

for (int i = 0; i < A.Length; i++)
{
    Console.WriteLine($"Enter {i+1} number: ");
    A[i] = int.Parse(Console.ReadLine()!);
}
int MaxEl1 = A[0];
int MinEl1 = A[0];
int sum = 0;
int sumParni = 0;

int dobutok = 1;
for (int i = 0; i < A.Length; i++)
{
    if (A[i] > MaxEl1)
    {
        MaxEl1 = A[i];
    }
    if (A[i] < MinEl1)
    {
        MinEl1 = A[i];
    }
    sum += A[i];
    dobutok *= A[i];
    if (A[i]%2 == 0)
    {
        sumParni += A[i];
    }
}
for (int i = 0; i < A.Length; i++)
{
    Console.Write(A[i] + " ");
}
Console.WriteLine();
for (int i = 0; i <= B.GetUpperBound(0); i++)//2
{
    for (int j = 0; j <= B.GetUpperBound(1); j++)//2
    {
        B[i,j] = Math.Round(random.Next(0, 100)+random.NextDouble(),2);
        Console.Write(B[i, j] + " ");
        
    }
    Console.WriteLine();
    
}
double MaxEl2 = B[0, 0];
double MinEl2 = B[0, 0];
double sumNeParni = 0;
for (int i = 0; i <= B.GetUpperBound(0); i++)//2
{
    for (int j = 0; j <= B.GetUpperBound(1); j++)//2
    {
        if (B[i, j] > MaxEl2)
        {
            MaxEl2 = B[i, j];
        }
        if (B[i, j] < MinEl2)
        {
            MinEl2 = B[i, j];
        }
        if (j % 2 != 0)
            sumNeParni += B[i,j];
    }
}
Console.WriteLine($"Max element in A: {MaxEl1}");
Console.WriteLine($"Min element in A: {MinEl1}");
Console.WriteLine($"Sum in A: {sum}");
Console.WriteLine($"Dobutok in A: {dobutok}");
Console.WriteLine($"Sum(el%2==0) in A: {sumParni}");
Console.WriteLine($"Max element in B: {MaxEl2}");
Console.WriteLine($"Sum(el%2!=0) in B: {sumNeParni}");
//4
int[,] arr2 = new int[5, 5];
for (int i = 0; i <= arr2.GetUpperBound(0); i++)
{
    for (int j = 0; j <= arr2.GetUpperBound(1); j++)
    {
        arr2[i, j] = random.Next(-100, 100);
        Console.Write(arr2[i, j] + " ");
    }
    Console.WriteLine();
}
int maxEl = arr2[0, 0];
int minEl = arr2[0, 0];
int maxEl1 = 0;
int minEl1 = 0;
int sum1 = 0;
for (int i = 0; i <= arr2.GetUpperBound(0); i++)
{
    for (int j = 0; j <= arr2.GetUpperBound(1); j++)
    {
        if (arr2[i, j] > maxEl)
        {
            maxEl = arr2[i, j];
            maxEl1 = i * 5 + j;
        }
        if (arr2[i, j] < minEl)
        {
            minEl = arr2[i, j];
            minEl1 = i * 5 + j;
        }
    }
}
int start = Math.Min(minEl1, maxEl1);
int end = Math.Max(minEl1, maxEl1);
for (int i = 0; i <= arr2.GetUpperBound(0); i++)
{
    for (int j = 0; j <= arr2.GetUpperBound(1); j++)
    {
        sum1 += arr2[i, j];
        int currentPos = i * 5 + j;
        if (currentPos > start && currentPos < end)
        {
            sum1 += arr2[i, j];
        }
    }
}
Console.WriteLine();
Console.WriteLine($"Min: {minEl}, Max: {maxEl}");
Console.WriteLine($"Сума між ними: {sum1}");
//5
int size;
Console.Write("Enter size: ");
size = int.Parse(Console.ReadLine()!);
int[] arr3 = new int[size];
for (int i = 0; i < arr3.Length; i++)
{
    arr3[i] = random.Next(0, 100);
    Console.Write(arr3[i] + " ");
}
Console.WriteLine();
int min = arr3[0];
for (int i = 0; i < arr3.Length; i++)
{
    if (arr3[i] < minEl)
    {
        min = arr3[i];
    }

}

int count = 0;
for (int i = 0; i < arr3.Length; i++)
{

    if (arr3[i] - min == 5) 
    {
        count++;
    }

}
Console.WriteLine();
Console.WriteLine($"Мінімальний елемент: {min}");
Console.WriteLine($"Кількість елементів, що відрізняються на 5 (дорівнюють {min + 5}): {count}");
