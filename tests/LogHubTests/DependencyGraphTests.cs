// Реализация подготовлена с ChatGPT (https://chatgpt.com/).
using LogHub.Graphs;

namespace LogHubTests;

public sealed class DependencyGraphTests
{
    private static readonly Node A = new("A");
    private static readonly Node B = new("B");
    private static readonly Node C = new("C");
    private static readonly Node D = new("D");
    private static readonly Node E = new("E");
    private static readonly Node F = new("F");

    [Fact]
    public void DepthFirstVisitsTheChildBeforeTheSibling()
    {
        var graph = Diamond();
        Assert.Equal(new[] { A, B, D, C, E }, graph.DepthFirst(A));
    }

    [Fact]
    public void BreadthFirstVisitsAllSiblingsBeforeTheirChildren()
    {
        var graph = Diamond();
        Assert.Equal(new[] { A, B, C, D, E }, graph.BreadthFirst(A));
    }

    [Fact]
    public void NestedForeachEnumeratesIndependently()
    {
        var graph = Diamond();
        var pairs = new List<string>();

        foreach (var service in graph.DepthFirst(A))
        {
            foreach (var dependency in graph.BreadthFirst(service))
                pairs.Add($"{service}-{dependency}");
        }

        Assert.Equal(new[] { "A-A", "A-B", "A-C", "A-D", "A-E", "B-B", "B-D", "D-D", "C-C", "C-D", "C-E", "E-E" }, pairs);
    }

    [Fact]
    public void ManualIteratorsFromTheSameEnumerableMaintainSeparatePositions()
    {
        var traversal = Diamond().DepthFirstManual(A);
        using var first = traversal.GetEnumerator();
        using var second = traversal.GetEnumerator();

        Assert.True(first.MoveNext());
        Assert.True(first.MoveNext());
        Assert.True(second.MoveNext());

        Assert.Equal(B, first.Current);
        Assert.Equal(A, second.Current);
    }

    [Fact]
    public void AllTraversalsTerminateOnACycle()
    {
        var graph = Diamond();
        graph.AddDependency(D, A);

        Assert.Equal(new[] { A, B, D, C, E }, graph.DepthFirst(A).Take(6));
        Assert.Equal(new[] { A, B, C, D, E }, graph.BreadthFirst(A).Take(6));
        Assert.Equal(new[] { A, B, D, C, E }, graph.DepthFirstManual(A).Take(6));
        Assert.Equal(new[] { A, B, C, D, E }, graph.BreadthFirstManual(A).Take(6));
    }

    [Fact]
    public void FindCycleReturnsAClosedPathWithoutTheLeadIn()
    {
        var graph = Diamond();
        graph.AddDependency(D, B);

        Assert.Equal(new[] { B, D, B }, graph.FindCycle());
    }

    [Fact]
    public void SharedDependenciesDoNotCountAsCycles()
    {
        Assert.Empty(Diamond().FindCycle());
    }

    [Fact]
    public void FindCycleSearchesDisconnectedComponents()
    {
        var graph = Diamond();
        graph.AddDependency(F, F);

        Assert.Equal(new[] { F, F }, graph.FindCycle());
    }

    [Fact]
    public void EmptyGraphHasNoTraversalOrCycle()
    {
        var graph = new DependencyGraph();

        Assert.Empty(graph.DepthFirst(A));
        Assert.Empty(graph.BreadthFirst(A));
        Assert.Empty(graph.DepthFirstManual(A));
        Assert.Empty(graph.BreadthFirstManual(A));
        Assert.Empty(graph.FindCycle());
    }

    [Fact]
    public void SingleNodeIsReturnedOnceByAllTraversals()
    {
        var graph = new DependencyGraph();
        graph.AddNode(A);

        Assert.Equal(A, Assert.Single(graph.DepthFirst(A)));
        Assert.Equal(A, Assert.Single(graph.BreadthFirst(A)));
        Assert.Equal(A, Assert.Single(graph.DepthFirstManual(A)));
        Assert.Equal(A, Assert.Single(graph.BreadthFirstManual(A)));
    }

    [Fact]
    public void BothIteratorImplementationsProduceTheSameSequences()
    {
        var graph = Diamond();

        Assert.Equal(graph.DepthFirst(A), graph.DepthFirstManual(A));
        Assert.Equal(graph.BreadthFirst(A), graph.BreadthFirstManual(A));
    }

    [Fact]
    public void ManualEnumeratorResetRestartsAndCurrentRequiresAPosition()
    {
        using var enumerator = Diamond().BreadthFirstManual(A).GetEnumerator();
        Assert.Throws<InvalidOperationException>(() => enumerator.Current);

        Assert.True(enumerator.MoveNext());
        Assert.True(enumerator.MoveNext());
        enumerator.Reset();
        Assert.Throws<InvalidOperationException>(() => enumerator.Current);
        Assert.True(enumerator.MoveNext());
        Assert.Equal(A, enumerator.Current);

        while (enumerator.MoveNext()) { }
        Assert.Throws<InvalidOperationException>(() => enumerator.Current);
    }

    private static DependencyGraph Diamond()
    {
        var graph = new DependencyGraph();
        graph.AddDependency(A, B);
        graph.AddDependency(A, C);
        graph.AddDependency(B, D);
        graph.AddDependency(C, D);
        graph.AddDependency(C, E);
        return graph;
    }
}
