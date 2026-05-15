using Gencubinex.Models;

namespace Gencubinex.Repositories
{
    public interface IMessageRepository
    {
        Task SendMessage(MessageModel model);

        Task<List<MessageModel>> GetInbox(string email);

        Task<List<MessageModel>> GetSent(string email);

        Task<List<MessageModel>> GetDrafts(string email);

        Task<List<MessageModel>> GetTrash(string email);

        Task MoveToTrash(int id);

        Task MarkAsRead(int id);
        Task<int> MoveToTrash1(int id);

    }
}
