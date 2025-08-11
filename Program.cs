using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LABORATORY_ACTIVITY18
{
    internal class Program
    {
        class SeatingPlan
        {
            private int Rows, Cols;
            private string[,] Grid;
            private List<string> Names;
            private Dictionary<string, List<string>> MustSitWith;
            private Dictionary<string, List<string>> MustSeparate;

            public SeatingPlan(int rows, int cols, List<string> names,
                Dictionary<string, List<string>> mustSitWith,
                Dictionary<string, List<string>> mustSeparate)
            {
                Rows = rows;
                Cols = cols;
                Grid = new string[rows, cols];
                Names = names;
                MustSitWith = mustSitWith;
                MustSeparate = mustSeparate;
            }

            public bool AssignSeats()
            {
                return Backtrack(0, new bool[Names.Count]);
            }

            private bool Backtrack(int index, bool[] used)
            {
                if (index == Names.Count)
                {
                    return ValidateAllConstraints();
                }

                for (int r = 0; r < Rows; r++)
                {
                    for (int c = 0; c < Cols; c++)
                    {
                        if (Grid[r, c] == null)
                        {
                            Grid[r, c] = Names[index];
                            used[index] = true;

                            if (Backtrack(index + 1, used))
                                return true;

                            Grid[r, c] = null;
                            used[index] = false;
                        }
                    }
                }
                return false;
            }

            private bool ValidateAllConstraints()
            {

                foreach (var kvp in MustSitWith)
                {
                    string person = kvp.Key;
                    foreach (var friend in kvp.Value)
                    {
                        if (!AreAdjacent(person, friend))
                            return false;
                    }
                }

                foreach (var kvp in MustSeparate)
                {
                    string person = kvp.Key;
                    foreach (var enemy in kvp.Value)
                    {
                        if (AreAdjacent(person, enemy))
                            return false;
                    }
                }

                return true;
            }

            private bool AreAdjacent(string p1, string p2)
            {
                (int r1, int c1) = FindPosition(p1);
                (int r2, int c2) = FindPosition(p2);

                if (r1 == -1 || r2 == -1) return false;

                int dr = Math.Abs(r1 - r2);
                int dc = Math.Abs(c1 - c2);

                return (dr == 1 && dc == 0) || (dr == 0 && dc == 1);
            }

            private (int, int) FindPosition(string person)
            {
                for (int r = 0; r < Rows; r++)
                    for (int c = 0; c < Cols; c++)
                        if (Grid[r, c] == person)
                            return (r, c);
                return (-1, -1);
            }

            public void PrintGrid()
            {
                Console.WriteLine("\nSeating Plan:");
                for (int r = 0; r < Rows; r++)
                {
                    for (int c = 0; c < Cols; c++)
                    {
                        string val = Grid[r, c] ?? "Empty";
                        Console.Write($"{val.PadRight(10)} ");
                    }
                    Console.WriteLine();
                }
            }
        }

            static void Main(string[] args)
            {
                Console.WriteLine(" Seating Chart Validator ");

                Console.Write("Enter number of rows: ");
                int rows = int.Parse(Console.ReadLine());

                Console.Write("Enter number of columns: ");
                int cols = int.Parse(Console.ReadLine());

                Console.Write("Enter number of people: ");
                int n = int.Parse(Console.ReadLine());

                List<string> names = new List<string>();
                Console.WriteLine("Enter names:");
                for (int i = 0; i < n; i++)
                {
                    names.Add(Console.ReadLine().Trim());
                }

                Console.Write("Enter number of must-sit-with pairs: ");
                int m = int.Parse(Console.ReadLine());
                var mustSitWith = new Dictionary<string, List<string>>();
                for (int i = 0; i < m; i++)
                {
                    Console.WriteLine($"Pair #{i + 1} (format: Name1 Name2):");
                    string[] parts = Console.ReadLine().Split(' ');
                    if (!mustSitWith.ContainsKey(parts[0]))
                        mustSitWith[parts[0]] = new List<string>();
                    mustSitWith[parts[0]].Add(parts[1]);
                    if (!mustSitWith.ContainsKey(parts[1]))
                        mustSitWith[parts[1]] = new List<string>();
                    mustSitWith[parts[1]].Add(parts[0]);
                }

                Console.Write("Enter number of must-separate pairs: ");
                int s = int.Parse(Console.ReadLine());
                var mustSeparate = new Dictionary<string, List<string>>();
                for (int i = 0; i < s; i++)
                {
                    Console.WriteLine($"Pair #{i + 1} (format: Name1 Name2):");
                    string[] parts = Console.ReadLine().Split(' ');
                    if (!mustSeparate.ContainsKey(parts[0]))
                        mustSeparate[parts[0]] = new List<string>();
                    mustSeparate[parts[0]].Add(parts[1]);
                    if (!mustSeparate.ContainsKey(parts[1]))
                        mustSeparate[parts[1]] = new List<string>();
                    mustSeparate[parts[1]].Add(parts[0]);
                }

                SeatingPlan plan = new SeatingPlan(rows, cols, names, mustSitWith, mustSeparate);

                if (plan.AssignSeats())
                {
                    plan.PrintGrid();
                }
                else
                {
                    Console.WriteLine("No valid seating plan found satisfying all constraints.");
                }
            }
        
    }
}
