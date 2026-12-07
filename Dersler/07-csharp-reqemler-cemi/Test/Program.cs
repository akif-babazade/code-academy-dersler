Console.Write("Ededi daxil edin: ");
int n = int.Parse(Console.ReadLine());

int say = 0;

while (n > 0)
{
    int reqem = n % 10;
    say += reqem;
    n /= 10;
}
Console.WriteLine("Reqemler cemi: {0}", say);