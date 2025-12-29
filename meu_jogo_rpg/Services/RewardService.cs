using meu_jogo_rpg.Entities;

namespace meu_jogo_rpg.Services
{
    /// <summary>
    /// Responsável por calcular e aplicar recompensas após batalhas:
    /// XP, ouro e (futuramente) itens.
    /// </summary>
    public static class RewardService
    {
        /// <summary>
        /// Calcula a quantidade de XP que o guerreiro deve ganhar
        /// ao derrotar um monstro.
        /// </summary>
        public static int CalcularXpGanha(Monstro monstro)
        {
            // TODO: usar monstro.ExperienciaConcedida
            // ou alguma fórmula baseada no nível do monstro.

            return 0; // valor placeholder
        }

        /// <summary>
        /// Calcula a quantidade de ouro que o guerreiro deve ganhar
        /// ao derrotar um monstro.
        /// </summary>
        public static int CalcularOuroGanho(Monstro monstro)
        {
            // TODO: usar monstro.OuroConcedido
            // ou alguma fórmula baseada no tipo/nivel do monstro.

            return 0; // valor placeholder
        }

        /// <summary>
        /// Aplica diretamente XP e ouro ganhos ao guerreiro,
        /// com base no monstro derrotado.
        /// </summary>
        public static void AplicarRecompensas(Guerreiro guerreiro, Monstro monstro)
        {
            // TODO:
            // - calcular XP via CalcularXpGanha
            // - calcular ouro via CalcularOuroGanho
            // - chamar guerreiro.GanharExperiencia(...)
            // - chamar guerreiro.AdicionarOuro(...)
        }
    }
}