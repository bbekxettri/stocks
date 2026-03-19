using api.Interfaces;
using api.Models;

namespace api.Service;

public class FMPService : IFMPService
{
    public Task<Stock?> FindStockBySymbolAsync(string symbol)
    {
        throw new NotImplementedException();
    }
}
