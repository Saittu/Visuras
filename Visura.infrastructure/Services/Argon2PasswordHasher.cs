using Konscious.Security.Cryptography;
using System.Security.Cryptography;
using Visura.Application.Interfaces.Services;

public class Argon2PasswordHasher : IPasswordHasher
{
    private const int MemorySize = 65536;
    private const int Iterations = 3;
    private const int Parallelism = 2;

    public string Hash(string senha)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(16);
        byte[] passwordBytes = System.Text.Encoding.UTF8.GetBytes(senha);

        using var argon2 = new Argon2id(passwordBytes)
        {
            Salt = salt,
            DegreeOfParallelism = Parallelism,
            MemorySize = MemorySize,
            Iterations = Iterations
        };

        byte[] hash = argon2.GetBytes(32);

        return $"argon2id${Iterations}${MemorySize}${Parallelism}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
    }

    public bool Verify(string senha, string hashArmazenado)
    {
        try
        {
            var partes = hashArmazenado.Split('$');

            if (partes.Length != 6 || partes[0] != "argon2id")
                return false;

            int iterations = int.Parse(partes[1]);
            int memorySize = int.Parse(partes[2]);
            int parallelism = int.Parse(partes[3]);

            byte[] salt = Convert.FromBase64String(partes[4]);
            byte[] hashOriginal = Convert.FromBase64String(partes[5]);
            byte[] passwordBytes = System.Text.Encoding.UTF8.GetBytes(senha);

            using var argon2 = new Argon2id(passwordBytes)
            {
                Salt = salt,
                DegreeOfParallelism = parallelism,
                MemorySize = memorySize,
                Iterations = iterations
            };

            byte[] hashCalculado = argon2.GetBytes(hashOriginal.Length);

            return CryptographicOperations.FixedTimeEquals(
                hashOriginal,
                hashCalculado
            );
        }
        catch
        {
            return false;
        }
    }
}