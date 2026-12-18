namespace Algorithms.Graphs;


//FloydWarshall implementation
public static class FloydWarshall
{
    //Define infinity as a value larger than any possible path distance.
    public const long INF = long.MaxValue;

    public static long[,] Calculate(long[,] graph)
    {
        ArgumentNullException.ThrowIfNull(graph);
        if (graph.GetLength(0) != graph.GetLength(1))
            throw new ArgumentException("The adjacency matrix must be square.", nameof(graph));

        int v = graph.GetLength(0);

        //Initialize a 2D array distance_matrix matching the dimensions of the input graph.
        long[,] dist = new long[v, v];

        for (int i = 0; i < v; i++)
        {
            for (int j = 0; j < v; j++)
            {
                dist[i, j] = (i == j) ? 0 : graph[i, j];
            }
        }

        for (int k = 0; k < v; k++)
        {
            for (int j = 0; j < v; j++)
            {
                for (int i = 0; i < v; i++)
                {
                    if (dist[i, k] < INF && dist[k, j] < INF)
                    {
                        // checked throws OverflowException when necessary
                        long viaK = checked(dist[i, k] + dist[k, j]); 
                        if (viaK < dist[i, j])
                            dist[i, j] = viaK;
                    }
                }
            }
        }

        return dist;
    }

}
