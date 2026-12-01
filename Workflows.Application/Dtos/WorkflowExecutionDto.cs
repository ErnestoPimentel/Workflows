namespace Workflows.Application.Dtos;

using Workflows.Domain.Enums;

/// <summary>
/// Objeto de transferencia de datos que representa una instancia en ejecución o finalizada
/// de un flujo de trabajo, incluyendo su bloque actual y estado operativo.
/// </summary>
public sealed record WorkflowExecutionDto(
    Guid Id,
    Guid WorkflowVersionId,
    string WorkflowName,
    int VersionNumber,
    Guid CurrentBlockId,
    string CurrentBlockName,
    ExecutionStatus Status,
    DateTime StartedAt,
    DateTime? CompletedAt,
    string TriggeredByUserId,
    string ExecutionContextJson
);

/// <summary>
/// Objeto de transferencia de datos para iniciar una nueva instancia de ejecución
/// a partir de la versión publicada de un flujo de trabajo.
/// </summary>
public sealed record StartWorkflowExecutionDto(
    Guid WorkflowDefinitionId,
    string InitialContextJson
);

/// <summary>
/// Objeto de transferencia de datos para guardar la topología completa (bloques y conexiones)
/// de un flujo de trabajo desde el diseñador visual.
/// </summary>
public sealed record SaveWorkflowTopologyDto(
    Guid WorkflowDefinitionId,
    IReadOnlyList<SaveWorkflowBlockDto> Blocks,
    IReadOnlyList<SaveWorkflowConnectionDto> Connections
);

/// <summary>
/// Objeto de transferencia de datos que encapsula el resultado de la validación estructural
/// de un flujo de trabajo antes de su publicación.
/// </summary>
public sealed record WorkflowValidationResultDto(
    bool IsValid,
    IReadOnlyList<string> Errors
);
