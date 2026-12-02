namespace Dbarone.Net.Parquet.Common;

/// <summary>
/// A generic tree node class.
/// </summary>
/// <typeparam name="T">The node type.</typeparam>
public class Node<T> : INode<T>
{
  public T Value { get; }
  public List<INode<T>> Children { get; } = new();
  public INode<T>? Parent { get; set; }

  /// <summary>
  /// Creates a new node.
  /// </summary>
  /// <param name="value">The node value.</param>
  public Node(T value)
  {
    Value = value;
  }

  /// <summary>
  /// Implicit operator from type T.
  /// </summary>
  /// <param name="value">The node value.</param>
  public static implicit operator Node<T>(T value) => new Node<T>(value);

  /// <summary>
  /// Returns true if the current node is the root node of a tree.
  /// </summary>
  /// <returns>Returns true if the node is a root node.</returns>
  public bool IsRoot => this.Parent is null;

  /// <summary>
  /// Returns true if the current node is an ancestor of the provided node.
  /// </summary>
  /// <param name="node">The descendant node.</param>
  /// <returns>Returns true if the current node is an ancestor of the specified node.</returns>
  public bool IsAncestorOf(INode<T> node, bool includeSelf = false)
  {
    if (node == null)
      return false;

    if (includeSelf && node.Equals(this))
    {
      return true;
    }
    var current = node.Parent;
    while (current != null)
    {
      if (current.Equals(this))
        return true;
      current = current.Parent;
    }
    return false;
  }

  /// <summary>
  /// Returns true if the current node is a leaf node of the tree.
  /// </summary>
  public bool IsLeaf => this.Children is null || this.Children.Count() == 0;

  /// <summary>
  /// Number of edges from the root node to the given node.
  /// </summary>
  public int Depth
  {
    get
    {
      int depth = 0;
      INode<T> current = this;
      while (current.Parent != null)
      {
        depth++;
        current = current.Parent;
      }
      return depth;
    }
  }

  /// <summary>
  /// Number of edges on the longest path from the node down to a leaf.
  /// </summary>
  public int Height
  {
    get
    {
      if (Children.Count == 0) return 0; // Leaf node
      int maxChildHeight = 0;
      foreach (var child in Children)
      {
        maxChildHeight = Math.Max(maxChildHeight, child.Height);
      }
      return maxChildHeight + 1;
    }
  }

  /// <summary>
  /// Adds a child to the current node.
  /// </summary>
  /// <param name="child">The child to add.</param>
  public INode<T> AddChild(T child)
  {
    var childNode = new Node<T>(child);
    AddChild(childNode);
    return this;
  }

  /// <summary>
  /// Adds a child node to the current node.
  /// </summary>
  /// <param name="child">The child node to add.</param>
  public INode<T> AddChild(INode<T> childNode)
  {
    Children.Add(childNode);
    childNode.Parent = this;
    return this;
  }

  /// <summary>
  /// Removes a child node from the current node.
  /// </summary>
  /// <param name="child"></param>
  public void RemoveChild(INode<T> child)
  {
    if (Children.Remove(child))
    {
      child.Parent = null;
    }
  }

  /// <summary>
  /// Performs depth-first traversal of tree, using a custom child selector and visit function.
  /// </summary>
  /// <typeparam name="TAcc">The type of accumulator object to use in the visit function.</typeparam>
  /// <param name="start">The start node.</param>
  /// <param name="acc">The current value of the accumulator.</param>
  /// <param name="childrenSelector">The child selector function.</param>
  /// <param name="visitor">The visit function.</param>
  /// <returns>Returns the accumulator.</returns>
  public NodeTraverseAccumulator<TAcc> DepthFirstTraverse<TAcc>(NodeTraverseAccumulator<TAcc> acc, Func<INode<T>, IEnumerable<INode<T>>> childrenSelector, Func<INode<T>, NodeTraverseAccumulator<TAcc>, NodeTraverseAccumulator<TAcc>> visitor)
  {
    var start = this;

    // visit current node
    acc = visitor(start, acc);

    if (!acc.Cancel)
    {
      // Traverse children
      foreach (var child in childrenSelector(start))
      {
        acc = child.DepthFirstTraverse(acc, childrenSelector, visitor);
        if (acc.Cancel)
        {
          break;
        }
      }
    }
    return acc;
  }

  /// <summary>
  /// Performs depth-first traversal of tree, outputting each node to a list.
  /// </summary>
  /// <returns></returns>
  public List<INode<T>> ToList()
  {
    return Find((node) => true);
  }

  /// <summary>
  /// Performs a breadth-first traversal of tree, using a custom child selector and visit function.
  /// </summary>
  /// <typeparam name="TAcc">The type of accumulator object to use in the visit function.</typeparam>
  /// <param name="start">The start node.</param>
  /// <param name="acc">The current value of the accumulator.</param>
  /// <param name="childrenSelector">The child selector function.</param>
  /// <param name="visitor">The visit function.</param>
  /// <returns>Returns the accumulator.</returns>
  public NodeTraverseAccumulator<TAcc> BreadthFirstTraverse<TAcc>(INode<T> start, NodeTraverseAccumulator<TAcc> acc, Func<INode<T>, IEnumerable<INode<T>>> childrenSelector, Func<INode<T>, NodeTraverseAccumulator<TAcc>, NodeTraverseAccumulator<TAcc>> visitor)
  {
    var queue = new Queue<INode<T>>();
    queue.Enqueue(start);

    while (queue.Count > 0)
    {
      var node = queue.Dequeue();
      acc = visitor(node, acc);

      foreach (var child in childrenSelector(node))
        queue.Enqueue(child);
    }

    return acc;
  }

  /// <summary>
  /// Gets the index of the node using a depth-first approach.
  /// </summary>
  /// <param name="leafOnly">Set to true to get the index of leaf nodes only.</param>
  /// <returns>Returns the index of the node within the tree, or null if leafOnly set, and the node is not a leaf.</returns>
  /// <exception cref="Exception"></exception>
  public int? GetDepthFirstIndex(bool leafOnly = false)
  {
    var root = this.GetRoot();
    NodeTraverseAccumulator<int?> result = new NodeTraverseAccumulator<int?>(false, null);
    Func<INode<T>, IEnumerable<INode<T>>> childSelector = (n) => n.Children;
    Func<INode<T>, NodeTraverseAccumulator<int?>, NodeTraverseAccumulator<int?>> visitor = (node, acc) =>
    {
      int? index = acc.Accumulator;
      bool cancel = false;
      if (node.Equals(this))
      {
        cancel = true;
      }
      if (leafOnly == false || (leafOnly == true && node.IsLeaf))
      {
        if (acc.Accumulator.HasValue)
        {
          index++;
        }
        else
        {
          index = 0;
        }
      }
      return new NodeTraverseAccumulator<int?>(cancel, index);
    };

    var acc = root.DepthFirstTraverse(result, childSelector, visitor);
    return acc.Accumulator;
  }

  /// <summary>
  /// Converts a node of one type to another type using a converter class.
  /// </summary>
  /// <typeparam name="U">The node type to convert to.</typeparam>
  /// <param name="converter">The convert class to be used.</param>
  /// <returns>Returns a corresponding node of type U.</returns>
  public INode<U> ConvertTo<U>(Func<INode<T>, INode<U>> converter)
  {
    return converter(this);
  }

  /// <summary>
  /// Gets the path from an ancestor node (typically the root node).
  /// </summary>
  /// <param name="ancestor">The ancestor node from which to create the path.</param>
  /// <param name="prunePath">If set to true, the path is pruned / modified to return a path representing the logical data path. Otherwise, the actual Parquet schema path is returned.</param>
  /// <returns>Returns a List of SchemaNode elements representing the path.</returns>
  /// <exception cref="InvalidOperationException">Throws exception if the current node is not a descendent of the ancestor.</exception>
  public List<INode<T>> GetPathFromAncestor(INode<T> ancestor)
  {
    var path = new List<INode<T>>();
    if (Find(ancestor, this, path))
      return path;
    throw new InvalidOperationException("Current node not under ancestor.");

    bool Find(INode<T> node, INode<T> target, List<INode<T>> acc)
    {
      acc.Add(node);
      if (node == target)
        return true;

      foreach (var child in node.Children)
      {
        if (Find(child, target, acc))
          return true;
      }

      acc.RemoveAt(acc.Count - 1);
      return false;
    }
  }

  /// <summary>
  /// Returns the current node, where the children are filtered based on a predicate.
  /// </summary>
  /// <param name="predicate">Predicate to filter children.</param>
  /// <returns>Returns a new Node object with filtered children.</returns>
  public INode<T>? Filter(Func<INode<T>, bool> predicate)
  {
    if (predicate(this))
    {
      List<INode<T>> toDelete = new List<INode<T>>();
      foreach (var child in this.Children)
      {
        var result = child.Filter(predicate);
        if (result is null)
        {
          toDelete.Add(child);
        }
      }
      // delete any children that are pruned/filtered
      while (toDelete.Any())
      {
        this.RemoveChild(toDelete.First());
        toDelete.RemoveAt(0);
      }
      return this;
    }
    else
    {
      return null;
    }
  }

  /// <summary>
  /// Returns a flat list of nodes starting with current node, based on a predicate.
  /// </summary>
  /// <param name="predicate">The predicate to select nodes.</param>
  /// <returns>Returns a list of nodes.</returns>
  public List<INode<T>> Find(Func<INode<T>, bool> predicate)
  {
    NodeTraverseAccumulator<List<INode<T>>> result = new NodeTraverseAccumulator<List<INode<T>>>(false, new List<INode<T>>());
    Func<INode<T>, IEnumerable<INode<T>>> childSelector = (n) => n.Children;
    Func<INode<T>, NodeTraverseAccumulator<List<INode<T>>>, NodeTraverseAccumulator<List<INode<T>>>> visitor = (node, acc) =>
    {
      if (predicate(node))
      {
        acc.Accumulator.Add(node);
      }
      return acc;
    };
    var acc = this.DepthFirstTraverse(result, childSelector, visitor);
    return acc.Accumulator;
  }

  /// <summary>
  /// Gets the leaf nodes from current node using a depth-first traverse.
  /// </summary>
  /// <returns>Returns a list of leaf nodes from the current node.</returns>
  public List<INode<T>> GetLeafNodes()
  {
    return Find((n) => n.IsLeaf);
  }

  /// <summary>
  /// Gets the root node.
  /// </summary>
  /// <returns>Returns the root node.</returns>
  public INode<T> GetRoot()
  {
    INode<T> node = this;
    while (node.Parent is not null)
    {
      node = node.Parent;
    }
    return node;
  }

  /// <summary>
  /// Performs deep-clone of the current node.
  /// </summary>
  /// <returns>Returns a clone of the current node.</returns>
  public INode<T> Clone()
  {
    INode<T> clone = new Node<T>(this.Value);
    foreach (var child in this.Children)
    {
      var clonedChild = child.Clone();
      clone.AddChild(clonedChild);
    }
    return clone;
  }

  /// <summary>
  /// Takes a current node, applies a filter predicate, and converts the node elements to
  /// a dictionary where the node elements are the keys, and the values are provided by a
  /// custom transformation.
  /// </summary>
  /// <typeparam name="TVal"></typeparam>
  /// <param name="valueTransformation"></param>
  public Dictionary<INode<T>, TVal> ToDictionary<TVal>(Func<INode<T>, bool> predicate, Func<INode<T>, TVal> valueTransformation)
  {
    var list = Find(predicate);
    Dictionary<INode<T>, TVal> results = new Dictionary<INode<T>, TVal>();
    foreach (var item in list)
    {
      results[item] = valueTransformation(item);
    }
    return results;
  }

  public bool Equals(INode<T>? other)
  {
    if (this is null)
    {
      return false;
    }
    else if (other is null)
    {
      return false;
    }
    else
    {
      return this.Value!.Equals(other.Value);
    }
  }

  public override int GetHashCode()
  {
    return this.Value!.GetHashCode();
  }
}