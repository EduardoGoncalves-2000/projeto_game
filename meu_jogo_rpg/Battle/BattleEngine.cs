using System;
using meu_jogo_rpg.Entities;

namespace meu_jogo_rpg.Battle
{
    /// <summary>
    /// Responsável por executar uma batalha entre o Guerreiro e um Monstro.
    /// Controla os turnos, aplica dano e decide o vencedor.
    /// </summary>
    public class BattleEngine
    {
        private readonly Guerreiro _guerreiro;

        public BattleEngine(Guerreiro guerreiro)
        {
            _guerreiro = guerreiro;
        }

        /// <summary>
        /// Executa uma batalha contra o monstro informado.
        /// Retorna true se o guerreiro venceu, false se morreu.
        /// (Mais pra frente podemos trocar por um BattleResult mais rico.)
        /// </summary>
        public bool LutarContra(Monstro monstro)
        {
            // TODO:
            // - enquanto ambos estiverem vivos:
            //   - turno do guerreiro
            //   - se monstro morrer, fim
            //   - turno do monstro
            //   - se guerreiro morrer, fim
            // - exibir logs básicos no console (posteriormente)
            // - retornar se o guerreiro venceu ou não

            return false; // placeholder
        }

        /// <summary>
        /// Executa o turno de ataque do guerreiro contra o monstro.
        /// </summary>
        private void TurnoGuerreiro(Monstro monstro)
        {
            // TODO:
            // - calcular dano usando DamageCalculator
            // - aplicar dano com monstro.ReceberDano(...)
            // - exibir no console o ataque (depois)
        }

        /// <summary>
        /// Executa o turno de ataque do monstro contra o guerreiro.
        /// </summary>
        private void TurnoMonstro(Monstro monstro)
        {
            // TODO:
            // - calcular dano usando DamageCalculator
            // - aplicar dano com _guerreiro.ReceberDano(...)
            // - exibir no console o ataque (depois)
        }
    }
}