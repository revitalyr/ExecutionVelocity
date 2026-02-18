using ExecutionVelocity.Core.Entities;
using ExecutionVelocity.Core.Enums;

namespace ExecutionVelocity.Core.ValueObjects;

public class ExcelImportResult
{
    public bool Success { get; set; }
    public int RecordsProcessed { get; set; }
    public int RecordsImported { get; set; }
    public int RecordsFailed { get; set; }
    public List<string> Errors { get; set; } = new();
    public List<string> Warnings { get; set; } = new();
    public List<ImportValidationError> ValidationErrors { get; set; } = new();
    public TimeSpan ProcessingTime { get; set; }
}

public class ImportValidationError
{
    public int RowNumber { get; set; }
    public string ColumnName { get; set; } = string.Empty;
    public string ErrorMessage { get; set; } = string.Empty;
    public object? AttemptedValue { get; set; }
    public ValidationSeverity Severity { get; set; }
}

public enum ValidationSeverity
{
    Error,
    Warning
}

public class ExcelTemplate
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public byte[] Content { get; set; } = Array.Empty<byte>();
    public List<string> Instructions { get; set; } = new();
    public List<string> RequiredColumns { get; set; } = new();
    public List<string> OptionalColumns { get; set; } = new();
}

public enum ExcelTemplateType
{
    ASINImport,
    WorkflowDataImport,
    ClusterImport,
    PortfolioImport
}