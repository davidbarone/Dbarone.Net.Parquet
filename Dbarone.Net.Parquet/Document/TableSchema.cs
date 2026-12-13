namespace Dbarone.Net.Parquet.Document;

/// <summary>
/// Represents an element in a document schema definition.
/// </summary>
public class TableSchema
{
    /// <summary>
    /// Specifies the attributes.
    /// </summary>
    public IEnumerable<SchemaAttribute> Attributes { get; set; } = new List<SchemaAttribute>();

    public void AddAttribute(string attributeName, DocumentType documentType, bool allowNull, bool isKey)
    {
        var attributeId = (short)this.Attributes.Count();
        var schemaAttribute = new SchemaAttribute(
            attributeId,
            attributeName,
            documentType,
            allowNull,
            isKey);

        this.Attributes = this.Attributes.Union(new SchemaAttribute[] { schemaAttribute });
    }

    public bool ValidateRow(TableRow row)
    {
        return true;
    }

    public bool ValidateTable(Table table)
    {
        foreach (var row in table)
        {
            ValidateRow(row);
        }
        return true;
    }

    /// <summary>
    /// Returns true if the schema describes a tabular document.
    /// </summary>
    /// <returns>Returns true if a tabular schema</returns>
    public bool IsTabularSchema() => this.Attributes.Count() > 1;

    /// <summary>
    /// Returns true if the schema contains 1 column only.
    /// </summary>
    /// <returns>Returns true if a list schema</returns>
    public bool IsListSchema() => this.Attributes.Count() == 1;
}
