using System;



class Temperatureanalys
{
    public int[] GetWeekTemperatures()
    {
        return new int[] { 15, 18, 12, 20, 22, 19, 16 };
    }

    public int GetTemperatureForDay(int[] temperatures, int dayIndex)
    {
        if (dayIndex < 0 || dayIndex >= temperatures.Length)
            return -999;

        return temperatures[dayIndex];
    }

    public int FindMaxTemperature(int[] temperatures)
    {
        int max = temperatures[0];
        for (int i = 1; i < temperatures.Length; i++)
        {
            if (temperatures[i] > max)
                max = temperatures[i];
        }
        return max;
    }

    public int FindMinTemperature(int[] temperatures)
    {
        int min = temperatures[0];
        foreach (int temp in temperatures)
        {
            if (temp < min)
                min = temp;
        }
        return min;
    }

    public double CalculateAverage(int[] temperatures)
    {
        int sum = 0;
        foreach (int temp in temperatures)
        {
            sum += temp;
        }
        return (double)sum / temperatures.Length;
    }

    public int CountDaysAbove(int[] temperatures, int threshold)
    {
        int count = 0;
        foreach (int temp in temperatures)
        {
            if (temp > threshold)
                count++;
        }
        return count;
    }

    public int FindWarmestDayIndex(int[] temperatures)
    {
        int maxIndex = 0;
        for (int i = 1; i < temperatures.Length; i++)
        {
            if (temperatures[i] > temperatures[maxIndex])
                maxIndex = i;
        }
        return maxIndex;
    }

    public int FindColdestDayIndex(int[] temperatures)
    {
        int minIndex = 0;
        for (int i = 1; i < temperatures.Length; i++)
        {
            if (temperatures[i] < temperatures[minIndex])
                minIndex = i;
        }
        return minIndex;
    }

}

class Program
{
    static void Main()
    {
        var tracker = new Temperatureanalys();
        int[] temps = tracker.GetWeekTemperatures();

        string[] dagar = { "Måndag", "Tisdag", "Onsdag", "Torsdag", "Fredag", "Lördag", "Söndag" };

        Console.WriteLine("=== Veckans temperaturer ===");
        for (int i = 0; i < temps.Length; i++)
            Console.WriteLine($"{dagar[i]}: {temps[i]}°C");

        Console.WriteLine($"\nMax: {tracker.FindMaxTemperature(temps)}°C");
        Console.WriteLine($"Min: {tracker.FindMinTemperature(temps)}°C");
        Console.WriteLine($"Medel: {tracker.CalculateAverage(temps):F1}°C");
        Console.WriteLine($"Dagar över 17°C: {tracker.CountDaysAbove(temps, 17)} st");
        Console.WriteLine("========================================================");

        Console.WriteLine($"Varmaste dagen: {dagar[tracker.FindWarmestDayIndex(temps)]}");
        Console.WriteLine($"Kallaste dagen: {dagar[tracker.FindColdestDayIndex(temps)]}");

        Console.WriteLine("========================================================");
        Console.BackgroundColor = ConsoleColor.Magenta;
        Console.WriteLine("<<<<<<Det finns inga dåliga väder det finns dåliga kläder :)))>>>>>>");
        Console.ResetColor();


        Console.WriteLine("\nTryck på valfri tangent för att avsluta...");
      
    }
}