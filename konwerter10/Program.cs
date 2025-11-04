double temperaturaCelsjusz = 0;

double temperaturaFahrenheita = temperaturaCelsjusz * 9 / 5 + 32;

double temperaturaCelsjusz1 = (temperaturaFahrenheita - 32) + 5 / 9;

Console.WriteLine(temperaturaCelsjusz1.ToString("F2"));
Console.WriteLine(temperaturaFahrenheita.ToString("F2"));

if (temperaturaCelsjusz < 0)
{
    Console.WriteLine("Uwaga temperatura ponizej zera!");
}
