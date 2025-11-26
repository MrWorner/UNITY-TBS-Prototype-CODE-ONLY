using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityRandom = UnityEngine.Random;

namespace NW_GlobalMap.MG_HexGameTBS
{
    using System;

        /**
        Условные обозначения:
        M - Mountains
        H - Hills
        F - Flat
        **/

    class Patterns_Mountains
    {
        static void Main()
        {
            char[,] map = {
            {'M', 'M', 'M', 'M', 'M', 'M', 'M', 'M', 'M', 'M'},
            {'M', 'M', 'M', 'M', 'M', 'M', 'M', 'M', 'M', 'M'},
            {'M', 'M', 'M', 'M', 'M', 'M', 'M', 'M', 'M', 'M'},
            {'M', 'M', 'M', 'M', 'M', 'M', 'M', 'M', 'M', 'M'},
            {'M', 'M', 'M', 'M', 'M', 'M', 'M', 'M', 'M', 'M'},
            {'M', 'M', 'M', 'M', 'M', 'M', 'M', 'M', 'M', 'M'},
            {'M', 'M', 'M', 'M', 'M', 'M', 'M', 'M', 'M', 'M'},
            {'M', 'M', 'M', 'M', 'M', 'M', 'M', 'M', 'M', 'M'},
            {'M', 'M', 'M', 'M', 'M', 'M', 'M', 'M', 'M', 'M'},
            {'M', 'M', 'M', 'M', 'M', 'M', 'M', 'M', 'M', 'M'},
        };

            Console.WriteLine("Original Map:");
            PrintMap(map);

            FindAndModifyPatterns(map);

            Console.WriteLine("Modified Map:");
            PrintMap(map);
        }

        static void FindAndModifyPatterns(char[,] map)
        {
            ModifyPattern(map, new char[,] {
            {'M', 'M', 'M'},
            {'M', 'M', 'M'},
            {'M', 'M', 'M'}
        });

            ModifyPattern(map, new char[,] {
            {'M', 'M', 'M', 'M'}
        });

            ModifyPattern(map, new char[,] {
            {'M'},
            {'M'},
            {'M'},
            {'M'}
        });
        }

        static void ModifyPattern(char[,] map, char[,] pattern)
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

        static bool IsPatternMatch(char[,] map, int row, int col, char[,] pattern)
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

        static void ModifyPattern(char[,] map, int row, int col, char[,] pattern, double hillChance, Random random, int minChanges, int maxChanges)
        {
            int patternRows = pattern.GetLength(0);
            int patternCols = pattern.GetLength(1);

            int changes = random.Next(minChanges, maxChanges + 1);

            for (int k = 0; k < changes; k++)
            {
                int i = random.Next(patternRows);
                int j = random.Next(patternCols);

                if (pattern[i, j] == 'M' && random.NextDouble() < hillChance)
                {
                    map[row + i, col + j] = 'H';
                }
                else
                {
                    map[row + i, col + j] = 'F';
                }
            }
        }

        static void PrintMap(char[,] map)
        {
            int rows = map.GetLength(0);
            int cols = map.GetLength(1);

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    Console.Write(map[i, j] + " ");
                }
                Console.WriteLine();
            }

            Console.WriteLine();
        }
    }
}