using meu_jogo_rpg.Core;
using meu_jogo_rpg.Entities;

namespace meu_jogo_rpg.Services
{
    /// <summary>
    /// Responsável pelas regras de XP e nível do guerreiro.
    /// </summary>
    public static class LevelService
    {
        /// <summary>
        /// Calcula a quantidade de XP necessária para o próximo nível,
        /// com base no nível atual.
        /// </summary>
        public static int CalcularXpParaProximoNivel(int nivelAtual)
        {
            // TODO: implementar regra de cálculo de XP.
            // Ex: usar GameConfig.XpBasePorNivel * nivelAtual

            return 0; // valor placeholder
        }

        /// <summary>
        /// Aplica a subida de nível no guerreiro:
        /// - aumenta atributos (HP, ataque, defesa)
        /// - ajusta XP necessária
        /// - cura HP se for desejado
        /// </summary>
        public static void AplicarSubidaDeNivel(Guerreiro guerreiro)
        {
            // TODO:
            // - aumentar guerreiro.Nivel
            // - aumentar HpMaximo, Ataque, Defesa usando GameConfig
            // - ajustar ExperienciaParaProximoNivel
            // - curar HP (se essa for a regra)
        }
    }
}