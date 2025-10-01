using CandidatosModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CandidatosBusiness
{
    public interface IUsuarioService
    {
        Task<UsuarioModel> RegistrarAsync(UsuarioModel user, string senhaPura);
        Task<UsuarioModel?> ValidarLoginAsync(string username, string senhaPura);
        Task<List<UsuarioModel>> ListarAsync();
        Task<UsuarioModel?> ObterAsync(Guid id);
        Task AtualizarAsync(UsuarioModel user);
        //Task AlterarSenhaAsync(Guid id, string novaSenha);
        Task InativarAsync(Guid id);
    }
}
