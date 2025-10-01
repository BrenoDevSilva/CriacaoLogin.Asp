using CandidatosData;
using CandidatosModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;



namespace CandidatosBusiness
{
    public class UsuarioService : IUsuarioService
    {
        private readonly ApplicationDbContext _db;
        public UsuarioService(ApplicationDbContext db) => _db = db;

        public async Task<UsuarioModel> RegistrarAsync(UsuarioModel user, string senhaPura)
        {
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(senhaPura);
            _db.Usuarios_teste.Add(user);
            await _db.SaveChangesAsync();
            return user;
        }

        public async Task<UsuarioModel?> ValidarLoginAsync(string username, string senhaPura)
        {
            var user = await _db.Usuarios_teste.AsNoTracking()
                .FirstOrDefaultAsync(u => u.Username == username && u.SenhaFraca == senhaPura);
            if (user == null) return null;

            return user;
        }

        public async Task<List<UsuarioModel>> ListarAsync()
            => await _db.Usuarios_teste.AsNoTracking()
                                 .OrderBy(u => u.Nome)
                                 .ToListAsync();

        public Task<UsuarioModel?> ObterAsync(Guid id)
            => _db.Usuarios_teste.AsNoTracking()
                           .FirstOrDefaultAsync(u => u.Id == id);

        public async Task AtualizarAsync(UsuarioModel user)
        {
            _db.Usuarios_teste.Update(user);
            await _db.SaveChangesAsync();
        }

        public async Task InativarAsync(Guid id)
        {
            var user = await _db.Usuarios_teste.FindAsync(id);
            if (user == null) return;

            user.Ativo = false;
            await _db.SaveChangesAsync();
        }
    }
}

