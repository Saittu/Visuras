using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Visura.Application.Interfaces;
using Visura.Domain.Entities;
using Visura.infrastructure.Persistence.Context;

namespace Visura.infrastructure.Persistence.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly VisuraDbContext _context;

        public UsuarioRepository(VisuraDbContext context)
        {
            _context = context;
        }

        public async Task<List<Usuario>> ObterTodosAsync()
        {
            return await _context.Usuarios.AsNoTracking().ToListAsync();
        }
    }
}
