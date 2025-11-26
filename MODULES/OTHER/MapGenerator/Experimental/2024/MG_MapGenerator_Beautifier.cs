using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = System.Random;

namespace MG_HexGameTBS.MapGeneratorEXPERIMENTAL
{
    public class MG_MapGenerator_Beautifier
    {
        static string _code;
        public static void FindAndModifyPatterns(string[,] map, string code)
        {
            _code = code;
            ModifyPattern(map, new string[,] {
                {code, code, code},
                {code, code, code},
                {code, code, code}
            });

            ModifyPattern(map, new string[,] {
                {code, code, code, code}
            });

            ModifyPattern(map, new string[,] {
                {code},
                {code},
                {code},
                {code}
            });
        }

        static void ModifyPattern(string[,] map, string[,] pattern)
        {
            int rows = map.GetLength(0);
            int cols = map.GetLength(1);

            double hillChance = 0.5;
            int minChanges = 2;
            int maxChanges = 6;

            Random random = new Random();

            for (int i = 0; i <= rows - pattern.GetLength(0); i++)
            {
                for (int j = 0; j <= cols - pattern.GetLength(1); j++)
                {
                    if (IsPatternMatch(map, i, j, pattern))
                    {
                        ModifyPattern(map, i, j, pattern, hillChance, random, minChanges, maxChanges);
                    }
                }
            }
        }

        static bool IsPatternMatch(string[,] map, int row, int col, string[,] pattern)
        {
            int patternRows = pattern.GetLength(0);
            int patternCols = pattern.GetLength(1);

            for (int i = 0; i < patternRows; i++)
            {
                for (int j = 0; j < patternCols; j++)
                {
                    if (map[row + i, col + j] != pattern[i, j])
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        static void ModifyPattern(string[,] map, int row, int col, string[,] pattern, double hillChance, Random random, int minChanges, int maxChanges)
        {
            int patternRows = pattern.GetLength(0);
            int patternCols = pattern.GetLength(1);

            int changes = random.Next(minChanges, maxChanges + 1);

            for (int k = 0; k < changes; k++)
            {
                int i = random.Next(patternRows);
                int j = random.Next(patternCols);

                if (_code != pattern[i, j])
                {
                    continue;
                }
                map[row + i, col + j] = "forest_field";
                /*
                if (pattern[i, j] == _code && random.NextDouble() < hillChance)
                {
                    map[row + i, col + j] = "forest_field";
                }
                else
                {
                    map[row + i, col + j] = "forest_field";
                }
                */
            }
        }

    }
}