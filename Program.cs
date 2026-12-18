using Algorithms.Graphs;

const long INF = FloydWarshall.INF;

long[,] graph =
{
    { 0,   2,   INF, INF },
    { 4,   0,   INF, 3   },
    { INF, 1,   0,   INF },
    { 2,   INF, 3,   0   }
};

var result = FloydWarshall.Calculate(graph);

for (int i = 0; i < result.GetLength(0); i++)
{
    var row = new string[result.GetLength(1)];
    for (int j = 0; j < row.Length; j++)
        row[j] = result[i, j] == FloydWarshall.INF ? "inf" : result[i, j].ToString();

    Console.WriteLine($"[{string.Join(", ", row)}]");
}
