using Spectre.Console;
using VehicleManager.Data;

using VehicleManager.Models;
using VehicleManager.Services;

namespace VehicleManager.Root
{
    internal class Program
    {
        static void Main(string[] args)
        {
            VehicleService service = new VehicleService();

            AnsiConsole.MarkupLine("[bold green]Welcome to the Vehicle Manager![/]");
            AnsiConsole.MarkupLine("[bold yellow]Please select an option using arrow keys:[/]");

            var options = new[] { "Add Vehicle", "View Vehicles", "Delete Vehicle", "Edit Vehicle", "Exit" };

            while (true)
            {
                var selection = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("[cyan]Select an option:[/]")
                        .PageSize(10)
                        .AddChoices(options));

                switch (selection)
                {
                    case "Add Vehicle":
                        AddVehicle(service);
                        break;

                    case "View Vehicles":
                        ViewVehicles(service);

                        break;

                    case "Delete Vehicle":
                        DeleteVehicle(service);
                        break;

                    case "Edit Vehicle":
                        EditVehicle(service);
                        break;

                    case "Exit":
                        AnsiConsole.MarkupLine("[bold red]Exiting the application. Goodbye![/]");
                        return;
                }
            }
        }

        static void AddVehicle(VehicleService service)
        {
            AnsiConsole.MarkupLine("[bold blue]Add Vehicle[/]");

            string vin = AnsiConsole.Ask<string>("Enter VIN:");
            string make = AnsiConsole.Ask<string>("Enter Make:");
            string model = AnsiConsole.Ask<string>("Enter Model:");
            int year = AnsiConsole.Ask<int>("Enter Year:");
            decimal price = AnsiConsole.Ask<decimal>("Enter Price:");

            Vehicle vehicle = new Vehicle
            {
                Vin = vin,
                Make = make,
                Model = model,
                Year = year,
                Price = price
            };

            service.AddVehicle(vehicle);
            AnsiConsole.MarkupLine("[green]Vehicle added successfully![/]");
        }

        static void ViewVehicles(VehicleService service)
        {
            List<Vehicle> vehicles = service.GetAllVehicles();

            if (vehicles.Count == 0)
            {
                AnsiConsole.MarkupLine("[yellow]No vehicles found.[/]");
                return;
            }

            Table table = new Table();
            table.Border(TableBorder.Rounded);
            table.AddColumn("ID");
            table.AddColumn("VIN");
            table.AddColumn("Make");
            table.AddColumn("Model");
            table.AddColumn("Year");
            table.AddColumn("Price");

            foreach (var vehicle in vehicles)
            {
                table.AddRow(
                    vehicle.VehicleId.ToString(),
                    vehicle.Vin,
                    vehicle.Make,
                    vehicle.Model,
                    vehicle.Year.ToString(),
                    vehicle.Price.ToString("C"));
            }

            AnsiConsole.Write(table);
        }

        static void DeleteVehicle(VehicleService service)
        {
            int id = AnsiConsole.Ask<int>("Enter the [red]ID[/] of the vehicle to delete:");

            bool deleted = service.DeleteVehicle(id);

            if (deleted)
                AnsiConsole.MarkupLine("[green]Vehicle deleted successfully![/]");
            else
                AnsiConsole.MarkupLine("[red]Vehicle not found.[/]");
        }

        static void EditVehicle(VehicleService service)
        {
            int id = AnsiConsole.Ask<int>("Enter the [yellow]ID[/] of the vehicle to edit:");
            Vehicle? vehicle = service.GetVehicleById(id);

            if (vehicle == null)
            {
                AnsiConsole.MarkupLine("[red]Vehicle not found.[/]");
                return;
            }

            string newVin = AnsiConsole.Ask<string>($"VIN ({vehicle.Vin}):");
            string newMake = AnsiConsole.Ask<string>($"Make ({vehicle.Make}):");
            string newModel = AnsiConsole.Ask<string>($"Model ({vehicle.Model}):");
            int newYear = AnsiConsole.Ask<int>($"Year ({vehicle.Year}):");
            decimal newPrice = AnsiConsole.Ask<decimal>($"Price ({vehicle.Price}):");

            vehicle.Vin = newVin;
            vehicle.Make = newMake;
            vehicle.Model = newModel;
            vehicle.Year = newYear;
            vehicle.Price = newPrice;

            bool updated = service.UpdateVehicle(vehicle);

            if (updated)
                AnsiConsole.MarkupLine("[green]Vehicle updated successfully![/]");
            else
                AnsiConsole.MarkupLine("[red]Update failed.[/]");
        }
    }
}