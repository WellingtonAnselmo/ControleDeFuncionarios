using ControleDeFuncionarios.Controllers;

//criando uma instancia da classe controle
var funcionarioController = new FuncionarioController();

//executar o controlador
funcionarioController.CadastrarFuncionario();

//pausar o prompt
Console.WriteLine("aperte qualquer tecla para fechar");
Console.ReadKey();