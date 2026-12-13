namespace Dbarone.Net.Parquet.Document.Tests;

public class DocumentTypeTests
{
  [Fact]
  public void TestEquals()
  {
    var dt1 = DocumentType.Integer(8, true);
    var dt2 = DocumentType.Integer(8, true);
    Assert.True(dt1.Equals(dt2));
  }

  [Fact]
  public void TestEqualsOperator()
  {
    var dt1 = DocumentType.Integer(8, true);
    var dt2 = DocumentType.Integer(8, true);
    Assert.True(dt1 == dt2);
  }

}