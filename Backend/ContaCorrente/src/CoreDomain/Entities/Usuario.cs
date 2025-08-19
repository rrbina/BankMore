using System;
using CoreDomain.ValueObjects;

namespace CoreDomain.Entities
{
    public class Usuario
    {
        public Guid Id { get; set; }        
        public CPF Cpf { get; set; }
        public string Nome { get; set; }
        public string Endereco { get; set; }

        public virtual ContaCorrente ContaCorrente { get; set; }

        public Usuario() { }

        public Usuario(CPF cpf,string endereco , string nome)
        {
            Id = Guid.NewGuid();
            Cpf = cpf;
            Endereco = endereco;
            Nome = nome;            
        }   
    }
}