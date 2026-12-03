using System;
using System.Collections.Generic;

public interface IObserver
{
    void Update(double temperature, double humidity, double pressure);
}

public class WeatherStation
{
    private List<IObserver> observers = new List<IObserver>();

    public void Subscribe(IObserver observer)
    {
        if (!observers.Contains(observer))
            observers.Add(observer);
    }

    public void Unsubscribe(IObserver observer)
    {
        observers.Remove(observer);
    }

    public void SetData(double temperature, double humidity,
                        double pressure)
    {
        foreach (IObserver observer in observers)
            observer.Update(temperature, humidity, pressure);
    }
}
public class Display : IObserver
{
    public void Update(double temperature, double humidity,
                       double pressure)
    {
        Console.WriteLine($"Табло: {temperature} °C, " +
                          $"{humidity}%, {pressure} гПа");
    }
}

public class MobileApp : IObserver
{
    public void Update(double temperature, double humidity,
                       double pressure)
    {
        Console.WriteLine($"Застосунок: {temperature} °C, " +
                          $"{humidity}%, {pressure} гПа");
    }
}

public class WeatherLog : IObserver
{
    private List<string> records = new List<string>();
    public void Update(double temperature, double humidity,
                       double pressure)
    {
        string record = $"{temperature} °C, " +
                        $"{humidity}%, {pressure} гПа";
        records.Add(record);
        Console.WriteLine("Журнал: " + record);
    }
}

class Program
{
    static void Main()
    {
        WeatherStation station = new WeatherStation();
        Display display = new Display();
        MobileApp app = new MobileApp();
        WeatherLog log = new WeatherLog();
        station.Subscribe(display);
        station.Subscribe(app);
        station.Subscribe(log);

        Console.WriteLine("Перше оновлення:");
        station.SetData(20, 65, 1013);
        station.Unsubscribe(app);
        Console.WriteLine("\nДруге оновлення:");
        station.SetData(22, 60, 1015);
        station.Subscribe(app);
        Console.WriteLine("\nТретє оновлення:");
        station.SetData(23, 58, 1014);
    }
}
