namespace Dbarone.Net.Parquet.Common;

/// <summary>
/// Custom dictionary which performs equality check by checking the keys and values within the dictionary rather than
/// performing a reference equality check.
/// </summary>
/// <typeparam name="TKey">The dictionary key type.</typeparam>
/// <typeparam name="TValue">The dictionary value type.</typeparam>
public class ContentDictionary<TKey, TValue> : Dictionary<TKey, TValue>
{
  public ContentDictionary() : base() { }

  public ContentDictionary(IDictionary<TKey, TValue> source)
      : base(source) { }

  public override bool Equals(object obj)
  {
    if (obj is not IDictionary<TKey, TValue> other)
      return false;

    if (ReferenceEquals(this, other))
      return true;

    if (Count != other.Count)
      return false;

    foreach (var kv in this)
    {
      if (!other.TryGetValue(kv.Key, out var otherValue))
        return false;

      if (!EqualityComparer<TValue>.Default.Equals(kv.Value, otherValue))
        return false;
    }

    return true;
  }

  public override int GetHashCode()
  {
    int hash = 17;

    // Order keys to ensure stable hashing regardless of insertion order
    foreach (var kv in this.OrderBy(k => k.Key))
    {
      hash = hash * 31 + kv.Key!.GetHashCode();
      hash = hash * 31 + (kv.Value?.GetHashCode() ?? 0);
    }

    return hash;
  }

  public static bool operator ==(ContentDictionary<TKey, TValue> a, ContentDictionary<TKey, TValue> b)
  {
    if (ReferenceEquals(a, b)) return true;
    if (ReferenceEquals(a, null) || ReferenceEquals(b, null)) return false;
    return a.Equals(b);
  }

  public static bool operator !=(ContentDictionary<TKey, TValue> a, ContentDictionary<TKey, TValue> b) => !(a == b);
}