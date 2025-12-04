
namespace Gimnasio.Core.Interfaces
{
    public interface IPasswordService
    {
        string Hash(string password);
        bool Check(string password, string hash);
    }
}