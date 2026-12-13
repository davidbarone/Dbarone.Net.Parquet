namespace Dbarone.Net.Parquet.Document;

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Text.Json;
using Dbarone.Net.Parquet.I18n;

/// <summary>
/// Represent a simple value used in Document.
/// </summary>
public class TableCell
{
    /// <summary>
    /// Get internal .NET value object.
    /// </summary>
    public virtual object? RawValue { get; }

    #region Constructor

    public TableCell(object? value)
    {
        this.RawValue = value is not null ? value : DBNull.Value;
    }

    public TableCell()
    {
        this.RawValue = DBNull.Value;
    }

    #endregion

    public override int GetHashCode()
    {
        return HashCode.Combine(RawValue);
    }

    public override string ToString()
    {
        var value = this.RawValue;
        if (value is not null)
        {
            return value.ToString()!;
        }
        else
        {
            return "(null)";
        }
    }
}
