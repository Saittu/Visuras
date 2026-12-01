using System;
using System.Collections.Generic;
using System.Text;
using Visura.Domain.Entities;

namespace Visura.Application.Interfaces
{
    public interface IUsuarioRepository
    {
        public Task<List<Usuario>> ObterTodosAsync();
    }
}
