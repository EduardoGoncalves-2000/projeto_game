using meu_jogo_rpg.Core;
using meu_jogo_rpg.Entities;

namespace meu_jogo_rpg.Battle
{
    /// <summary>
    /// Responsável pelo cálculo de dano entre duas entidades.
    /// Aplica ataque, defesa, variação e crítico.
    /// </summary>
    public static class DamageCalculator
    {
        /// <summary>
        /// Calcula o dano causado pelo atacante no defensor.
        /// </summary>
        public static int CalcularDano(StatusBase atacante, StatusBase defensor)
        {
            // TODO:
            // - usar atacante.Ataque e defensor.Defesa
            // - aplicar GameConfig.VariacaoDano
            // - aplicar chance de crítico com GameConfig.ChanceCriticoPercentual
            // - garantir dano mínimo de 1

            return 0; // valor placeholder
        }
    }
}