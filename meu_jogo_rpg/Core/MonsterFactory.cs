using System;
using meu_jogo_rpg.Entities;

namespace meu_jogo_rpg.Core
{
    /// <summary>
    /// Responsável por criar monstros apropriados para o nível do guerreiro.
    /// </summary>
    public static class MonsterFactory
    {
        //O readonly aqui serve para garantir que o campo _random só receba aquela instância criada na declaração (ou no construtor estático) e nunca seja trocado depois. Assim, toda vez que MonsterFactory precisar de números aleatórios, ela vai reutilizar o mesmo objeto, evitando recriar Random a cada chamada (o que pode gerar padrões repetidos) e protegendo contra atribuições acidentais.
        private static readonly string[] Tipos = ["Slime", "Goblin", "Zumbie", "Esqueleto" ]; 
        private static readonly Random _random = new Random();

        public static Monstro CriarMonstroParaNivel(int nivelGuerreiro)
        {
            var tipo = SortearTipo();
            var nivelMonstro = CalcularNivelMonstro(nivelGuerreiro);

            //ta tipo assim aqui ele recebe os atributos ja calculados do tipo de mosntro escolhido ali em cima aleaetoriamentee guarda em uma tupla
            var (hp, ataque, defesa, xp, ouro) = CalcularAtributos(tipo, nivelMonstro);

            hp += Random.Shared.Next(-2, 4);         // -2 .. +3
            ataque += Random.Shared.Next(0, 3);      // 0 .. +2
            defesa += Random.Shared.Next(0, 2);      // 0 .. +1
            xp += Random.Shared.Next(0, 3);          // 0 .. +2
            ouro += Random.Shared.Next(0, 3);        // 0 .. +2

            // Garantias mínimas (evita números quebrados)
            if (hp < 1) hp = 1;
            if (ataque < 1) ataque = 1;
            if (defesa < 0) defesa = 0;
            if (xp < 1) xp = 1;
            if (ouro < 0) ouro = 0;

            return new Monstro(
                tipo,
                nivelMonstro,
                hp,
                ataque,
                defesa,
                xp,
                ouro
            );
        }

        private static string SortearTipo()
        {
            var index = Random.Shared.Next(0, Tipos.Length);
            return Tipos[index];
        }

        private static int CalcularNivelMonstro(int nivelGuerreiro)
        {
            var variacao = Random.Shared.Next(-1,2);
            var nivel = nivelGuerreiro + variacao;
            
            if (nivel > 1) nivel = 1;

            return nivel;            
        }

        private static (int hp, int ataque, int defesa, int xp, int ouro) CalcularAtributos(string tipo, int nivel)
        {
            return tipo switch
            {
                "Slime" => (
                    hp: 14 + (nivel * 5),
                    ataque: 2 + (nivel * 1 ),
                    defesa: 1 + (nivel / 3),
                    xp: 5 + (nivel * 3),
                    ouro: 3 + (nivel * 1)
                ),

                "Goblin" => (
                    hp: 10 + (nivel * 4),
                    ataque: 4 + (nivel * 2),
                    defesa: 1 + (nivel / 4),
                    xp: 6 + (nivel * 4),
                    ouro: 4 + (nivel * 2)
                ),

                "Lobo" => (
                    hp: 12 + (nivel * 4),
                    ataque: 3 + (nivel * 2),
                    defesa: 2 + (nivel / 3),
                    xp: 7 + (nivel * 3),
                    ouro: 4 + (nivel * 2)
                ),

                "Esqueleto" => (
                    hp: 11 + (nivel * 4),
                    ataque: 3 + (nivel * 1),
                    defesa: 3 + (nivel / 2),
                    xp: 7 + (nivel * 3),
                    ouro: 5 + (nivel * 1)
                ),

                // fallback caso algo estranho aconteça
                _ => (
                    hp: 10 + (nivel * 4),
                    ataque: 3 + (nivel * 2),
                    defesa: 1 + (nivel / 3),
                    xp: 5 + (nivel * 3),
                    ouro: 3 + (nivel * 1)
                )
            };
        }
    }
}