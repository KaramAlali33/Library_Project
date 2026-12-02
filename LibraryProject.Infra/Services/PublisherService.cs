using LibraryProject.Core.Interfaces.Repositories;
using LibraryProject.Core.Interfaces.Services;
using LibraryProject.Core.Models;

namespace LibraryProject.Core.Services
{
    public class PublisherService : IPublisherService
    {
        private readonly IPublisherRepository publisherRepository;

        public PublisherService(IPublisherRepository _publisherRepository)
        {
            publisherRepository = _publisherRepository;
        }

        public List<Publisher> GetAllPublishers() => publisherRepository.GetAllPublishers();

        public Publisher? GetPublisherById(int id) => publisherRepository.GetPublisherById(id);

        public void CreatePublisher(string name, string address, string phone) =>
            publisherRepository.CreatePublisher(name, address, phone);

        public void UpdatePublisher(int id, string name, string address, string phone) =>
            publisherRepository.UpdatePublisher(id, name, address, phone);

        public void DeletePublisher(int id) => publisherRepository.DeletePublisher(id);
    }
}

