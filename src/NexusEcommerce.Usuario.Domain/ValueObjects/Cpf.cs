using System;
using System.Linq; // Obrigatório para o Where, ToArray, Distinct e Count!

namespace NexusEcommerce.Usuario.Domain.ValueObjects
{
    public record Cpf
    {
        public string Numero { get; }

        public Cpf(string numero)
        {
            // Remove todos os caracteres não numéricos de forma segura
            var numeroLimpo = new string(numero?.Where(char.IsDigit).ToArray() ?? Array.Empty<char>());

            // O Fail-Fast é uma abordagem onde o sistema falha rapidamente ao detectar um erro.
            // Se o número fornecido for inválido, lançamos uma exceção imediatamente 
            // para evitar que o sistema continue com um estado inconsistente na memória.
            if (!IsValidCpf(numeroLimpo))
            {
                throw new ArgumentException("O CPF informado é inválido.", nameof(numero));
            }

            // Atribuir o valor validado à propriedade!
            Numero = numeroLimpo;
        }

        private static bool IsValidCpf(string cpf)
        {
            // Verifica se tem 11 dígitos ou se todos os números são iguais (ex: 111.111.111-11)
            if (cpf.Length != 11 || cpf.Distinct().Count() == 1) return false;

            // Cálculo matemático do Dígito Verificador
            int[] multiplicador1 = new int[9] { 10, 9, 8, 7, 6, 5, 4, 3, 2 };
            int[] multiplicador2 = new int[10] { 11, 10, 9, 8, 7, 6, 5, 4, 3, 2 };

            string tempCpf = cpf.Substring(0, 9);
            int soma = 0;

            for (int i = 0; i < 9; i++)
                soma += int.Parse(tempCpf[i].ToString()) * multiplicador1[i];

            int resto = soma % 11;
            resto = resto < 2 ? 0 : 11 - resto;

            string digito = resto.ToString();
            tempCpf += digito;
            soma = 0;

            for (int i = 0; i < 10; i++)
                soma += int.Parse(tempCpf[i].ToString()) * multiplicador2[i];

            resto = soma % 11;
            resto = resto < 2 ? 0 : 11 - resto;

            digito += resto.ToString();

            return cpf.EndsWith(digito);
        }
    }
}