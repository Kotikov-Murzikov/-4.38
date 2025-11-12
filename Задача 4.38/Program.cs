
Console.Write("Введите число a: ");
double a = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите число b (должно быть меньше a): ");
double b = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите число c: ");
double c = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите число d (должно быть меньше c): ");
double d = Convert.ToDouble(Console.ReadLine());

double i;
i = a / c;
double o;
o = b / d;
double t;
t = i * o;

double x;
x = a / d;
double y;
y = b / c;
double z;
z = x * y;

if (t > z)
{
    Console.WriteLine($"Больше вдоль длинной стороны стола.");
}
else if (t < z)
{
    Console.WriteLine($"Больше вдоль короткой стороны стола.");
}