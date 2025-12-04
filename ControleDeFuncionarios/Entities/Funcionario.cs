using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControleDeFuncionarios.Entities
{
    /// <summary>
    /// Modelo da entidade funcionario
    /// </summary>
    public class Funcionario : Pessoa
    {
        public string Matricula { get; set; } = string.Empty;
        public DateTime DataAdmissao { get; set; }
        public decimal Salario  { get; set; }
    }
}
