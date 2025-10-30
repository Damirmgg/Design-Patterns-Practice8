using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public interface IInternalDeliveryService
{
    void DeliveryOrder(string orderID);
    void GetDeliveryStatus(string orderID);
}
public class InternalDeliveryService : IInternalDeliveryService
{
    public void DeliveryOrder(string orderID) { }
    public void GetDeliveryStatus(string orderID) { }
}
public class ExternalLogisticsServiceA
{
    public void ShipItem(int itemID) { }
    public string TrackShipment(int ShipmentID)
    {
        return "";
    }
}
public class ExternalLogisticsServiceB
{
    public void SendPackage(string packageInfo)
    {

    }
    public string CheckPackageStatus(string packageInfo)
    {
        return "";
    }
}
public class LogisticAdapterA : IInternalDeliveryService
{
    private readonly ExternalLogisticsServiceA _serviceA;
    public LogisticAdapterA(ExternalLogisticsServiceA serviceA) {
        _serviceA = serviceA;
    }
    public void DeliveryOrder(string orderID)
    {
        int order = Convert.ToInt32(orderID);
        _serviceA.ShipItem(order);
    }

    public void GetDeliveryStatus(string orderID)

    {
        int order = Convert.ToInt32(orderID);
        _serviceA.TrackShipment(order);
    }
}
public class LogisticAdapterB : IInternalDeliveryService
{
    private readonly ExternalLogisticsServiceB _serviceB;
    public LogisticAdapterB(ExternalLogisticsServiceB serviceB) {
        _serviceB = serviceB;
    }
    public void DeliveryOrder(string orderID)
    {
        _serviceB.SendPackage(orderID);
    }
    public void GetDeliveryStatus(string orderID)
    {
        _serviceB.CheckPackageStatus(orderID);
    }
}
public static class DeliveryServiceFactory
{
    public static IInternalDeliveryService GetDeliveryService(string servicyType)
    {
        if (servicyType == "DHL")
            return new LogisticAdapterA(new ExternalLogisticsServiceA());
        else if (servicyType == "MLW")
            return new LogisticAdapterB(new ExternalLogisticsServiceB());
        else
            return new InternalDeliveryService(); 
    }
}
class Program
{
    static void Main(string[] args)
    {
        IInternalDeliveryService inter = DeliveryServiceFactory.GetDeliveryService("12");
        inter.DeliveryOrder("1");
        inter.GetDeliveryStatus("1");
        IInternalDeliveryService external =  DeliveryServiceFactory.GetDeliveryService("MLW");

        external.DeliveryOrder("2");
        external.GetDeliveryStatus("2");
    }
}