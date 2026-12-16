Point point = new Point();//references type
point.Print();
Console.WriteLine(point.ToString());
point.setX(25);
Console.WriteLine(point.getX()); 
Console.WriteLine(point.getX()); 
Console.WriteLine(point);

point.setX(555);
point.X = 100;
Console.WriteLine(point.X);
point.getY();

point.Salary = 15000;
Console.WriteLine(point.Salary);
point.Print();
class MyClass
{
    private int number;
    private const float PI = 3.14f;
    private readonly int id = 10;
    public MyClass()
    {
        id = 100;
    }
    //void setId(int id)
    //{
    //    this.id = id;
    //}

}

class DerivedClass:MyClass
{

}


class Point
{
    private int x;
    //Properties
    public int X
    {
        get { return x; }
        set
        {
            if (value > 0)
                this.x = value;
            else
                this.x = 0;
        }
    }
    private int y;
    public int Y
    {
        get { return y; }
        set
        {
            if (value > 0)
                this.y = value;
            else
                this.y = 0;
        }
    }

    public Point() : this(0,0){ }
    public Point(int x,int y)
    {
        //if(x>0)
        //    this.x = x;
        //else
        //    this.x = 0;
        //if(y>0)
        //    this.y = y;
        //else
        //    this.y = 0;
        X = x;
        Y = y;
        count++;
    }
   static Point()
    {
        count = 0;
    }
    public void setX(int newX)
    {
        if (newX > 0)
            this.x = newX;
        else
            this.x = 0;
    }
    public void setY(int newY)
    {
        if (newY > 0)
            this.y = newY;
        else
            this.y = newY;
    }

    //Full property + propfull + TAB
    private string name;

    //public string Name
    //{
    //    get { return name; }
    //    set { name = value; }
    //}

    //Auto property prop + TAB
    public string Name { get; set; }

    public string Type { get; } = "2D Point";

    static int count;

    private int salary;

    public int Salary
    {
        get { return salary; }
        set
        {
            if (value > 0)
                salary = value;
            else
                salary = 0;
        }
    }


    public int getX() { return x; }
    public int getY() { return y; }
    
    public void Print()
    {
        Console.WriteLine($"X: {x}. Y: {y}");
        Console.WriteLine(count);
    }
    public override string ToString()
    {
        return $"X: {x}. Y: {y}";
    }
}