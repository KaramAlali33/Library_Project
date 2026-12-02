using LibraryProject.Core.Models;

namespace LibraryProject.Core.Interfaces.Services
{
    public interface IPublisherService
    {
        List<Publisher> GetAllPublishers();
        Publisher? GetPublisherById(int id);
        void CreatePublisher(string name, string address, string phone);
        void UpdatePublisher(int id, string name, string address, string phone);
        void DeletePublisher(int id);
    }
}

