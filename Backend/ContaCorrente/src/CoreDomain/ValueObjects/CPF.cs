using BankMore.Events.Exceptions;
using System;
using System.Text.RegularExpressions;

namespace CoreDomain.ValueObjects
{
    public class CPF : IEquatable<CPF>
    {
        public string Valor { get; }

        protected CPF() { }

        public CPF(string valor)
        {
            var cpfLimpo = Normalizar(valor);

            if (!CpfValido(cpfLimpo))
                throw new BankMoreException("CPF inválido.");

            Valor = cpfLimpo;
        }

        public override string ToString() => Valor;

        private static string Normalizar(string input)
        {
            return Regex.Replace(input ?? "", @"[^\d]", "");
        }

        private static bool CpfValido(string cpf)
        {
            if (cpf.Length != 11 || new string(cpf[0], 11) == cpf)
                return false;

            int[] multiplicador1 = { 10, 9, 8, 7, 6, 5, 4, 3, 2 };
            int[] multiplicador2 = { 11, 10, 9, 8, 7, 6, 5, 4, 3, 2 };

            var tempCpf = cpf.Substring(0, 9);
            var soma = 0;

            for (int i = 0; i < 9; i++)
                soma += int.Parse(tempCpf[i].ToString()) * multiplicador1[i];

            var resto = soma % 11;
            var digito1 = resto < 2 ? 0 : 11 - resto;

            tempCpf += digito1;
            soma = 0;

            for (int i = 0; i < 10; i++)
                soma += int.Parse(tempCpf[i].ToString()) * multiplicador2[i];

            resto = soma % 11;
            var digito2 = resto < 2 ? 0 : 11 - resto;

            return cpf.EndsWith(digito1.ToString() + digito2.ToString());
        }

        public override bool Equals(object obj) => Equals(obj as CPF);

        public bool Equals(CPF other) => other != null && Valor == other.Valor;

        public override int GetHashCode() => Valor.GetHashCode();

        public static implicit operator string(CPF cpf) => cpf?.Valor;
        public static explicit operator CPF(string valor) => new CPF(valor);
    }
}