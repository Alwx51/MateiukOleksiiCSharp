using System.Drawing;

Freezer freezer = new Freezer();
Console.WriteLine(freezer.ToString());
freezer.Min_temperature = -19;
freezer.Max_temperature = -49;
freezer.Height = 150;
freezer.Width = 200;
Console.WriteLine(freezer.ToString());

Freezer[] freezers = new Freezer[5];
freezers[0] = freezer;
freezers[0].GetCount();
freezers[1] = new Freezer(-45,-20,174,135);
freezers[0].GetCount();
freezers[2] = new Freezer(-42,-5,153,165);
freezers[0].GetCount();
freezers[3] = new Freezer(-47,-10,210,135);
freezers[0].GetCount();
freezers[4] = new Freezer(-35,-15,215,150);
freezers[0].GetCount();
for (int i = 0; i < freezers.Length; i++)
{
    freezers[i].Print();

}

partial class Freezer
{
    private int min_temperature;
    public int Min_temperature
    {
        get { return min_temperature; }
        set
        {
            if (value > -50&&value<0)
                min_temperature = value;
            else
                min_temperature = 0;
            if (max_temperature < min_temperature)
            {
                int a = max_temperature;
                max_temperature = min_temperature;
                min_temperature = a;
            }
        }
    }
    private int max_temperature;
    public int Max_temperature
    {
        get { return max_temperature; }
        set
        {
            if (value > -50&&value<0)
                max_temperature = value;
            else
                max_temperature = 0;
            if (min_temperature>max_temperature)
            {
                int a = min_temperature;
                min_temperature = max_temperature;
                max_temperature = a;
            }
        }
    }
    private int height;
    public int Height
    {
        get { return height; }
        set
        {
            if (value < 250 && value > 50)
                height = value;
            else
                height = 0;
        }
    }
    private int width;
    public int Width
    {
        get { return width; }
        set
        {
            if (value < 250 && value > 50)
                width = value;
            else
                width = 0;
        }
    }
    static private string color;
    static private string model;
    static private int count;

    
    

}
partial class Freezer
{
    public Freezer() : this(0, 0, 0, 0) { }
    public Freezer(int Mint, int Maxt, int h, int w)
    {
        Min_temperature = Mint;
        Max_temperature = Maxt;
        Height = h;
        Width = w;
        count++;
    }
    static Freezer()
    {
        color = "white";
        model = "samsung";
        count = 0;
    }
}

partial class Freezer
{
    public void Print()
    {
        Console.WriteLine(
            $"Max temperature: {Max_temperature}." +
            $"Min temperature: {Min_temperature}." +
            $" Height: {height}." +
            $" Width: {width}." +
            $" Color {color}." +
            $" Model {model}");
    }
    public void GetCount()
    {
        Console.WriteLine($"Count: {count}.");
    }
    public override string ToString()
    {
        return $"Count: {count}." +
            $"Max temperature: {Max_temperature}." +
            $"Min temperature: {Min_temperature}." +
            $" Height: {height}cm." +
            $" Width: {width}cm." +
            $" Color {color}." +
            $" Model {model}";
    }
}