using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartDeliveryHub
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var hub = new HubCenter();

            var logService = new LogService();
            hub.ShipmentStatusChanged += logService.OnShipmentStatusChanged;

            var messageService = new MessageService(Console.WriteLine);
            hub.ShipmentStatusChanged += messageService.OnShipmentStatusChanged;

            var loyaltyService = new LoyaltyService(Console.WriteLine);
            hub.ShipmentStatusChanged += loyaltyService.OnShipmentStatusChanged;

            var drivers = new[]
            {
                CreateDriver("D1", "fayomy", "01000000001"),
                CreateDriver("D2", "3abod", "01000000002"),
                CreateDriver("D3", "mfr7", "01000000003")
            };

            Shipment[] shipments =
            {
                new StandardShipment("S1", 2m, "Nader", "Sheikh Zayed"),
                new ExpressShipment("S2", 5m, "Ganna", "Giza"),
                new RefrigeratedShipment("S3", 4m, "Sama", "Maadi", 4m),
                new ExpressShipment("S4", 7m, "Nona", "Sheikh Zayed"),
                new ExpressShipment("S5", 7m, "Ali", "Sheikh Zayed"),
                new ExpressShipment("S6", 7m, "Fatma", "Giza"),
                new ExpressShipment("S7", 7m, "Mariam", "Madinty")
            };

            foreach (var shipment in shipments)
            {
                hub.RegisterShipment(shipment);
            }

            Console.WriteLine($"Registered shipments ({hub.TotalShipments})");
            var pendingShipments = hub.FindShipments(shipment => shipment.Status == ShipmentStatus.Pending);
            foreach (var shipment in pendingShipments)
            {
                PrintShipment(shipment);
            }

            Console.WriteLine("\nCancel S4 before dispatch");
            hub.ChangeShipmentStatus("S4", ShipmentStatus.Cancelled);

            var driverActivity = new List<string>();
            var roundSizes = new[] { 3, 2 };
            for (int round = 0; round < roundSizes.Length; round++)
            {
                Console.WriteLine($"\nDispatch round {round + 1}");
                var assignments = new List<(Shipment Shipment, Driver Driver, string Label)>();

                for (int pickup = 0; pickup < roundSizes[round]; pickup++)
                {
                    var availableDriver = drivers.FirstOrDefault(driver => driver.Driver.IsAvailable);
                    if (availableDriver.Driver is null || hub.DispatchNext() is not Shipment shipment)
                        break;

                    availableDriver.Driver.markUnavailable();
                    assignments.Add((shipment, availableDriver.Driver, availableDriver.Label));
                    driverActivity.Add($"[DRIVER] {DateTime.UtcNow:HH:mm:ss.fff} UTC | {availableDriver.Label} picked up {shipment.TrackingId} and is now busy.");
                }

                foreach (var assignment in assignments)
                {
                    var finalStatus = assignment.Shipment.TrackingId == "S6"
                        ? ShipmentStatus.Cancelled
                        : ShipmentStatus.Delivered;
                    hub.ChangeShipmentStatus(assignment.Shipment.TrackingId, finalStatus);
                    assignment.Driver.markAvailable();
                    driverActivity.Add($"[DRIVER] {DateTime.UtcNow:HH:mm:ss.fff} UTC | {assignment.Label} is available again after {assignment.Shipment.TrackingId} became {finalStatus}.");
                }
            }

            Console.WriteLine("\nPending shipments");
            foreach (var shipment in pendingShipments)
            {
                PrintShipment(shipment);
            }

            Console.WriteLine("\nTracking lookup for S3");
            PrintShipment(hub["S3"]);

            Console.WriteLine("\nLoyalty points");
            Console.WriteLine($"{"Customer",-16} | {"Points",6}");
            Console.WriteLine("-----------------+-------");
            foreach (var customer in shipments.Select(shipment => shipment.CustomerName).Distinct())
            {
                loyaltyService.PointsByCustomer.TryGetValue(customer, out int points);
                Console.WriteLine($"{customer,-16} | {points,6}");
            }

            Console.WriteLine($"\nDriver activity ({driverActivity.Count} entries)");
            foreach (var entry in driverActivity)
            {
                Console.WriteLine(entry);
            }

            Console.WriteLine($"\nAudit log ({logService.Logs.Count} entries, UTC)");
            foreach (var entry in logService.Logs)
            {
                Console.WriteLine(entry);
            }

            Console.WriteLine($"\nFinal shipment statuses ({hub.TotalShipments})");
            Console.WriteLine($"{"Tracking ID",-12} | {"Customer",-12} | {"Status",-12}");
            Console.WriteLine("-------------+--------------+-------------");
            hub.ForEachShipment(shipment =>
                Console.WriteLine($"{shipment.TrackingId,-12} | {shipment.CustomerName,-12} | {shipment.Status,-12}"));

            Console.WriteLine($"Delivered: {hub.FindShipments(shipment => shipment.Status == ShipmentStatus.Delivered).Count()}");
            Console.WriteLine($"Cancelled: {hub.FindShipments(shipment => shipment.Status == ShipmentStatus.Cancelled).Count()}");
            Console.WriteLine($"Queued for dispatch: {hub.QueuedForDispatch}");
        }

        static (string Label, Driver Driver) CreateDriver(string id, string name, string phoneNumber)
        {
            return ($"{id} - {name}", new Driver(id, name, phoneNumber));
        }

        static void PrintShipment(Shipment shipment)
        {
            Console.WriteLine(
                $"{shipment.TrackingId} | {shipment.GetType().Name} | {shipment.CustomerName} | " +
                $"{shipment.DestinationAddress} | Weight: {shipment.Weight} | " +
                $"Price: {shipment.CalculateShippingPrice():0.00} | " +
                $"Shipping time: {shipment.CalculateShippingTime()} | {shipment.Status}");

            if (shipment is RefrigeratedShipment refrigeratedShipment)
            {
                Console.WriteLine($"  Target temperature: {refrigeratedShipment.targetTemperature}");
            }
        }
    }
}
