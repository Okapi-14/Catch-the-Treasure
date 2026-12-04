namespace CatchTheTreasure
{
    /// <summary>
    /// Définition d'un niveau : même principe que le map.txt de la version SFML.
    /// Légende :
    ///   #  mur (coque du navire)      .  pont (sol)
    ///   S  départ du pirate           E  sortie (passerelle)
    ///   K  clé (ouvre les portes D)   D  porte fermée
    ///   T  trésor                     P  potion de vitesse
    ///   C  garde qui te poursuit      H  garde qui patrouille à l'horizontale
    ///   V  garde qui patrouille à la verticale
    /// Toutes les lignes d'un niveau doivent avoir la même longueur.
    /// </summary>
    public struct LevelDef
    {
        public string Name;
        public float Time;
        public string[] Rows;
    }

    public static class Levels
    {
        public static readonly LevelDef[] All =
        {
            new LevelDef
            {
                Name = "Le pont supérieur",
                Time = 45f,
                Rows = new[]
                {
                    "###########",
                    "#S..#....T#",
                    "#...#.....#",
                    "#...#..#..#",
                    "#......#..#",
                    "#####..#..#",
                    "#K.....H..#",
                    "#......#..#",
                    "###.#######",
                    "#.........#",
                    "#....P....#",
                    "####D######",
                    "#....E....#",
                    "###########",
                }
            },
            new LevelDef
            {
                Name = "La cale",
                Time = 50f,
                Rows = new[]
                {
                    "###########",
                    "#T...#...S#",
                    "#....#....#",
                    "#..C.#....#",
                    "#.........#",
                    "###.###.###",
                    "#.........#",
                    "#.H.......#",
                    "#.........#",
                    "#####.#####",
                    "#K..#.#..P#",
                    "#...#.#...#",
                    "#.........#",
                    "#######D###",
                    "#...H.....#",
                    "#.......E.#",
                    "###########",
                }
            },
            new LevelDef
            {
                Name = "La cabine du capitaine",
                Time = 60f,
                Rows = new[]
                {
                    "###########",
                    "#S.......K#",
                    "#.###.###.#",
                    "#.#.....#.#",
                    "#.#..C..#.#",
                    "#.#.....#.#",
                    "#.###.###.#",
                    "#....H....#",
                    "#.#######.#",
                    "#.........#",
                    "###.#.#.###",
                    "#P..#T#..C#",
                    "#...#.#...#",
                    "#.........#",
                    "#####D#####",
                    "#....V....#",
                    "#.........#",
                    "#....E....#",
                    "###########",
                }
            },
        };
    }
}
