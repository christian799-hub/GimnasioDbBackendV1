
namespace Gimnasio.Core.Services
{
    using Gimnasio.Core.DTOs;
    using Gimnasio.Core.Entities;
    using Gimnasio.Core.Exceptions;
    using Gimnasio.Core.Interfaces;
    using Gimnasio.Infrastructure.Data;

       public class SecurityService : ISecurityService
    {
        private readonly IUnitOfWork _unitOfWork;

        public SecurityService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Security> GetLoginByCredentials(UserLogin userLogin)
        {
            return await _unitOfWork.SecurityRepository.GetLoginByCredentials(userLogin);
        }

        public async Task RegisterUser(Security security)
        {

            // Buscar el usuario 
            var usuario = await _unitOfWork.usuarioRepository.GetByIdAsync(security.UsuarioId);

            if (usuario == null)
            {
                throw new BussinesException($"No se encontró un usuario con Id {security.UsuarioId}");
            }

            // Verificar que el usuario no tenga ya una cuenta de seguridad
            var existingSecurity = await _unitOfWork.SecurityRepository.GetByIdAsync(security.UsuarioId);
            if (existingSecurity != null)
            {
                throw new BussinesException($"El usuario ya tiene una cuenta de seguridad (Id: {existingSecurity.Id})");
            }
            
            security.UsuarioId = usuario.Id;
        
            await _unitOfWork.SecurityRepository.AddAsync(security);
            await _unitOfWork.SaveChangesAsync();
        }
    }

}