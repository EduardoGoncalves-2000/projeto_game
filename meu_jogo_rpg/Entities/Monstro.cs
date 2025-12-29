using System;

namespace meu_jogo_rpg.Entities
{
    public class Monstro : StatusBase
    {
        public int ExperienciaConcedida { get; private set; }
        public int OuroConcedido { get; private set; }
        public string Tipo { get; private set; }

        // Construtor do monstro
        public Monstro(
            string tipo,
            int nivel,
            int hpMaximo,
            int ataque,
            int defesa,
            int experienciaConcedida,
            int ouroConcedido)
        {
            Tipo = tipo;
            Nome = tipo;
            Nivel = Math.Max(1, nivel);
            HpMaximo = hpMaximo;
            HpAtual = hpMaximo;
            Ataque = ataque;
            Defesa = defesa;
            ExperienciaConcedida = experienciaConcedida;
            OuroConcedido = ouroConcedido;
        }

        // Método para atacar
        public int Atacar()
        {
            // TODO: retornar dano do monstro
            return 0;
        }
    }
}
