// Реализация подготовлена с ChatGPT (https://chatgpt.com/).
using System.Collections;

namespace LogHub.Graphs;

public sealed record Node(string Name)
{
    public override string ToString() => Name;
}

public sealed class DependencyGraph
{
    private readonly Dictionary<Node, List<Node>> dependencies = new();

    public void AddNode(Node node) => dependencies.TryAdd(node, new List<Node>());

    public void AddDependency(Node service, Node dependency)
    {
        AddNode(service);
        AddNode(dependency);
        var directDependencies = dependencies[service];
        if (!directDependencies.Contains(dependency))
            directDependencies.Add(dependency);
    }

    public IEnumerable<Node> DepthFirst(Node root) => Traverse(root, depthFirst: true);

    public IEnumerable<Node> BreadthFirst(Node root) => Traverse(root, depthFirst: false);

    public IEnumerable<Node> DepthFirstManual(Node root) => new ManualTraversal(this, root, depthFirst: true);

    public IEnumerable<Node> BreadthFirstManual(Node root) => new ManualTraversal(this, root, depthFirst: false);

    private IEnumerable<Node> Traverse(Node root, bool depthFirst)
    {
        var traversal = new Traversal(this, root, depthFirst);
        while (traversal.Next() is { } node)
            yield return node;
    }

    public IReadOnlyList<Node> FindCycle()
    {
        var visited = new HashSet<Node>();
        var active = new HashSet<Node>();
        var path = new Stack<(Node Node, int NextDependency)>();

        foreach (var root in dependencies.Keys)
        {
            if (!visited.Add(root))
                continue;

            active.Add(root);
            path.Push((root, 0));

            while (path.TryPop(out var frame))
            {
                var directDependencies = dependencies[frame.Node];
                if (frame.NextDependency == directDependencies.Count)
                {
                    active.Remove(frame.Node);
                    continue;
                }

                var next = directDependencies[frame.NextDependency];
                path.Push((frame.Node, frame.NextDependency + 1));

                if (active.Contains(next))
                {
                    return path.Reverse().Select(frameOnPath => frameOnPath.Node)
                        .SkipWhile(node => node != next).Append(next).ToArray();
                }

                if (visited.Add(next))
                {
                    active.Add(next);
                    path.Push((next, 0));
                }
            }
        }

        return Array.Empty<Node>();
    }

    private sealed class Traversal
    {
        private readonly DependencyGraph graph;
        private readonly bool depthFirst;
        private readonly LinkedList<Node> pending = new();
        private readonly HashSet<Node> visited = new();

        public Traversal(DependencyGraph graph, Node root, bool depthFirst)
        {
            this.graph = graph;
            this.depthFirst = depthFirst;
            if (graph.dependencies.ContainsKey(root))
                pending.AddFirst(root);
        }

        public Node? Next()
        {
            while (pending.First is { } first)
            {
                var node = first.Value;
                pending.RemoveFirst();
                if (!visited.Add(node))
                    continue;

                var directDependencies = graph.dependencies[node];
                if (depthFirst)
                {
                    for (int i = directDependencies.Count - 1; i >= 0; i--)
                        pending.AddFirst(directDependencies[i]);
                }
                else
                {
                    foreach (var dependency in directDependencies)
                        pending.AddLast(dependency);
                }

                return node;
            }

            return null;
        }
    }

    private sealed class ManualTraversal(DependencyGraph graph, Node root, bool depthFirst) : IEnumerable<Node>
    {
        public IEnumerator<Node> GetEnumerator() => new TraversalEnumerator(graph, root, depthFirst);

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }

    private sealed class TraversalEnumerator(DependencyGraph graph, Node root, bool depthFirst) : IEnumerator<Node>
    {
        private Traversal? traversal = new(graph, root, depthFirst);
        private Node? current;

        public Node Current => current ?? throw new InvalidOperationException("Итератор не стоит на вершине.");

        object IEnumerator.Current => Current;

        public bool MoveNext()
        {
            current = traversal?.Next();
            return current is not null;
        }

        public void Reset()
        {
            ObjectDisposedException.ThrowIf(traversal is null, this);
            traversal = new Traversal(graph, root, depthFirst);
            current = null;
        }

        public void Dispose()
        {
            traversal = null;
            current = null;
        }
    }
}
