using System;
using System.Collections.Generic;
using System.Text;

namespace Visura.Application.Interfaces.Services
{
    public interface IPasswordHasher
    {
        string Hash(string senha);
        bool Verify(string senha, string hash);
    }
}
