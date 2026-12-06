using System;
using System.Collections.Generic;
using System.Linq;

namespace AdventOfCode.Days.Common;

public class Graph<TNode>
{
    public Dictionary<TNode, List<(TNode node, int weight)>> Nodes { get; }

    public Graph()
    {
        Nodes = new Dictionary<TNode, List<(TNode node, int weight)>>();
    }

    public Graph(int vertices)
    {
        Nodes = new Dictionary<TNode, List<(TNode node, int weight)>>(vertices);
    }

    public void AddEdge(TNode src, TNode dst, int weight = 1)
    {
        if (!Nodes.TryGetValue(src, out var list))
        {
            list = [];
            Nodes[src] = list;
        }

        list.Add((dst, weight));

        if (!Nodes.ContainsKey(dst))
        {
            Nodes[dst] = [];
        }
    }

    public int DijkstraShortestPath(TNode src, TNode dst)
    {
        if (!Nodes.ContainsKey(src))
            Nodes[src] = [];

        if (!Nodes.ContainsKey(dst))
            Nodes[dst] = [];

        var dist = new Dictionary<TNode, int>(Nodes.Comparer);
        var settled = new HashSet<TNode>(Nodes.Comparer);
        var pq = new PriorityQueue<TNode, int>();

        foreach (var node in Nodes.Keys)
            dist[node] = int.MaxValue;

        dist[src] = 0;
        pq.Enqueue(src, 0);

        while (pq.Count > 0)
        {
            var u = pq.Dequeue();
            if (!settled.Add(u))
                continue;

            if (EqualityComparer<TNode>.Default.Equals(u, dst))
                return dist[u];

            var neighbors = Nodes[u];
            foreach (var (neighbor, weight) in neighbors)
            {
                if (settled.Contains(neighbor))
                    continue;

                var newDistance = dist[u] + weight;
                if (newDistance >= dist[neighbor])
                {
                    continue;
                }

                dist[neighbor] = newDistance;
                pq.Enqueue(neighbor, newDistance);
            }
        }

        return dist[dst];
    }

    public List<TNode> GetShortestPath(TNode src, TNode dst)
    {
        if (!Nodes.ContainsKey(src) || !Nodes.ContainsKey(dst))
            return [];

        var dist = new Dictionary<TNode, int>(Nodes.Comparer);
        var prev = new Dictionary<TNode, TNode>(Nodes.Comparer);
        var settled = new HashSet<TNode>(Nodes.Comparer);
        var pq = new PriorityQueue<TNode, int>();

        dist[src] = 0;
        pq.Enqueue(src, 0);

        while (pq.Count > 0)
        {
            var u = pq.Dequeue();
            if (!settled.Add(u))
                continue;

            if (Nodes.Comparer.Equals(u, dst))
                break;

            foreach (var (neighbor, weight) in Nodes[u])
            {
                if (settled.Contains(neighbor))
                    continue;

                var newDistance = dist[u] + weight;
                if (dist.TryGetValue(neighbor, out var oldDistance) && newDistance >= oldDistance)
                    continue;

                dist[neighbor] = newDistance;
                prev[neighbor] = u;
                pq.Enqueue(neighbor, newDistance);
            }
        }

        if (!settled.Contains(dst))
            return [];

        var path = new List<TNode>();
        for (var node = dst; ; node = prev[node])
        {
            path.Add(node);
            if (Nodes.Comparer.Equals(node, src))
                break;
        }

        path.Reverse();
        return path;
    }

    /// <summary>
    /// Works only in DAG graphs
    /// </summary>
    public long CountAllPaths(TNode src, TNode dst, TNode[]? through = null)
    {
        if (!Nodes.ContainsKey(src) || !Nodes.ContainsKey(dst))
            return 0;

        through ??= [];
        through = through.Distinct().ToArray();

        var comparer = Nodes.Comparer;

        var reachableFromSrc = new HashSet<TNode>(Nodes.Comparer);
        {
            var stack = new Stack<TNode>();
            stack.Push(src);
            reachableFromSrc.Add(src);
            while (stack.Count > 0)
            {
                var n = stack.Pop();
                if (!Nodes.TryGetValue(n, out var neighbors))
                    continue;
                foreach (var (nb, _) in neighbors)
                {
                    if (reachableFromSrc.Add(nb))
                        stack.Push(nb);
                }
            }
        }

        var reverse = new Dictionary<TNode, List<TNode>>(Nodes.Comparer);
        foreach (var node in Nodes.Keys)
            reverse[node] = [];
        foreach (var (node, neighbors) in Nodes)
        {
            foreach (var (nb, _) in neighbors)
            {
                if (!reverse.TryGetValue(nb, out var list))
                {
                    list = [];
                    reverse[nb] = list;
                }
                list.Add(node);
            }
        }

        var canReachDst = new HashSet<TNode>(Nodes.Comparer);
        {
            var stack = new Stack<TNode>();
            stack.Push(dst);
            canReachDst.Add(dst);
            while (stack.Count > 0)
            {
                var n = stack.Pop();
                if (!reverse.TryGetValue(n, out var preds))
                    continue;
                foreach (var p in preds.Where(p => canReachDst.Add(p)))
                {
                    stack.Push(p);
                }
            }
        }

        if (!reachableFromSrc.Contains(dst))
            return 0;

        if (through.Any(t => !reachableFromSrc.Contains(t) || !canReachDst.Contains(t)))
        {
            return 0;
        }

        var relevant = new HashSet<TNode>(Nodes.Comparer);
        foreach (var n in reachableFromSrc.Where(n => canReachDst.Contains(n)))
        {
            relevant.Add(n);
        }

        var onStack = new HashSet<TNode>(Nodes.Comparer);
        var seen = new HashSet<TNode>(Nodes.Comparer);

        if (HasCycle(src))
            throw new InvalidOperationException(
                "CountAllPaths with through-nodes requires the src→dst subgraph to be acyclic."
            );

        var indexByThrough = new Dictionary<TNode, int>(Nodes.Comparer);
        for (var i = 0; i < through.Length; i++)
            indexByThrough[through[i]] = i;

        var fullMask = (through.Length == 0 ? 0 : (1 << through.Length) - 1);
        var memo = new Dictionary<(TNode node, int mask), long>();

        return Dfs(src, 0);

        bool HasCycle(TNode node)
        {
            if (!relevant.Contains(node))
                return false;
            if (onStack.Contains(node))
                return true;
            if (!seen.Add(node))
                return false;
            onStack.Add(node);
            if (Nodes.TryGetValue(node, out var neighbors))
            {
                foreach (var (nb, _) in neighbors)
                {
                    if (HasCycle(nb))
                        return true;
                }
            }
            onStack.Remove(node);
            return false;
        }

        long Dfs(TNode node, int mask)
        {
            if (!relevant.Contains(node))
                return 0;

            if (indexByThrough.TryGetValue(node, out var idx))
                mask |= 1 << idx;

            if (comparer.Equals(node, dst))
                return mask == fullMask ? 1 : 0;

            var key = (node, mask);
            if (memo.TryGetValue(key, out var cached))
                return cached;

            long total = 0;
            if (Nodes.TryGetValue(node, out var neighbors))
            {
                foreach (var (nb, _) in neighbors)
                {
                    total += Dfs(nb, mask);
                }
            }

            memo[key] = total;
            return total;
        }
    }
}
