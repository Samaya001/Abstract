namespace ConsoleApp13;

internal class Program
{
    static void Main(string[] args)
    {
       SmartPhone smartPhone = new SmartPhone("Samsung","S21");
        smartPhone.DisplayInfo();
        smartPhone.StartDevice();
        smartPhone.ConnectToWifi();
        smartPhone.DisconnectToWifi();

        SmartWhatch smartWhatch = new SmartWhatch("Honor","honor01");
        smartWhatch.DisplayInfo();
        smartWhatch.StartDevice();
        smartWhatch.ConnectToWifi();
        smartWhatch.DisconnectToWifi();

    }
}

abstract class Device 
{

    public string Brand { get; set; }
    public string Model { get; set; }

    void DisplayInfo()
    {
        Console.WriteLine("Masin");
    }

    public abstract void StartDevice();
}

interface IConnectable
{
    void ConnectToWifi();
    void DisconnectToWifi();
}

class SmartPhone:Device,IConnectable
{
    public SmartPhone(string brand, string model) 
    {
        Brand=brand;
        Model=model;
    }

   public void DisplayInfo()
    {
        Console.WriteLine($"Brand : {Brand}  Model: {Model}");
    }

    public override void StartDevice()
    {
        Console.WriteLine($"Model : {Model} ise dusdu!");
    }

   public void ConnectToWifi()
    {
        Console.WriteLine($"{Model} wifi qosuldu");
    }
     public void DisconnectToWifi()
    {
        Console.WriteLine($"{Model} wifi kesildi");
    }
}
class SmartWhatch : Device, IConnectable
{
    public SmartWhatch(string brand, string model)
    {
        Brand = brand;
        Model = model;
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"Brand : {Brand}  Model: {Model}");
    }

    public override void StartDevice()
    {
        Console.WriteLine($"Model : {Model} ise dusdu!");
    }

    public void ConnectToWifi()
    {
        Console.WriteLine($"{Model} wifi qosuldu");
    }
    public void DisconnectToWifi()
    {
        Console.WriteLine($"{Model} wifi kesildi");
    }
}