namespace Dbarone.Net.Parquet.Document;


/// <summary>
/// Defines the allowed logical data types.
/// </summary>
public enum DocumentLogicalType : byte
{
  #region Primitive types

  /// <summary>
  /// Boolean (true/false) data type.
  /// </summary>
  BOOL = 1,

  /// <summary>
  /// Unsigned 8-bit integer.
  /// </summary>
  UINT8,

  /// <summary>
  /// Unsigned 16-bit integer.
  /// </summary>
  UINT16,

  /// <summary>
  /// Unsigned 32-bit integer.
  /// </summary>
  UINT32,

  /// <summary>
  /// Unsigned 64-bit integer.
  /// </summary>
  UINT64,

  /// <summary>
  /// Signed 8-bit integer.
  /// </summary>
  INT8,

  /// <summary>
  /// Signed 16-bit integer.
  /// </summary>
  INT16,

  /// <summary>
  /// Signed 32-bit integer.
  /// </summary>
  INT32,

  /// <summary>
  /// Signed 64-bit integer.
  /// </summary>
  INT64,

  /// <summary>
  /// 32‑bit IEEE 754 floating‑point number.
  /// </summary>
  FLOAT,

  /// <summary>
  /// 64‑bit IEEE 754 double floating‑point number.
  /// </summary>
  DOUBLE,

  /// <summary>
  /// Decimal floating point number.
  /// </summary>
  DECIMAL,

  /// <summary>
  /// Variable length byte array.
  /// </summary>
  BYTE_ARRAY,

  /// <summary>
  /// Fixed length byte array.
  /// </summary>
  FIXED_LEN_BYTE_ARRAY,

  /// <summary>
  /// UTF-8 variable length string
  /// </summary>
  STRING,
  ENUM,
  UUID,
  TIMESTAMP,

  #endregion

  #region Nested types

  LIST,
  MAP,
  STRUCT

  #endregion
}