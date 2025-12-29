using System;
using meu_jogo_rpg.Entities;

namespace meu_jogo_rpg.Core
{
    /// <summary>
    /// Controla o fluxo geral do jogo (loop principal).
    /// </summary>
    public class GameEngine
    {
        private readonly Guerreiro _guerreiro;

        public GameEngine(Guerreiro guerreiro)
        {
            _guerreiro = guerreiro;
        }

        /// <summary>
        /// Ponto de entrada do jogo (chamado pelo Program.cs).
        /// </summary>
        public void IniciarJogo()
        {
            // TODO: exibir informações iniciais do guerreiro
            // TODO: iniciar o loop principal do jogo

            // Exemplo de ideia (implementação vem depois):
            // LoopPrincipal();
        }

        /// <summary>
        /// Loop principal do jogo:
        /// enquanto o guerreiro estiver vivo, cria monstros e inicia batalhas.
        /// </summary>
        private void LoopPrincipal()
        {
            // TODO: implementar:
            // - enquanto guerreiro estiver vivo
            //   - criar monstro pela MonsterFactory
            //   - chamar sistema de batalha (BattleEngine)
            //   - processar vitória/derrota
        }

        /// <summary>
        /// Responsável por enfrentar um monstro específico.
        /// (Vai conversar com a BattleEngine futuramente).
        /// </summary>
        private void EnfrentarMonstro(Monstro monstro)
        {
            // TODO: chamar BattleEngine, exibir infos, etc.
        }

        /// <summary>
        /// Processa o que acontece quando o guerreiro vence:
        /// XP, ouro, subida de nível, etc.
        /// </summary>
        private void ProcessarVitoria(Monstro monstroDerrotado)
        {
            // TODO: calcular XP e ouro ganhos
            // TODO: aplicar ganho de XP e possível subida de nível
        }
    }
}