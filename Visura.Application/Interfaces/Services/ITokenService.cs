using System;
using System.Collections.Generic;
using System.Text;
using Visura.Domain.Entities;

namespace Visura.Application.Interfaces.Services
{
    public interface ITokenService
    {
        string GenerateToken(Usuario usuario);
    }
}
