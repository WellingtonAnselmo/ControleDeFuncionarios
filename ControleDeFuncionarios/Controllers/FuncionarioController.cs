using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ControleDeFuncionarios.Entities;
using ControleDeFuncionarios.Services;

namespace ControleDeFuncionarios.Controllers
{
    /// <summary>
    /// controlador para interação com o Funcionario
    /// </summary>
    public class FuncionarioController
    {
        /// <summary>
        /// metodo criado para realizar o cadastro do funcionario pelo console
        /// </summary>
        public void CadastrarFuncionario()
        {
            Console.WriteLine("\n *** CADASTRO DE FUNCIONARIOS *** \n ");
            //criando objeto da classe funcionario
            var funcionario = new Funcionario();

            Console.Write("INFORME O NOME DO FUNCIONARIO.............: \n");
            funcionario.Nome = Console.ReadLine() ?? string.Empty;
            
            Console.Write("INFORME CPF DO FUNCIONARIO................: \n");
            funcionario.Cpf = Console.ReadLine() ?? string.Empty;

            Console.Write("INFORME A MATRICULA DO FUNCIONARIO........: \n");
            funcionario.Matricula = Console.ReadLine() ?? string.Empty;

            Console.Write("INFORME A DATA DE ADMISSÃO DO FUNCIONARIO.: \n");
            funcionario.DataAdmissao = DateTime.Parse(Console.ReadLine() ?? string.Empty);

            Console.Write("INFORME O SALARIO DO FUNCIONARIO..........: \n");
            funcionario.Salario = decimal.Parse(Console.ReadLine() ?? string.Empty);

            //Criar um objeto da camada de serviços
            var funcionarioService = new FuncionarioService();

            //Executando o cadastro do funcionario
            funcionarioService.CadastrarFuncionario(funcionario);

        }

    }
}
