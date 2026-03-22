using VehicleManager.Data;
using VehicleManager.Models;

namespace VehicleManager.Services
{
    public class VehicleService
    {
        public void AddVehicle(Vehicle vehicle)
        {
            using VehicleDbContext context = new VehicleDbContext();
            context.Vehicles.Add(vehicle);
            context.SaveChanges();
        }

        public List<Vehicle> GetAllVehicles()
        {
            using VehicleDbContext context = new VehicleDbContext();
            return context.Vehicles.ToList();
        }

        public Vehicle? GetVehicleById(int id)
        {
            using VehicleDbContext context = new VehicleDbContext();
            return context.Vehicles.Find(id);
        }

        public bool UpdateVehicle(Vehicle updatedVehicle)
        {
            using VehicleDbContext context = new VehicleDbContext();
            Vehicle? existingVehicle = context.Vehicles.Find(updatedVehicle.VehicleId);

            if (existingVehicle == null)
                return false;

            existingVehicle.Vin = updatedVehicle.Vin;
            existingVehicle.Make = updatedVehicle.Make;
            existingVehicle.Model = updatedVehicle.Model;
            existingVehicle.Year = updatedVehicle.Year;
            existingVehicle.Price = updatedVehicle.Price;

            context.SaveChanges();
            return true;
        }

        public bool DeleteVehicle(int id)
        {
            using VehicleDbContext context = new VehicleDbContext();
            Vehicle? vehicle = context.Vehicles.Find(id);

            if (vehicle == null)
                return false;

            context.Vehicles.Remove(vehicle);
            context.SaveChanges();
            return true;
        }
    }
}
