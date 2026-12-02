using SVG.Domain.Configurations.Interface;
using SVG.Domain.Entities.Identity;
using SVG.Domain.Interfaces.Repositories;
using SVG.Domain.Services;

namespace SVG.Domain.Interfaces.Services
{
  public class UsuarioService : ServiceBase<Usuario>, IUsuarioService
  {
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly IPasswordService _passwordService;

    public UsuarioService(
      IUsuarioRepository usuarioRepository,
      IPasswordService passwordService,
      IRoleRepository roleRepository)
      : base(usuarioRepository)
    {
      _passwordService = passwordService;
      _usuarioRepository = usuarioRepository;
      _roleRepository = roleRepository;
    }

    public async Task<Usuario?> ValidarLogin(string pLogin, string pSenha)
    {
      var usuario = await _usuarioRepository.ObterPorLoginAsync(pLogin);
      if (usuario == null || !usuario.Ativo)
        return null;

      if (!_passwordService.Verificar(usuario, pSenha))
        return null;

      return usuario;
    }

    public async Task CriarUsuarioAsync(Usuario usuario)
    {
      var existente = await _usuarioRepository.ObterPorLoginAsync(usuario.Login);
      if (existente != null)
        throw new Exception("Já existe um usuário com este login.");

      usuario.DataHoraCriacao = DateTime.UtcNow;
      usuario.DataHoraAlteracao = usuario.DataHoraCriacao;
      _usuarioRepository.Add(usuario);
    }

    // A autorização da recuperação deve ser consumida pelo chamador antes desta operação.
    public async Task RedefinirSenhaAsync(int usuarioId, string novaSenha)
    {
      var usuario = await _usuarioRepository.ObterPorIdAsync(usuarioId)
        ?? throw new InvalidOperationException("Usuário não encontrado.");
      if (!usuario.Ativo)
        throw new InvalidOperationException("Usuário inativo. Procure a administração.");
      usuario.PasswordHash = _passwordService.Hash(usuario, novaSenha);
      usuario.DataHoraAlteracao = DateTime.UtcNow;
      _usuarioRepository.Update(usuario);
    }

    public async Task CriarSenhaAsync(int pUsuarioID, string pSenha)
    {
      var usuario = await _usuarioRepository.ObterPorIdAsync(pUsuarioID)
        ?? throw new Exception("Usuário não encontrado");

      usuario.PasswordHash = _passwordService.Hash(usuario, pSenha);
      usuario.DataHoraAlteracao = DateTime.UtcNow;
      _usuarioRepository.Update(usuario);
    }

    public async Task AlterarSenhaAsync(int pUsuarioId, string pSenhaAtual, string pNovaSenha)
    {
      var usuario = await _usuarioRepository.ObterPorIdAsync(pUsuarioId)
          ?? throw new Exception("Usuário não encontrado");

      if (!_passwordService.Verificar(usuario, pSenhaAtual))
        throw new Exception("Senha atual inválida");

      usuario.PasswordHash = _passwordService.Hash(usuario, pNovaSenha);

      usuario.DataHoraAlteracao = DateTime.UtcNow;
      _usuarioRepository.Update(usuario);
    }

    public async Task CriarUsuarioComSenhaAsync(Usuario usuario, string senha)
    {
      usuario.PasswordHash = _passwordService.Hash(usuario, senha);
      GarantirRolePadrao(usuario);
      usuario.DataHoraCriacao = DateTime.UtcNow;
      usuario.DataHoraAlteracao = usuario.DataHoraCriacao;
      _usuarioRepository.Add(usuario);
    }

    private void GarantirRolePadrao(Usuario usuario)
    {
      usuario.Roles.Clear();
      var role = new Role();

      if (usuario.Operador != null)
      {
        var roleResult = _roleRepository.ObterPorNome("Operador");

        if (roleResult != null)
        {
          role.ID = roleResult.ID;
          role.Nome = roleResult.Nome;

          usuario.Roles.Add(new UsuarioRole
          {
            RoleID = role.ID
          });
        }
      }
      else
      {
        var roleResult = _roleRepository.ObterPorNome("Admin");

        if (roleResult != null)
        {
          role.ID = roleResult.ID;
          role.Nome = roleResult.Nome;

          usuario.Roles.Add(new UsuarioRole
          {
            RoleID = role.ID
          });
        }
      }
    }

    public Task<Usuario?> ObterPorIdAsync(int id)
    {
      return _usuarioRepository.ObterPorIdAsync(id);
    }

    public Task<Usuario?> ObterPorLoginAsync(string login)
    {
      return _usuarioRepository.ObterPorLoginAsync(login);
    }

    public Task<IEnumerable<Usuario>> ListarAsync()
    {
      return _usuarioRepository.ListarAsync();
    }
  }
}
