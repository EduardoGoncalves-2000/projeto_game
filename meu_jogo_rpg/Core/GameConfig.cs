namespace meu_jogo_rpg.Core
{
    /// <summary>
    /// Configurações globais do jogo (balanço, chances, fatores, etc).
    /// </summary>
    public static class GameConfig
    {
        // XP base necessária por nível (ex: nivel * XP_BASE_POR_NIVEL)
        public const int XpBasePorNivel = 10;

        // Quanto de vida o guerreiro ganha ao subir de nível
        public const int HpPorNivelGuerreiro = 5;

        // Quanto de ataque o guerreiro ganha ao subir de nível
        public const int AtaquePorNivelGuerreiro = 2;

        // Quanto de defesa o guerreiro ganha ao subir de nível
        public const int DefesaPorNivelGuerreiro = 1;

        // Chance de crítico em porcentagem (ex: 10 = 10%)
        public const int ChanceCriticoPercentual = 10;

        // Variação de dano (ex: ±2)
        public const int VariacaoDano = 2;
    }
}