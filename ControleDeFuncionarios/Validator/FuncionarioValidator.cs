using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ControleDeFuncionarios.Entities;
using FluentValidation;

namespace ControleDeFuncionarios.Validator
{
    public class FuncionarioValidator : AbstractValidator<Funcionario>
    {
        public FuncionarioValidator()
        {
            RuleFor(f => f.Nome)
                .NotEmpty().WithMessage("Nome é Obrigatório")
                .MinimumLength(6).WithMessage("Nome deve ter no maximo 6 digitos");
            RuleFor(f => f.Cpf)
                .NotEmpty().WithMessage("O Cpf é obrigatorio")
                .Matches("^[0-9]{11}$");
            RuleFor(f => f.Matricula)
                .NotEmpty().WithMessage("A Matricula é obrigatorio")
                .Matches("^[A-Za-z0-9]{5,10}$");
            RuleFor(f => f.DataAdmissao)
                .NotNull().WithMessage("A Data de Admissão é obrigatorio")
                .Must(data => data < DateTime.Now).WithMessage("Data de validação deve ser menor que a data atual.");
            RuleFor(f => f.Salario)
                .NotNull().WithMessage("A Salario é obrigatorio")
                .Must(salario => salario > 0).WithMessage("O salario deve ser maior que zero");








        }
    }
}
