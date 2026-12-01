namespace Workflows.Application.Interfaces;

using Workflows.Application.Dtos;

/// <summary>
/// Contrato del motor principal de flujos de trabajo. Centraliza la gestión de definiciones,
/// versionamiento, validación estructural, ejecución dinámica, tareas y aprobaciones.
/// </summary>
public interface IWorkflowEngineService
{
    WorkflowDto? GetWorkflowById(Guid id);
    Task<WorkflowDto?> GetWorkflowByIdAsync(Guid id, CancellationToken cancellationToken = default);

    IReadOnlyList<WorkflowDto> GetAllWorkflows();
    Task<IReadOnlyList<WorkflowDto>> GetAllWorkflowsAsync(CancellationToken cancellationToken = default);

    IQueryable<WorkflowDto> QueryWorkflows();

    Task<WorkflowDto> CreateWorkflowAsync(CreateWorkflowDto dto, string performedByUserId, CancellationToken cancellationToken = default);
    Task<WorkflowDto> UpdateWorkflowAsync(UpdateWorkflowDto dto, string performedByUserId, CancellationToken cancellationToken = default);
    Task DeleteWorkflowAsync(Guid id, string performedByUserId, CancellationToken cancellationToken = default);

    Task<WorkflowVersionDto?> GetWorkflowVersionAsync(Guid versionId, CancellationToken cancellationToken = default);
    Task<WorkflowVersionDto?> GetLatestWorkflowVersionAsync(Guid workflowDefinitionId, CancellationToken cancellationToken = default);
    Task<WorkflowVersionDto> SaveDraftVersionAsync(SaveWorkflowTopologyDto dto, string performedByUserId, CancellationToken cancellationToken = default);
    Task<WorkflowValidationResultDto> ValidateWorkflowVersionAsync(Guid versionId, CancellationToken cancellationToken = default);
    Task<WorkflowVersionDto> PublishWorkflowVersionAsync(Guid versionId, string performedByUserId, CancellationToken cancellationToken = default);

    Task<WorkflowExecutionDto> StartExecutionAsync(StartWorkflowExecutionDto dto, string triggeredByUserId, CancellationToken cancellationToken = default);
    Task<WorkflowExecutionDto?> GetExecutionByIdAsync(Guid executionId, CancellationToken cancellationToken = default);
    IQueryable<WorkflowExecutionDto> QueryExecutions();
    Task CancelExecutionAsync(Guid executionId, string performedByUserId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TaskDto>> GetUserTasksAsync(Guid userId, CancellationToken cancellationToken = default);
    Task CompleteTaskAsync(CompleteTaskDto dto, string performedByUserId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ApprovalDto>> GetUserApprovalsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task RespondApprovalAsync(RespondApprovalDto dto, string performedByUserId, CancellationToken cancellationToken = default);
}