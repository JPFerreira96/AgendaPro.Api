using Agenda.Api.Models;

namespace Agenda.Api.Repositories
{
    public interface IUserRepository
    {
        // Buscar por e-mail (login, registro, etc.)
        Task<User?> GetByEmailAsync(string email);

        // Buscar por ID (edição de usuário)
        Task<User?> GetByIdAsync(int id);

        // Listar todos os usuários (tela "Lista de usuários")
        Task<IEnumerable<User>> GetAllAsync();

        // Criar usuário (registro)
        Task<User> CreateAsync(User user);

        // Atualizar usuário (nome, e-mail, senha)
        Task UpdateAsync(User user);
    }
}
