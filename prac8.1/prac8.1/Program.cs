using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public interface IReport
{
    string Generate();
}
public class SalesReport : IReport
{
    public string Generate()
    {
        return "Sales Report Data";
    }
}
public class UserReport : IReport
{
    public string Generate()
    {
        return "User Report Data";
    }
}
public abstract class ReportDecorator : IReport
{
    private readonly IReport _report;
    public ReportDecorator(IReport report)
    {
        _report = report;
    }
    public virtual string Generate()
    {
        return _report.Generate();
    }
}
public class DateFilterDecorator : ReportDecorator
{
    public DateFilterDecorator(IReport report) : base(report) { }
    public override string Generate()
    {
        var report = base.Generate();
        return $"Data filtered:" + report;
    }
}
public class SortingDecorator : ReportDecorator
{
    public SortingDecorator(IReport report) : base(report) { }

    public override string Generate()
    {
        var report = base.Generate();
        return $"Sorted by 'some value': " + report;
    }
}
    class Program
    {
        static void Main(string[] args)
        {
            IReport report = new SalesReport();
            report = new SortingDecorator(report);
            report = new DateFilterDecorator(report);
            Console.WriteLine($"{report.Generate()}");

            IReport report1 = new UserReport();
            report1 = new SortingDecorator(report1);
            report1 = new DateFilterDecorator(report1);
        Console.WriteLine($"{report1.Generate()}");
        }
    }

