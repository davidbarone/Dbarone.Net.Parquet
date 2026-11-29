namespace Dbarone.Net.Parquet.Dremel;

using Dbarone.Net.Parquet.Common;
using Dbarone.Net.Parquet.Thrift;

public interface IDremelProcessor
{
  public Dictionary<INode<SchemaElement>, ColumnBuffer> Shred(INode<SchemaElement> root, IEnumerable<IDictionary<string, object?>> rows);

  public IList<IDictionary<string, object?>> Assemble(Dictionary<INode<SchemaElement>, ColumnBuffer> buffers);
}