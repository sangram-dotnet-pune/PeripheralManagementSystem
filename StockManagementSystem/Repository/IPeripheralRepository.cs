using StockManagementSystem.Models;

namespace StockManagementSystem.Repository
{
    public interface IPeripheralRepository
    {

      ICollection<Peripheral> GetPeripherals();
        Task<Peripheral> GetPeripheralById(int id);
        Task<Peripheral>CreatePeripheral(Peripheral peripheral);

        Task<Peripheral> UpadtePeripheral(Peripheral peripheral);

        Task<bool> DeletePeripheralById(int id);

    }
}
