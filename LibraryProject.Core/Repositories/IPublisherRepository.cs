using LibraryProject.Core.Models;

namespace LibraryProject.Core.Interfaces.Repositories
{
    public interface IPublisherRepository
    {
        List<Publisher> GetAllPublishers();
        Publisher? GetPublisherById(int id);
        void CreatePublisher(string name, string address, string phone);
        void UpdatePublisher(int id, string name, string address, string phone);
        void DeletePublisher(int id);
    }
}

