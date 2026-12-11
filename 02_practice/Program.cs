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
int index;
Console.WriteLine("Enter index: ");
index = int.Parse(Console.ReadLine()!);