namespace Dbarone.Net.Parquet.Common;

/// <summary>
/// Defines interface for a standard tree structure with nodes.
/// </summary>
public interface INode<T> : IEquatable<INode<T>>
{
  /// <summary>
  /// The node value.
  /// </summary>
  T Value { get; }

  /// <summary>
  /// Gets the children of the current node. 
  /// </summary>
  List<INode<T>> Children { get; }

  /// <summary>
  /// Gets the parent of the current node.
  /// </summary>
  public INode<T>? Parent { get; set; }

  /// <summary>
  /// Returns true if the current node is the root of a tree (no parent).
  /// </summary>
  bool IsRoot { get; }

  /// <summary>
  /// Returns true if the current node is a leaf node of the tree.
  /// </summary>
  public bool IsLeaf { get; }

  /// <summary>
  /// Returns true if the current node is an ancestor of the provided node.
  /// </summary>
  /// <param name="node">The descendant node.</param>
  /// <param name="includeSelf">If set to true, the specified node is considered an ancestor.</param>
  /// <returns>Returns true if the current node is an ancestor of the specified node.</returns>
  bool IsAncestorOf(INode<T> node, bool includeSelf = false);

  /// <summary>
  /// Number of edges from the root node to the given node.
  /// </summary>
  int Depth { get; }

  /// <summary>
  /// Number of edges on the longest path from the node down to a leaf.
  /// </summary>
  int Height { get; }

  /// <summary>
  /// Adds a child to the current node.
  /// </summary>
  /// <param name="child">The child to add.</param>
  INode<T> AddChild(T child);

  /// <summary>
  /// Adds a child node to the current node.
  /// </summary>
  /// <param name="child">The child node to add.</param>
  INode<T> AddChild(INode<T> childNode);

  /// <summary>
  /// Removes a child node from the current node.
  /// </summary>
  /// <param name="child"></param>
  void RemoveChild(INode<T> child);

  /// <summary>
  /// Performs depth-first traversal of tree, using a custom child selector and visit function.
  /// </summary>
  /// <typeparam name="TAcc">The type of accumulator object to use in the visit function.</typeparam>
  /// <param name="start">The start node.</param>
  /// <param name="acc">The current value of the accumulator.</param>
  /// <param name="childrenSelector">The child selector function.</param>
  /// <param name="visitor">The visit function.</param>
  /// <returns>Returns the accumulator.</returns>
  NodeTraverseAccumulator<TAcc> DepthFirstTraverse<TAcc>(NodeTraverseAccumulator<TAcc> acc, Func<INode<T>, IEnumerable<INode<T>>> childrenSelector, Func<INode<T>, NodeTraverseAccumulator<TAcc>, NodeTraverseAccumulator<TAcc>> visitor);

  /// <summary>
  /// Performs a breadth-first traversal of tree, using a custom child selector and visit function.
  /// </summary>
  /// <typeparam name="TAcc">The type of accumulator object to use in the visit function.</typeparam>
  /// <param name="start">The start node.</param>
  /// <param name="acc">The current value of the accumulator.</param>
  /// <param name="childrenSelector">The child selector function.</param>
  /// <param name="visitor">The visit function.</param>
  /// <returns>Returns the accumulator.</returns>
  NodeTraverseAccumulator<TAcc> BreadthFirstTraverse<TAcc>(INode<T> start, NodeTraverseAccumulator<TAcc> acc, Func<INode<T>, IEnumerable<INode<T>>> childrenSelector, Func<INode<T>, NodeTraverseAccumulator<TAcc>, NodeTraverseAccumulator<TAcc>> visitor);

  /// <summary>
  /// Gets the index of the node using a depth-first approach.
  /// </summary>
  /// <param name="leafOnly">Set to true to get the index of leaf nodes only.</param>
  /// <returns>Returns the index of the node within the tree, or null if leafOnly set, and the node is not a leaf.</returns>
  int? GetDepthFirstIndex(bool leafOnly = false);

  /// <summary>
  /// Converts a node of one type to another type using a converter class.
  /// </summary>
  /// <typeparam name="U">The node type to convert to.</typeparam>
  /// <param name="converter">The convert class to be used.</param>
  /// <returns>Returns a corresponding node of type U.</returns>
  INode<U> ConvertTo<U>(Func<INode<T>, INode<U>> converter);

  /// <summary>
  /// Gets the path from an ancestor node (typically the root node).
  /// </summary>
  /// <param name="ancestor">The ancestor node from which to create the path.</param>
  /// <param name="prunePath">If set to true, the path is pruned / modified to return a path representing the logical data path. Otherwise, the actual Parquet schema path is returned.</param>
  /// <returns>Returns a List of SchemaNode elements representing the path.</returns>
  List<INode<T>> GetPathFromAncestor(INode<T> ancestor);

  /// <summary>
  /// Returns the current node, where the children are filtered based on a predicate.
  /// </summary>
  /// <param name="predicate">Predicate to filter children.</param>
  /// <returns>Returns a new Node object with filtered children.</returns>
  INode<T>? Filter(Func<INode<T>, bool> predicate);

  /// <summary>
  /// Performs depth-first traversal of tree, outputting each node to a list.
  /// </summary>
  /// <returns></returns>
  List<INode<T>> ToList();

  /// <summary>
  /// Performs deep-clone of the current node.
  /// </summary>
  /// <returns>Returns a clone of the current node.</returns>
  INode<T> Clone();

  /// <summary>
  /// Returns a flat list of nodes starting with current node, based on a predicate.
  /// </summary>
  /// <param name="predicate">The predicate to select nodes.</param>
  /// <returns>Returns a list of nodes.</returns>
  List<INode<T>> Find(Func<INode<T>, bool> predicate);

  /// <summary>
  /// Gets the leaf nodes from current node using a depth-first traverse.
  /// </summary>
  /// <returns>Returns a list of leaf nodes from the current node.</returns>
  List<INode<T>> GetLeafNodes();

  /// <summary>
  /// Gets the root node.
  /// </summary>
  /// <returns>Returns the root node.</returns>
  INode<T> GetRoot();

  /// <summary>
  /// Takes a current node, applies a filter predicate, and converts the node elements to
  /// a dictionary where the node elements are the keys, and the values are provided by a
  /// custom transformation.
  /// </summary>
  /// <typeparam name="TVal"></typeparam>
  /// <param name="valueTransformation"></param>
  Dictionary<INode<T>, TVal> ToDictionary<TVal>(Func<INode<T>, bool> predicate, Func<INode<T>, TVal> valueTransformation);
}