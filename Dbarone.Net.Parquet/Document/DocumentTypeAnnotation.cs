namespace Dbarone.Net.Parquet.Document;

/// <summary>
/// Defines keys for annotations for document types. Only required
/// for types that are enhancement over simple physical types.
/// 
/// Used by the DocumentType class.
/// </summary>
public enum DocumentTypeAnnotation : byte
{
  Integer_BitWidth = 1,
  Integer_Signed = 2,
  Decimal_Scale = 3,
  Decimal_Precision = 4,
  Timestamp_FactorExponent = 5,
  Timestamp_IsAdjustedToUtc = 6
}