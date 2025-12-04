using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ControleDeFuncionarios.Entities;
using Dapper;
using Microsoft.Data.SqlClient;

namespace ControleDeFuncionarios.Repositories
{
    //classe de repositório de banco de dados para funcionario
    public class FuncionarioRepository
    {
        //atributo
        private string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=BDFuncionarios;Integrated Security=True;";

        public void Inserir(Funcionario funcionario) 
        {
            //abrindo conexão com o BD
            using (var connection = new SqlConnection(connectionString))
            {
                //escrever o comando SQL que será executado no Banco de Dados
                var sql = """
                    INSERT INTO FUNCIONARIOS (ID, NOME, CPF,MATRICULA, DATAADMISSAO, SALARIO)
                    VALUES(@Id, @Nome,@Cpf,@Matricula, @DataAdmissao, @Salario)
                    """;
                //Executar o Comando Sql no banco de dados
                connection.Execute(sql, funcionario);
            }
        }
    }
}
