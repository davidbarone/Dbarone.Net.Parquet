using Dbarone.Net.Parquet.Common;

public class ContentDictionaryTests
{
  [Fact]
  public void TestEquals()
  {
    ContentDictionary<string, int> dict1 = new ContentDictionary<string, int>()
    {
      {"a", 1},
      {"b", 2},
      {"c", 3}
    };

    ContentDictionary<string, int> dict2 = new ContentDictionary<string, int>()
    {
      {"c", 3},
      {"b", 2},
      {"a", 1}
    };

    Assert.True(dict1.Equals(dict2));
    Assert.True(dict1 == dict2);
  }
}