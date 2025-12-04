    using Gimnasio.Core.DTOs;
    using Gimnasio.Core.Entities;
    using Gimnasio.Infrastructure.Data;
    
namespace Gimnasio.Core.Interfaces
{

    public interface ISecurityRepository : IBaseRepository<Security>
    {
        Task<Security> GetLoginByCredentials(UserLogin login);
    }

}