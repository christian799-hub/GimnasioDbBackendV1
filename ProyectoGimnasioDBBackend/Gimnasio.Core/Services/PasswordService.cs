using System.Security.Cryptography;
using Gimnasio.Core.CustomEntities;
using Gimnasio.Core.Interfaces;
using Microsoft.Extensions.Options;

namespace Gimnasio.Core.Services{
    public class PasswordService : IPasswordService
    {
        private readonly PasswordOptions _options;

        public PasswordService(IOptions<PasswordOptions> options)
        {
            _options = options.Value;
        }

        public string Hash(string password)
        {
            // Generar valor randomico del salt
            // Iteraciones . Salt . Password

                // Generar valor randomico del salt
            byte[] salt = RandomNumberGenerator.GetBytes(_options.SaltSize);
                // Implementacion del PWD
            byte[] key = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                _options.Iterations,
                HashAlgorithmName.SHA256,
                _options.KeySize);

            var keyBase64 = Convert.ToBase64String(salt);
            var saltBase64 = Convert.ToBase64String(key);

            return $"{_options.Iterations}.{keyBase64}.{saltBase64}";
        }

        public bool Check(string hash, string password)
        {
        var parts = hash.Split('.');
        if (parts.Length != 3)
        {
            throw new FormatException("El formato del Hash no es correcta.");
        }

        var iterations = Convert.ToInt32(parts[0]);
        var salt = Convert.FromBase64String(parts[1]);
        var key = Convert.FromBase64String(parts[2]);

        byte[] keyToCheck = Rfc2898DeriveBytes.Pbkdf2(
            password,
            salt,
            iterations,
            HashAlgorithmName.SHA256,
            _options.KeySize
        );

        return CryptographicOperations.FixedTimeEquals(keyToCheck, key);
        }   

    }
}