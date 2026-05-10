using System.Collections.Generic;
using UnityEngine;

public class PathFinding
{
    public class Node
    {
        public int x, y;
        public int gCost, hCost;
        public Node parent;

        public int FCost => gCost + hCost;

        public Node(int x, int y)
        {
            this.x = x;
            this.y = y;
        }

        public override bool Equals(object obj)
        {
            if (obj is Node node)
                return x == node.x && y == node.y;
            return false;
        }

        public override int GetHashCode()
        {
            return x * 1000 + y;
        }
    }

    public List<Vector2Int> FindPath(int[][] grid, Vector2Int startPos, Vector2Int targetPos, WorldManager worldManager)
    {
        int size = grid.Length;
        Node[,] nodes = new Node[size, size];

        for (int x = 0; x < size; x++)
        {
            for (int y = 0; y < size; y++)
            {
                nodes[x, y] = new Node(x, y);
            }
        }

        List<Node> openList = new List<Node>();
        HashSet<Node> closedSet = new HashSet<Node>();

        Node startNode = nodes[startPos.x, startPos.y];
        Node targetNode = nodes[targetPos.x, targetPos.y];

        openList.Add(startNode);

        while (openList.Count > 0)
        {
            Node currentNode = openList[0];

            foreach (var node in openList)
            {
                if (node.FCost < currentNode.FCost || (node.FCost == currentNode.FCost && node.hCost < currentNode.hCost))
                {
                    currentNode = node;
                }
            }

            openList.Remove(currentNode);
            closedSet.Add(currentNode);

            if (currentNode == targetNode)
            {
                return RetracePath(startNode, targetNode);
            }

            foreach (Node neighbor in GetNeighbors(currentNode, nodes, grid, worldManager))
            {
                if (closedSet.Contains(neighbor)) continue;

                int tentativeGCost = currentNode.gCost + 1;
                if (tentativeGCost < neighbor.gCost || !openList.Contains(neighbor))
                {
                    neighbor.gCost = tentativeGCost;
                    neighbor.hCost = GetDistance(neighbor, targetNode);
                    neighbor.parent = currentNode;

                    if (!openList.Contains(neighbor))
                        openList.Add(neighbor);
                }
            }
        }

        return null; // Aucun chemin trouvé
    }

    List<Node> GetNeighbors(Node node, Node[,] nodes, int[][] grid, WorldManager worldManager)
    {
        List<Node> neighbors = new List<Node>();
        int size = grid.Length;
        int[,] directions = new int[,] { { 0, 1 }, { 1, 0 }, { 0, -1 }, { -1, 0 } };

        for (int i = 0; i < 4; i++)
        {
            int newX = node.x + directions[i, 0];
            int newY = node.y + directions[i, 1];

            if (newX >= 0 && newX < size && newY >= 0 && newY < size)
            {
                if (worldManager != null && worldManager.EntityOnPosition(new Vector2Int(newX, newY)) != null) continue;

                if (grid[newX][newY] == 0) // Inaccessible
                {
                    neighbors.Add(nodes[newX, newY]);
                }
            }
        }

        return neighbors;
    }

    int GetDistance(Node a, Node b)
    {
        return Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y); // Manhattan distance
    }

    List<Vector2Int> RetracePath(Node startNode, Node endNode)
    {
        List<Vector2Int> path = new List<Vector2Int>();
        Node currentNode = endNode;

        while (currentNode != startNode)
        {
            path.Add(new Vector2Int(currentNode.x, currentNode.y));
            currentNode = currentNode.parent;
        }

        path.Reverse();
        return path;
    }
}
