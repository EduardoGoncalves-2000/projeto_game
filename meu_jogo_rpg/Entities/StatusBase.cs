namespace meu_jogo_rpg.Entities
{
    public abstract class StatusBase
    {
        public string Nome { get; protected set; }
        public int Nivel { get; protected set; }
        public int HpMaximo { get; protected set; }
        public int HpAtual { get; protected set; }
        public int Ataque { get; protected set; }
        public int Defesa { get; protected set; }
        public bool EstaVivo => HpAtual > 0;

        // Método para receber dano
        // (a lógica virá depois)
        public void ReceberDano(int dano)
        {
            // TODO: implementar a regra de dano
        }

        // Método para curar HP para o máximo
        public void CurarTotal()
        {
            // TODO: implementar cura total
        }
    }
}