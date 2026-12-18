using Algorithms.Graphs;

namespace FloydWarshall.Tests;

public class FDTests
{
    private const long INF = Algorithms.Graphs.FloydWarshall.INF;

    [Fact]
    public void Calculate_SampleGraph_ReturnsShortestPathsBetweenAllPairs()
    {
        long[,] graph =
        {
            { 0,   2,   INF, INF },
            { 4,   0,   INF, 3   },
            { INF, 1,   0,   INF },
            { 2,   INF, 3,   0   }
        };

        long[,] expected =
        {
            { 0, 2, 8, 5 },
            { 4, 0, 6, 3 },
            { 5, 1, 0, 4 },
            { 2, 4, 3, 0 }
        };

        AssertMatrixEqual(expected, Algorithms.Graphs.FloydWarshall.Calculate(graph));
    }

    [Fact]
    public void Calculate_SingleVertex_ReturnsZero()
    {
        long[,] graph = { { 0 } };

        AssertMatrixEqual(new long[,] { { 0 } }, Algorithms.Graphs.FloydWarshall.Calculate(graph));
    }

    [Fact]
    public void Calculate_EmptyGraph_ReturnsEmptyMatrix()
    {
        var result = Algorithms.Graphs.FloydWarshall.Calculate(new long[0, 0]);

        Assert.Equal(0, result.GetLength(0));
        Assert.Equal(0, result.GetLength(1));
    }

    [Fact]
    public void Calculate_DisconnectedVertices_StayAtInfinity()
    {
        // Two separate components: {0, 1} and {2}.
        long[,] graph =
        {
            { 0,   1,   INF },
            { 1,   0,   INF },
            { INF, INF, 0   }
        };

        long[,] expected =
        {
            { 0,   1,   INF },
            { 1,   0,   INF },
            { INF, INF, 0   }
        };

        AssertMatrixEqual(expected, Algorithms.Graphs.FloydWarshall.Calculate(graph));
    }

    [Fact]
    public void Calculate_DirectedEdge_IsNotUsedInTheOppositeDirection()
    {
        long[,] graph =
        {
            { 0,   5 },
            { INF, 0 }
        };

        var result = Algorithms.Graphs.FloydWarshall.Calculate(graph);

        Assert.Equal(5, result[0, 1]);
        Assert.Equal(INF, result[1, 0]);
    }

    [Fact]
    public void Calculate_IndirectPathCheaperThanDirectEdge_UsesIndirectPath()
    {
        // Direct 0 -> 2 costs 10, but 0 -> 1 -> 2 costs 3.
        long[,] graph =
        {
            { 0,   1,   10  },
            { INF, 0,   2   },
            { INF, INF, 0   }
        };

        Assert.Equal(3, Algorithms.Graphs.FloydWarshall.Calculate(graph)[0, 2]);
    }

    [Fact]
    public void Calculate_NegativeEdgeWithoutNegativeCycle_ReturnsCorrectDistance()
    {
        // 0 -> 1 -> 2 costs 4 + (-2) = 2, cheaper than the direct edge of 5.
        long[,] graph =
        {
            { 0,   4,   5  },
            { INF, 0,   -2 },
            { INF, INF, 0  }
        };

        Assert.Equal(2, Algorithms.Graphs.FloydWarshall.Calculate(graph)[0, 2]);
    }

    [Fact]
    public void Calculate_NonZeroDiagonalInInput_DiagonalIsZero()
    {
        long[,] graph =
        {
            { 7, 1 },
            { 1, 9 }
        };

        var result = Algorithms.Graphs.FloydWarshall.Calculate(graph);

        Assert.Equal(0, result[0, 0]);
        Assert.Equal(0, result[1, 1]);
    }

    [Fact]
    public void Calculate_InfinityOnDiagonalInInput_DiagonalIsZero()
    {
        // The distance from a vertex to itself is always 0,
        // even if the input matrix marks the diagonal as "no edge".
        long[,] graph =
        {
            { INF, 1   },
            { 1,   INF }
        };

        var result = Algorithms.Graphs.FloydWarshall.Calculate(graph);

        Assert.Equal(0, result[0, 0]);
        Assert.Equal(0, result[1, 1]);
    }

    [Fact]
    public void Calculate_DoesNotModifyTheInputGraph()
    {
        long[,] graph =
        {
            { 0,   1,   10 },
            { INF, 0,   2  },
            { INF, INF, 0  }
        };
        var copy = (long[,])graph.Clone();

        Algorithms.Graphs.FloydWarshall.Calculate(graph);

        AssertMatrixEqual(copy, graph);
    }

    [Fact]
    public void Calculate_PathLongerThanLongMaxValue_ThrowsOverflowException()
    {
        // Both edges are real (not infinity), but their sum does not fit in a long.
        long[,] graph =
        {
            { 0,       INF - 1, INF },
            { INF,     0,       2   },
            { INF,     INF,     0   }
        };

        Assert.Throws<OverflowException>(() => Algorithms.Graphs.FloydWarshall.Calculate(graph));
    }

    [Fact]
    public void Calculate_NullGraph_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => Algorithms.Graphs.FloydWarshall.Calculate(null!));
    }

    [Fact]
    public void Calculate_NonSquareGraph_ThrowsArgumentException()
    {
        var graph = new long[2, 3];

        var ex = Assert.Throws<ArgumentException>(() => Algorithms.Graphs.FloydWarshall.Calculate(graph));
        Assert.Equal("graph", ex.ParamName);
    }

    [Fact(Skip = "Negative cycle detection is not implemented yet. Remove Skip once Calculate checks dist[i, i] < 0.")]
    public void Calculate_NegativeCycle_ThrowsInvalidOperationException()
    {
        // 0 -> 1 -> 0 costs 1 + (-3) = -2: a negative cycle.
        long[,] graph =
        {
            { 0,  1 },
            { -3, 0 }
        };

        Assert.Throws<InvalidOperationException>(() => Algorithms.Graphs.FloydWarshall.Calculate(graph));
    }

    private static void AssertMatrixEqual(long[,] expected, long[,] actual)
    {
        Assert.Equal(expected.GetLength(0), actual.GetLength(0));
        Assert.Equal(expected.GetLength(1), actual.GetLength(1));

        for (int i = 0; i < expected.GetLength(0); i++)
        {
            for (int j = 0; j < expected.GetLength(1); j++)
            {
                Assert.True(
                    expected[i, j] == actual[i, j],
                    $"Mismatch at [{i}, {j}]: expected {Format(expected[i, j])}, got {Format(actual[i, j])}.");
            }
        }
    }

    private static string Format(long value) => value == INF ? "inf" : value.ToString();
}
