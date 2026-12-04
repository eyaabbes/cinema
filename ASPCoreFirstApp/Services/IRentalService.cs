using ASPCoreFirstApp.Models;

public interface IRentalService
{
    Task<List<RentalHistoryVm>> GetRentalHistoryAsync(int customerId);
}