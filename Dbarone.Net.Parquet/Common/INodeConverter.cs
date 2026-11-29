namespace Dbarone.Net.Parquet.Common;

public interface INodeConverter<T, U>
{
  static INode<U> Convert(INode<T> node) { return default!; }
  static INode<T> Convert(INode<U> node) { return default!; }
}