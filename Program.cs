DateTime data1 = DateTime.Now;
Console.WriteLine(data1);

Console.Write("Начало звонка (чч:мм:сс): "); 
string startStr = Console.ReadLine();
Console.Write("Конец звонка (чч:мм:сс): "); 
string endStr = Console.ReadLine();
Console.Write("Стоимость минуты (коп): "); 
int costPerMin = Convert.ToInt32(Console.ReadLine());

DateTime start = DateTime.Parse(startStr);
DateTime end = DateTime.Parse(endStr);

TimeSpan duration = end - start;
long seconds = (long)duration.TotalSeconds;
double minutes = duration.TotalMinutes;
double totalKopecks = minutes * costPerMin;
double hryvnia = totalKopecks / 100.0;

Console.WriteLine($"Длительность: {seconds} секунд");
Console.WriteLine($"Сумма: {hryvnia:F2} грн");
