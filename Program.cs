Console.WriteLine("Введите первое сопротивление");
double R1 = Convert.ToDouble(Console.ReadLine());
Console.WriteLine("Введите второе сопротивление");
double R2 = Convert.ToDouble(Console.ReadLine());
Console.WriteLine("Введите третье сопротивление");
double R3 = Convert.ToDouble(Console.ReadLine());

double R = 1/(1 / R1 + 1 / R2 + 1 / R3);

Console.WriteLine($"Общее сопротивление: {R} Ом");