using System;

namespace CoreDomain.Entities
{
    public class ContaCorrente
    {
        public Guid Id { get; set; }
        public string Numero { get; set; }        
        public bool Ativo { get; set; }
        public string SenhaHash { get; set; }
        public string Salt { get; set; }
        public string Nome { get; set; }
        public Guid UsuarioId { get; set; }
        public virtual Usuario Usuario { get; set; }
        public virtual ICollection<Movimento> Movimentos { get; set; }
        protected ContaCorrente() { }

        public ContaCorrente(Guid usuarioId, string senhaHash, string salt)
        {
            Id = Guid.NewGuid();
            Ativo = true;
            Salt = salt;
            SenhaHash = senhaHash;
        }

        public void Inativar() => Ativo = false;

        public static string GerarNumeroConta()
        {
            return DateTime.UtcNow.Ticks.ToString().Substring(0, 10);
        }
        public void AtualizarSenha(string novaSenhaHash, string novoSalt)
        {
            SenhaHash = novaSenhaHash;
            Salt = novoSalt;
        }
    }
}