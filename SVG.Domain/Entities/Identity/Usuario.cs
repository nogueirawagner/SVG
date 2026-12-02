using System.ComponentModel.DataAnnotations.Schema;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SVG.Domain.Entities.Identity
{
  public class Usuario
  {
    public int ID { get; set; }
    public string Login { get; set; } = null!;
    public string Nome { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public bool Ativo { get; set; }

    // UTC. Na criação, ambas recebem o mesmo horário; depois só a alteração é atualizada.
    [Column(TypeName = "datetime2")]
    public DateTime DataHoraCriacao { get; set; }
    [Column(TypeName = "datetime2")]
    public DateTime DataHoraAlteracao { get; set; }

    // 🔹 FK opcional
    public Operador? Operador { get; set; }

    public ICollection<UsuarioRole> Roles { get; set; } = new List<UsuarioRole>();
  }
}

