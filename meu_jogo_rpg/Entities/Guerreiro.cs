using meu_jogo_rpg.Entities;

namespace meu_jogo_rpg.Entities
{
    public class Guerreiro : StatusBase
    {
        public int ExperienciaAtual { get; private set; }
        public int ExperienciaParaProximoNivel { get; private set; }
        public int Ouro { get; private set; }

        // Construtor do Guerreiro
        public Guerreiro(string nome)
        {
            // TODO: inicializar status base e atributos iniciais
        }

        // Método para atacar (retorna dano bruto)
        public int Atacar()
        {
            // TODO: implementar cálculo básico do ataque
            return 0;
        }

        // Método para ganhar XP
        public void GanharExperiencia(int xp)
        {
            // TODO: adicionar XP e verificar subida de nível
        }

        // Subir o nível
        private void SubirNivel()
        {
            // TODO: aumentar atributos e resetar HP
        }

        // Adiciona ouro
        public void AdicionarOuro(int quantidade)
        {
            // TODO
        }

        // Tenta gastar ouro
        public bool TentarGastarOuro(int quantidade)
        {
            // TODO
            return false;
        }
    }
}
