namespace Dbarone.Net.Parquet.Document;

using Dbarone.Net.Parquet.Common;

/// <summary>
/// Specifies a document type.
/// </summary>
public class DocumentType
{
  /// <summary>
  /// The logical data type.
  /// </summary>
  public DocumentLogicalType LogicalType { get; set; }

  /// <summary>
  /// Annotations to the basic document type enum.
  /// </summary>
  public ContentDictionary<DocumentTypeAnnotation, int>? Annotations { get; set; }

  #region private constructor

  private DocumentType(DocumentLogicalType logicalType, ContentDictionary<DocumentTypeAnnotation, int>? annotations = null)
  {
    this.LogicalType = logicalType;
    this.Annotations = annotations;
  }

  #endregion

  #region static constructors

  public static DocumentType Boolean()
  {
    return new DocumentType(DocumentLogicalType.BOOL, null);
  }

  public static DocumentType Integer(int bitWidth = 32, bool signed = true)
  {
    Dictionary<(int BitWidth, bool Signed), DocumentLogicalType> lookups = new Dictionary<(int BitWidth, bool Signed), DocumentLogicalType>()
    {
      {(8, false), DocumentLogicalType.UINT8},
      {(8, true), DocumentLogicalType.INT8},
      {(16, false), DocumentLogicalType.UINT16},
      {(16, true), DocumentLogicalType.INT16},
      {(32, false), DocumentLogicalType.UINT32},
      {(32, true), DocumentLogicalType.INT32},
      {(64, false), DocumentLogicalType.UINT64},
      {(64, true), DocumentLogicalType.INT64}
    };

    var value = lookups[(bitWidth, signed)];
    return new DocumentType(value, new ContentDictionary<DocumentTypeAnnotation, int>
        {
          {DocumentTypeAnnotation.Integer_BitWidth, bitWidth},
          {DocumentTypeAnnotation.Integer_Signed, signed ? 1 : 0}
        });
  }

  public static DocumentType Float()
  {
    return new DocumentType(DocumentLogicalType.FLOAT);
  }

  public static DocumentType Double()
  {
    return new DocumentType(DocumentLogicalType.DOUBLE);
  }

  public static DocumentType String()
  {
    return new DocumentType(DocumentLogicalType.STRING);
  }

  public static DocumentType ByteArray()
  {
    return new DocumentType(DocumentLogicalType.BYTE_ARRAY);
  }

  public static DocumentType Decimal(int precision = 18, int scale = 2)
  {
    return new DocumentType(DocumentLogicalType.DECIMAL, new ContentDictionary<DocumentTypeAnnotation, int>
    {
      {DocumentTypeAnnotation.Decimal_Precision, precision },
      {DocumentTypeAnnotation.Decimal_Scale,scale }
    });
  }

  public static DocumentType Timestamp(int factorExponent = -3, bool isAdjustedToUtc = false)
  {
    return new DocumentType(DocumentLogicalType.TIMESTAMP, new ContentDictionary<DocumentTypeAnnotation, int>
    {
      {DocumentTypeAnnotation.Timestamp_FactorExponent, factorExponent },
      {DocumentTypeAnnotation.Timestamp_IsAdjustedToUtc, isAdjustedToUtc?1:0 }
    });
  }

  public static DocumentType List()
  {
    return new DocumentType(DocumentLogicalType.LIST);
  }

  public static DocumentType Struct()
  {
    return new DocumentType(DocumentLogicalType.STRUCT);
  }

  public static DocumentType Map()
  {
    return new DocumentType(DocumentLogicalType.MAP);
  }

  #endregion

  public override int GetHashCode()
  {
    return HashCode.Combine(this.Annotations, this.LogicalType);
  }

  public override bool Equals(object? obj)
  {
    var other = obj as DocumentType;
    if (other is null)
    {
      return false;
    }
    else
    {
      var result1 = this.LogicalType.Equals(other.LogicalType);
      var result2 = this.Annotations.Equals(other.Annotations);
      return result1 && result2;
    }
  }

  public static bool operator ==(DocumentType a, DocumentType b)
  {
    if (ReferenceEquals(a, b)) return true;
    if (ReferenceEquals(a, null) || ReferenceEquals(b, null)) return false;
    return a.Equals(b);
  }

  public static bool operator !=(DocumentType a, DocumentType b) => !(a == b);
}