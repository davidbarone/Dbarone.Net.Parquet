namespace Dbarone.Net.Parquet.Document;

/// <summary>
/// Represents physical data types allowed in Dbarone.Net.Database.
/// </summary>
public enum DocumentPhysicalType : int
{
    /// <summary>
    /// Boolean (true/false) data type.
    /// </summary>
    BOOL = 1,

    /// <summary>
    /// 4 byte integer.
    /// </summary>
    INT32 = 2,

    /// <summary>
    /// 8 byte integer. 
    /// </summary>
    INT64 = 3,

    /// <summary>
    /// 32‑bit IEEE 754 floating‑point number.
    /// </summary>
    FLOAT = 4,

    /// <summary>
    /// 64‑bit IEEE 754 double floating‑point number.
    /// </summary>
    DOUBLE = 5,

    /// <summary>
    /// A variable-length byte-array.
    /// </summary>
    BYTE_ARRAY = 6,

    /// <summary>
    /// Fixed length byte array.
    /// </summary>
    FIXED_LEN_BYTE_ARRAY = 7,
}