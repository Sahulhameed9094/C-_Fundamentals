
int a = 10;
int b = a; // b gets a copy of the value 10
a = 20;    // a is now 20, b remains 10
Console.WriteLine($"a: {a}, b: {b}"); // Output: a: 20, b: 10


Point p1 = new Point { X = 5, Y = 10 };
Point p2 = p1; // p2 gets a copy of the value of p1
p1.X = 15;    // p1.X is now 15, p2.X remains 5
Console.WriteLine($"p1: ({p1.X}, {p1.Y}), p2: ({p2.X}, {p2.Y})"); // Output: p1: (15, 10), p2: (5, 10)




Console.ReadLine();



struct Point
{
    public int X;
    public int Y;
}