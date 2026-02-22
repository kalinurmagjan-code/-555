using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

//////////////////////////////////////////////////////
// SINGLETON — ConfigurationManager
//////////////////////////////////////////////////////

public class ConfigurationManager
{
    private static ConfigurationManager _instance;
    private static readonly object _lock = new object();

    private Dictionary<string, string> _settings;

    private ConfigurationManager()
    {
        _settings = new Dictionary<string, string>();
    }

    public static ConfigurationManager GetInstance()
    {
        if (_instance == null)
        {
            lock (_lock)
            {
                if (_instance == null)
                {
                    _instance = new ConfigurationManager();
                }
            }
        }
        return _instance;
    }

    public void Set(string key, string value) => _settings[key] = value;

    public string Get(string key) =>
        _settings.ContainsKey(key) ? _settings[key] : "NOT FOUND";

    public void LoadFromFile(string path)
    {
        if (!File.Exists(path)) return;

        foreach (var line in File.ReadAllLines(path))
        {
            var parts = line.Split('=');
            if (parts.Length == 2)
                _settings[parts[0]] = parts[1];
        }
    }

    public void SaveToFile(string path)
    {
        List<string> lines = new List<string>();
        foreach (var kv in _settings)
            lines.Add($"{kv.Key}={kv.Value}");

        File.WriteAllLines(path, lines);
    }
}

//////////////////////////////////////////////////////
// BUILDER — Report Builders
//////////////////////////////////////////////////////

public class Report
{
    public string Header;
    public string Content;
    public string Footer;

    public void Display()
    {
        Console.WriteLine(Header);
        Console.WriteLine(Content);
        Console.WriteLine(Footer);
        Console.WriteLine("------------------------");
    }
}

public interface IReportBuilder
{
    void SetHeader(string header);
    void SetContent(string content);
    void SetFooter(string footer);
    Report GetReport();
}

public class TextReportBuilder : IReportBuilder
{
    private Report _report = new Report();

    public void SetHeader(string header) => _report.Header = header;
    public void SetContent(string content) => _report.Content = content;
    public void SetFooter(string footer) => _report.Footer = footer;

    public Report GetReport() => _report;
}

public class HtmlReportBuilder : IReportBuilder
{
    private Report _report = new Report();

    public void SetHeader(string header) => _report.Header = $"<h1>{header}</h1>";
    public void SetContent(string content) => _report.Content = $"<p>{content}</p>";
    public void SetFooter(string footer) => _report.Footer = $"<footer>{footer}</footer>";

    public Report GetReport() => _report;
}

public class ReportDirector
{
    public void ConstructReport(IReportBuilder builder)
    {
        builder.SetHeader("My Report Header");
        builder.SetContent("This is the content of the report.");
        builder.SetFooter("© 2026 - Report Footer");
    }
}

//////////////////////////////////////////////////////
// PROTOTYPE — Order, Product, Discount
//////////////////////////////////////////////////////

public class Product : ICloneable
{
    public string Name;
    public double Price;
    public int Quantity;

    public object Clone() =>
        new Product { Name = Name, Price = Price, Quantity = Quantity };
}

public class Discount : ICloneable
{
    public string Type;
    public double Amount;

    public object Clone() =>
        new Discount { Type = Type, Amount = Amount };
}

public class Order : ICloneable
{
    public List<Product> Products = new List<Product>();
    public double DeliveryPrice;
    public Discount Discount;
    public string PaymentMethod;

    public object Clone()
    {
        Order copy = new Order
        {
            DeliveryPrice = DeliveryPrice,
            PaymentMethod = PaymentMethod,
            Discount = (Discount)Discount.Clone()
        };

        foreach (var p in Products)
            copy.Products.Add((Product)p.Clone());

        return copy;
    }
}

//////////////////////////////////////////////////////
// MAIN — Барлығын тестілеу
//////////////////////////////////////////////////////

class Program
{
    static void Main()
    {
        Console.WriteLine("===== SINGLETON TEST =====");

        var t1 = new Thread(() => {
            var config = ConfigurationManager.GetInstance();
            config.Set("User", "Admin");
        });

        var t2 = new Thread(() => {
            var config = ConfigurationManager.GetInstance();
            config.Set("Theme", "Dark");
        });

        t1.Start(); t2.Start();
        t1.Join(); t2.Join();

        var settings = ConfigurationManager.GetInstance();
        Console.WriteLine("User: " + settings.Get("User"));
        Console.WriteLine("Theme: " + settings.Get("Theme"));

        Console.WriteLine("\n===== BUILDER TEST =====");

        var director = new ReportDirector();

        var textBuilder = new TextReportBuilder();
        director.ConstructReport(textBuilder);
        var textReport = textBuilder.GetReport();
        textReport.Display();

        var htmlBuilder = new HtmlReportBuilder();
        director.ConstructReport(htmlBuilder);
        var htmlReport = htmlBuilder.GetReport();
        htmlReport.Display();

        Console.WriteLine("\n===== PROTOTYPE TEST =====");

        var order1 = new Order();
        order1.Products.Add(new Product { Name = "iPhone", Price = 999, Quantity = 1 });
        order1.DeliveryPrice = 20;
        order1.Discount = new Discount { Type = "Sale", Amount = 100 };
        order1.PaymentMethod = "Card";

        var order2 = (Order)order1.Clone();
        order2.Products[0].Name = "MacBook";
        order2.Discount.Amount = 200;

        Console.WriteLine("Order1 product: " + order1.Products[0].Name); // iPhone
        Console.WriteLine("Order2 product: " + order2.Products[0].Name); // MacBook
    }
}