namespace Dbarone.Net.Parquet.Common.Tests;

using System.Security.Cryptography.X509Certificates;
using Dbarone.Net.Parquet.Common;
using Dbarone.Net.Parquet.Dremel;
using Dbarone.Net.Parquet.Thrift;

public class NodeTests
{
  Node<string> GetSimpleTestNode()
  {
    Node<string> node = "A";
    node
      .AddChild("A.A")
      .AddChild("A.B");
    return node;
  }

  Node<string> GetTestNode()
  {
    Node<string> node = "A";
    node
      .AddChild(
        new Node<string>("A.A")
          .AddChild("A.A.A")
          .AddChild("A.A.B"))
      .AddChild(
        new Node<string>("A.B")
          .AddChild("A.B.A")
          .AddChild("A.B.B")
          .AddChild("A.B.C"))
      .AddChild(
        new Node<string>("A.C")
          .AddChild("A.C.A"));
    return node;
  }

  [Fact]
  public void TestParentChild()
  {
    var root = GetTestNode();
    var AB = root.Find(n => n.Value.Equals("A.B")).First();
    Assert.False(AB.IsRoot);
    Assert.False(AB.IsLeaf);
  }

  [Fact]
  public void TestRootDepthHeight()
  {
    var root = GetTestNode();
    Assert.Equal(0, root.Depth);
    Assert.Equal(2, root.Height);
  }

  [Fact]
  public void TestLeafDepthHeight()
  {
    var leaf = GetTestNode().GetLeafNodes().First();
    Assert.Equal(2, leaf.Depth);
    Assert.Equal(0, leaf.Height);
  }

  [Fact]
  public void TestIsAncestorOf()
  {
    var root = GetTestNode();
    var leaf = GetTestNode().GetLeafNodes().First();
    Assert.True(root.IsAncestorOf(leaf));
    Assert.False(leaf.IsAncestorOf(root));
  }

  [Fact]
  public void TestNodeConstructor()
  {
    Node<string> node = "A";
    Assert.True(node.IsRoot);
    Assert.True(node.IsLeaf);
    Assert.Null(node.Parent);
    Assert.Empty(node.Children);
  }

  [Fact]
  public void TestDepthFirstIndex()
  {
    var root = GetTestNode();
    var firstLeaf = root.Find(n => n.Value == "A.A.A").First();

    // First leaf should have leaf index == 0
    var index = firstLeaf.GetDepthFirstIndex(true);

    Assert.Equal(0, index);
  }

  [Fact]
  public void TestFilter()
  {
    var root = GetTestNode();
    var aaaLeaf = root.Find(n => n.Value == "A.A.A").First();
    var filtered = root.Filter(n => n.IsAncestorOf(aaaLeaf, true));
    var list = filtered.ToList();
    Assert.Equal(3, list.Count());
  }

  [Fact]
  public void TestSiblingIsNotAncestor()
  {
    var root = GetTestNode();
    var aaaLeaf = root.Find(n => n.Value == "A.A.A").First();
    var aabLeaf = root.Find(n => n.Value == "A.A.B").First();

    // A.A.B is NOT ancestor of A.A.A
    Assert.False(aabLeaf.IsAncestorOf(aaaLeaf));

    // Clone the root, and do same test on the cloned tree
    var clone = root.Clone();
    aaaLeaf = clone.Find(n => n.Value == "A.A.A").First();
    aabLeaf = clone.Find(n => n.Value == "A.A.B").First();

    // A.A.B is NOT ancestor of A.A.A
    Assert.False(aabLeaf.IsAncestorOf(aaaLeaf));
  }

  [Fact]
  public void TestFilterWithClone()
  {
    var root = GetTestNode();
    var aaaLeaf = root.Find(n => n.Value == "A.A.A").First();
    var leafValue = aaaLeaf.Value;
    var clone = root.Clone();
    var cloneRoot = clone.GetRoot();
    var cloneLeaf = cloneRoot.Find(n => n.Value.Equals(leafValue)).First();
    var cloneFiltered = cloneRoot.Filter(n => n.IsAncestorOf(cloneLeaf, true));
    var cloneList = cloneFiltered.ToList();

    // A, A.A, A.A.A
    Assert.Equal(3, cloneList.Count());
  }

  [Fact]
  public void TestSimpleFilter()
  {
    var root = GetSimpleTestNode();
    var aaLeaf = root.Find(n => n.Value == "A.A").First();
    var filtered = root.Filter(n => n.IsAncestorOf(aaLeaf, true));
    var filteredList = filtered.ToList();

    // A, A.A
    Assert.Equal(2, filteredList.Count());
  }

  [Fact]
  public void TestConverList()
  {
    // Create logical list
    var listLogType = new LogicalType();
    listLogType.LIST = new ListType();
    LogicalSchemaElement log = new LogicalSchemaElement("mylist", DremelKind.Optional | DremelKind.Repeated, null, listLogType, SchemaElementGroupType.LIST);
    INode<LogicalSchemaElement> listNode = new Node<LogicalSchemaElement>(log);

    // Create element
    Type phType = Type.INT32;
    var el = new LogicalSchemaElement("element", DremelKind.Required, phType, null, SchemaElementGroupType.PRIMITIVE);
    INode<LogicalSchemaElement> elNode = new Node<LogicalSchemaElement>(el);

    listNode.AddChild(elNode);

    // Convert to INode<SchemaElement>
    var converted = listNode.ConvertTo<SchemaElement>(LogicalSchemaElementConverter.Convert);

    // Converted should have 3 layers
    var convertedList = converted.ToList();
    Assert.Equal(3, convertedList.Count());
  }
}