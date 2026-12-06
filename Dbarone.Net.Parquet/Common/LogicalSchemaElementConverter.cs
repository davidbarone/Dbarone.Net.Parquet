namespace Dbarone.Net.Parquet.Common;

using Dbarone.Net.Parquet.Thrift;
using Dbarone.Net.Parquet.Extensions;
using Dbarone.Net.Parquet.Dremel;

/// <summary>
/// Represents a logical path from root to leaf node used by Dremel shredding / assembly.
/// The Parquet schema includes additional synthetic nodes that to not map to physical
/// levels in the final logical data model (for example the 3-level LIST structure). The
/// logical path represents the actual path in the final data model, and contains no
/// additional sythetic nodes. The logical path is used by the dremel encoding process.
/// 
/// The logical path removes additional nodes to annotate things like:
/// - repetition levels
/// - definition levels
/// - list element boundaries
/// - optionality
/// 
/// The general algorithm to map Parquet schema nodes to logical nodes is:
/// - Remove synthetic root
/// - Prune LIST structures
/// - Prune MAP structures 
/// - Prune synthetic groups with no meaning 
/// - Keep only required nodes
/// </summary>



/// <summary>
/// Converts a Parquet SchemaElement node to a LogicalSchemaElement node.
/// 
/// The Node&lt;SchemaElement%gt; class represents a tree specified by the Parquet
/// schema. This includes additional synthetic nodes that do not map to physical
/// levels in the final logical data model (for deample the 3-level LIST structure).
/// 
/// The Node&lt;LogicalSchemaElement&gt; class represents a logical tree that can
/// be used by Dremel shredding / assembly. The logical tree contains no additional
/// synthetic nodes.
/// 
/// This converter removes additional nodes which annotate things like:
/// - repetition levels
/// - definition levels
/// - list element boundaries
/// - optionality
/// 
/// The general algorithm to map Parquet schema nodes to logical nodes is:
/// - Remove synthetic root
/// - Prune LIST structures
/// - Prune MAP structures 
/// - Prune synthetic groups with no meaning 
/// - Keep only required nodes
/// </summary>
public class LogicalSchemaElementConverter : INodeConverter<SchemaElement, LogicalSchemaElement>
{
  public static INode<SchemaElement> Convert(INode<LogicalSchemaElement> node)
  {
    LogicalSchemaElement element = node.Value;
    if (element.SchemaElementGroupType == SchemaElementGroupType.LIST)
    {
      return ConvertPrimitiveList(node);
    }
    else if (element.SchemaElementGroupType == SchemaElementGroupType.PRIMITIVE)
    {
      return ConvertPrimitiveLogical(node);
    }
    else
    {
      throw new Exception("whoops");
    }
  }

  /// <summary>
  /// Creates standard 3-part parquet schema for LIST
  /// </summary>
  /// <param name="node"></param>
  /// <returns></returns>
  private static INode<SchemaElement> ConvertPrimitiveList(INode<LogicalSchemaElement> node)
  {
    var element = node.Value;

    // Outer LIST
    RepetitionType outerOptional = element.DremelKind.HasFlag(DremelKind.Optional) ? RepetitionType.OPTIONAL : RepetitionType.REQUIRED;
    string name = element.Name;
    LogicalType lg = new LogicalType();
    lg.LIST = new ListType();
    SchemaElement outer = new SchemaElement(name, outerOptional, null, lg);
    INode<SchemaElement> result = new Node<SchemaElement>(outer);

    // Repeated group
    SchemaElement repeated = new SchemaElement("list", RepetitionType.REPEATED, null, null);
    INode<SchemaElement> repeatedNode = new Node<SchemaElement>(repeated);
    result.AddChild(repeatedNode);

    // Element node
    var child = node.Children.First();
    var convertedChildNode = Convert(child);
    repeatedNode.AddChild(convertedChildNode);

    return result;
  }

  private static INode<SchemaElement> ConvertPrimitiveLogical(INode<LogicalSchemaElement> node)
  {
    var element = node.Value;
    RepetitionType repetitionType = RepetitionType.REQUIRED;
    if (element.DremelKind.HasFlag(DremelKind.Optional))
    {
      repetitionType = RepetitionType.OPTIONAL;
    }

    if (element.DremelKind.HasFlag(DremelKind.Repeated))
    {
      repetitionType = RepetitionType.REPEATED;
    }

    // convert the current node
    SchemaElement schemaElement = new SchemaElement(
      element.Name,
      repetitionType,
      element.PhysicalType,
      element.LogicalType);

    return new Node<SchemaElement>(schemaElement);
  }

  public static INode<LogicalSchemaElement> Convert(INode<SchemaElement> node)
  {
    SchemaElement element = node.Value;

    if (element.GetSchemaElementGroupType() == SchemaElementGroupType.PRIMITIVE)
    {
      return ConvertPrimitive(node);
    }
    else if (element.GetSchemaElementGroupType() == SchemaElementGroupType.LIST)
    {
      return ConvertList(node);
    }
    else if (element.GetSchemaElementGroupType() == SchemaElementGroupType.MAP)
    {
      return ConvertMap(node);
    }
    else if (element.GetSchemaElementGroupType() == SchemaElementGroupType.STRUCT)
    {
      return ConvertStruct(node);
    }
    else
    {
      throw new Exception($"Cannot convert element: {element.Name}.");
    }
  }

  /// <summary>
  /// Lists are pruned as follows:
  /// 
  /// Before (physical model):
  /// optional group mylist (LIST)
  ///   repeated group list
  ///     optional <element-type> element
  /// 
  /// After (logical model):
  /// optional/repeated group mylist
  ///   optional <element-type> element
  /// 
  /// Prune rule:
  /// - drop L1 / outer group (LIST wrapper)
  /// - rename L2 node to be the original L1 name (i.e. 'list' -> 'mylist'). Change the logical type on L2 to 'list'
  /// - Add L1 node to the L2.Annotations property. This allows the list to differentiate between null list value and empty list
  /// </summary>
  /// <param name="element">The SchemaElement to convert.</param>
  /// <returns>Returns a LogicalSchemaElement</returns>
  private static INode<LogicalSchemaElement> ConvertList(INode<SchemaElement> node)
  {
    var listNode = node;
    var repeatedNode = node.Children.First();
    var elementNode = node.Children.First().Children.First();

    // Dremel kind is aggregated from L1+L2
    DremelKind kind = DremelKind.None;
    kind |= listNode.Value.RepetitionType == RepetitionType.OPTIONAL ? DremelKind.Optional : DremelKind.None;
    kind |= DremelKind.Emptyable;
    kind |= DremelKind.Repeated;

    var newList = new LogicalSchemaElement(
      listNode.Value.Name,
      kind,
      listNode.Value.Type,
      listNode.Value.LogicalType,
      listNode.Value.GetSchemaElementGroupType()
    );
    var newNode = new Node<LogicalSchemaElement>(newList);

    var newElement = elementNode.ConvertTo(LogicalSchemaElementConverter.Convert);
    newNode.AddChild(newElement);

    return newNode;
  }

  private static INode<LogicalSchemaElement> ConvertMap(INode<SchemaElement> node)
  {
    throw new NotImplementedException();
  }

  private static INode<LogicalSchemaElement> ConvertStruct(INode<SchemaElement> node)
  {
    // Struct element
    var element = node.Value;
    DremelKind kind = DremelKind.None;
    if (element.RepetitionType == RepetitionType.OPTIONAL)
    {
      kind |= DremelKind.Optional;
    }

    // convert the current node
    LogicalSchemaElement logical = new LogicalSchemaElement(
      element.Name,
      kind,
      element.Type,
      element.LogicalType,
      element.GetSchemaElementGroupType()
    );
    var structNode = new Node<LogicalSchemaElement>(logical);

    // Convert children
    foreach (var child in node.Children)
    {
      structNode.AddChild(child.ConvertTo<LogicalSchemaElement>(LogicalSchemaElementConverter.Convert));
    }

    return structNode;
  }

  private static INode<LogicalSchemaElement> ConvertPrimitive(INode<SchemaElement> node)
  {
    var element = node.Value;
    DremelKind kind = DremelKind.None;
    if (element.RepetitionType == RepetitionType.OPTIONAL)
    {
      kind |= DremelKind.Optional;
    }
    if (element.RepetitionType == RepetitionType.REPEATED)
    {
      kind |= DremelKind.Repeated;
    }

    // convert the current node
    LogicalSchemaElement logical = new LogicalSchemaElement(
      element.Name,
      kind,
      element.Type,
      element.LogicalType,
      element.GetSchemaElementGroupType()
    );

    return new Node<LogicalSchemaElement>(logical);
  }
}