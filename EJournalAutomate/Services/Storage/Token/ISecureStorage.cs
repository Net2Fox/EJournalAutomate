namespace EJournalAutomate.Services.Storage.Token
{
    public interface ISecureStorage
    {
        Task SaveAsync(string jsonValue);
        Task<string> LoadAsync();
        bool Exists();
    }
}
