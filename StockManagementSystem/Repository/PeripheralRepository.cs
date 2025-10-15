using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using StockManagementSystem.Models;

namespace StockManagementSystem.Repository
{
    public class PeripheralRepository : IPeripheralRepository
    {
        private readonly AppDbContext _appDbContext;
        public PeripheralRepository(AppDbContext appDb) { _appDbContext = appDb; }
        public async Task<Peripheral> CreatePeripheral(Peripheral peripheral)
        {
            if (peripheral == null) throw new ArgumentNullException("Model is Null");
            var p = GetPeripheralById(peripheral.Id);

            if (p == null)
            {
                return null;
            }


           await _appDbContext.peripherals.AddAsync(peripheral);
            await _appDbContext.SaveChangesAsync();
            return peripheral;
        }

        public async Task<bool> DeletePeripheralById(int id)
        {
          
            var p =  await GetPeripheralById(id);

            if (p == null) {
                return false;
            }

             _appDbContext.peripherals.Remove(p);
            await _appDbContext.SaveChangesAsync();

            return true;
        }

        public async Task<Peripheral> GetPeripheralById(int id)
        {
            return await _appDbContext.peripherals.FirstOrDefaultAsync(x => x.Id == id);
        }

        public  ICollection<Peripheral> GetPeripherals()
        {
            return  _appDbContext.peripherals.ToList();
        }

        public async Task<Peripheral> UpadtePeripheral(Peripheral peripheral)
        {
            var p = await GetPeripheralById(peripheral.Id);

            if (p == null)
            {
                return null;
            }

            _appDbContext.Update(peripheral);
            await _appDbContext.SaveChangesAsync();
            return peripheral;


        }
    }
}
