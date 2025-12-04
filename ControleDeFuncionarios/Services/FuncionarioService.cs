using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ControleDeFuncionarios.Entities;
using ControleDeFuncionarios.Repositories;
using ControleDeFuncionarios.Validator;

namespace ControleDeFuncionarios.Services
{
    /// <summary>
    /// Classe de serviço para operações e regras de egócio de funcionário
    /// </summary>
    public class FuncionarioService
    {
        /// <summary>
        /// metodo para realizar o cadastro de um novo funcionário
        /// </summary>
        /// <param name="funcionario"></param>
        public void CadastrarFuncionario(Funcionario funcionario)
        {
            //criando um onketo da classe de validação
            var validator = new FuncionarioValidator();

            //executando as validações no objeto funcionario
            var result = validator.Validate(funcionario);

            //verificar se todos os campos foram validados com sucesso
            if (result.IsValid)
            {
                //criando um objeto da classe repositorio
                var funcionarioRepository = new FuncionarioRepository();
                //inserir o funcionario no banco de dados
                funcionarioRepository.Inserir(funcionario);
                Console.WriteLine("\n FUNCIONARIO CADASTRADO COM SUCESSO!");
            }
            else
            {
                Console.WriteLine("\n OCORRERAM ERROS DE VALIDAÇÃO:");
                foreach (var item in result.Errors)
                {
                    Console.WriteLine("Erro: " + item.ErrorMessage);
                }
            }
        }
    }
}
