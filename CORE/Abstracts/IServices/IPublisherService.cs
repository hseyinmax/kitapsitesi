using CORE.Concretes.Entities;
using CORE.Utils;
namespace CORE.Abstracts.IServices
{
    public interface IPublisherService
    {
        IEnumerable<Publisher> GetPublishers();
        Task<Reply> CreatePublisherAsync(string name);
        Task<Reply> UpdatePublisherAsync(int id, string name);
        Task<Reply> DeletePublisherAsync(int id);
    }
}