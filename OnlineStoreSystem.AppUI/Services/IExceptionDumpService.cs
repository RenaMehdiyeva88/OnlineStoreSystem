using System.Threading.Tasks;

namespace OnlineStoreSystem.AppUI.Services
{
    public interface IExceptionDumpService
    {
        Task<string> SaveAsync(string details, string? tag = null);
        Task<string> SaveAsync(System.Exception ex, string? tag = null);
    }
}
