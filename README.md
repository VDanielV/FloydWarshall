# Floyd–Warshall in C#

A small, tested C# implementation of the **Floyd–Warshall algorithm**, which finds the shortest path distances between **every pair of vertices** in a weighted, directed graph.

## Features

- All-pairs shortest distances from an adjacency matrix (`long[,]`)
- Supports **negative edge weights** (as long as there is no negative cycle)
- Safe handling of "no edge" values: infinity is never added, so it can't overflow
- Throws `OverflowException` if a real path is longer than `long.MaxValue`, instead of returning a wrong result
- Validates its input (`null` or non-square matrices are rejected)
- Does not modify the input graph
- Covered by unit tests (xUnit)

## Complexity

| | |
|---|---|
| Time | O(V³) |
| Memory | O(V²) |

V is the number of vertices.

## Getting started

Requirements: the [.NET 10 SDK](https://dotnet.microsoft.com/download), or the .NET 9 SDK 9.0.200 or later. A recent SDK is needed for the `.slnx` solution format; the projects themselves target .NET 8.

```bash
git clone https://github.com/<your-username>/FloydWarshall.git
cd FloydWarshall

dotnet run --project samples/FloydWarshall.Sample   # run the example
dotnet test                                          # run the unit tests
```

You can also open `FloydWarshall.slnx` in a recent version of Visual Studio or JetBrains Rider.

## Usage

```csharp
using Algorithms.Graphs;

const long INF = FloydWarshall.INF;

long[,] graph =
{
    { 0,   2,   INF, INF },
    { 4,   0,   INF, 3   },
    { INF, 1,   0,   INF },
    { 2,   INF, 3,   0   }
};

long[,] dist = FloydWarshall.Calculate(graph);
// dist[i, j] is the shortest distance from vertex i to vertex j.
```

Output of the sample app for this graph:

```
[0, 2, 8, 5]
[4, 0, 6, 3]
[5, 1, 0, 4]
[2, 4, 3, 0]
```

For example, there is no direct edge from 0 to 2, but the path 0 → 1 → 3 → 2 costs 2 + 3 + 3 = 8.

### Input rules

- The graph is a **square** adjacency matrix: `graph[i, j]` is the weight of the edge **from** `i` **to** `j`.
- Use `FloydWarshall.INF` when there is no edge between two vertices.
- The diagonal is ignored: the distance from a vertex to itself is always `0`.
- In the result, `FloydWarshall.INF` means that `j` can't be reached from `i`.

### Exceptions

| Exception | When |
|---|---|
| `ArgumentNullException` | `graph` is `null` |
| `ArgumentException` | `graph` is not square |
| `OverflowException` | the length of a real path exceeds `long.MaxValue` |

### Limitations

- **Negative cycles are not detected yet.** If the graph contains a cycle whose total weight is negative, shortest distances are not defined and the result is not meaningful.
- The algorithm returns distances only, not the paths themselves.

## How it works

The algorithm builds the answer step by step. In step `k`, it allows vertex `k` to be used as an intermediate stop and checks, for every pair `(i, j)`, whether going through `k` is cheaper than the best path found so far:

```
dist[i, j] = min(dist[i, j], dist[i, k] + dist[k, j])
```

After all V vertices have been tried as intermediate stops, `dist` contains the shortest distance between every pair.

## Project structure

```
FloydWarshall/
├── src/
│   └── FloydWarshall/            # Class library with the algorithm
├── samples/
│   └── FloydWarshall.Sample/     # Console app that runs the example above
├── tests/
│   └── FloydWarshall.Tests/      # xUnit tests
├── Directory.Build.props         # Settings shared by all projects (target framework, nullable)
├── FloydWarshall.slnx
├── LICENSE
└── README.md
```

## License

This project is licensed under the [MIT License](LICENSE).
