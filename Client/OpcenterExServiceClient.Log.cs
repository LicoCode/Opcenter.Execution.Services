using Microsoft.Extensions.Logging;

namespace Opcenter.Execution.Services.Client
{
    public partial class OpcenterExServiceClient
    {
        [LoggerMessage(Level = LogLevel.Warning, Message = "Camstar connectivity check failed. host={Host} port={Port}")]
        private partial void LogConnectivityCheckFailed(Exception ex, string host, int port);

        [LoggerMessage(Level = LogLevel.Information, Message = "Connecting to Opcenter Execution Server. host={Host} port={Port}")]
        private partial void LogConnecting(string host, int port);

        [LoggerMessage(Level = LogLevel.Information, Message = "Connected to Opcenter Execution Server.")]
        private partial void LogConnected();

        [LoggerMessage(Level = LogLevel.Information, Message = "Creating Opcenter Execution Server session. username={Username} sessionName={SessionName}")]
        private partial void LogCreatingSession(string username, string sessionName);

        [LoggerMessage(Level = LogLevel.Information, Message = "Created Opcenter Execution Server session.")]
        private partial void LogCreatedSession();

        [LoggerMessage(Level = LogLevel.Error, Message = "Failed to initialize connection.")]
        private partial void LogFailedToInitializeConnection(Exception ex);

        [LoggerMessage(Level = LogLevel.Debug, Message = "Reusing session already bound on this client. sessionName={SessionName}")]
        private partial void LogReusingBoundSession(string sessionName);

        [LoggerMessage(Level = LogLevel.Information, Message = "Reusing existing Opcenter session. sessionName={SessionName}")]
        private partial void LogReusingExistingSession(string sessionName);

        [LoggerMessage(Level = LogLevel.Error, Message = "Failed to initialize session.")]
        private partial void LogFailedToInitializeSession(Exception ex);

        [LoggerMessage(Level = LogLevel.Error, Message = "Service execution failed. serviceName={ServiceName}")]
        private partial void LogServiceExecutionFailed(Exception ex, string serviceName);

        [LoggerMessage(Level = LogLevel.Error, Message = "{Message}")]
        private partial void LogHandleException(Exception ex, string message);

        [LoggerMessage(Level = LogLevel.Error, Message = "Service execution failed. errorMessage={ErrorMessage}")]
        private partial void LogServiceExecutionFailedErrorMessage(string errorMessage);

        [LoggerMessage(Level = LogLevel.Information, Message = "Service executed successfully. result={Result}")]
        private partial void LogServiceExecutedSuccessfully(string result);

        [LoggerMessage(Level = LogLevel.Information, Message = "Delete start. serviceName={ServiceName}")]
        private partial void LogDeleteStart(string serviceName);

        [LoggerMessage(Level = LogLevel.Error, Message = "Delete failed. serviceName={ServiceName} errorMessage={ErrorMessage}")]
        private partial void LogDeleteFailed(string serviceName, string errorMessage);

        [LoggerMessage(Level = LogLevel.Information, Message = "Delete succeeded. serviceName={ServiceName} result={Result}")]
        private partial void LogDeleteSucceeded(string serviceName, string result);

        [LoggerMessage(Level = LogLevel.Information, Message = "Submit start. serviceName={ServiceName}")]
        private partial void LogSubmitStart(string serviceName);

        [LoggerMessage(Level = LogLevel.Debug, Message = "Created document and service. serviceName={ServiceName}")]
        private partial void LogCreatedDocumentAndService(string serviceName);

        [LoggerMessage(Level = LogLevel.Debug, Message = "Executing RevisionedObjectMaint sync. serviceName={ServiceName}")]
        private partial void LogExecutingRevisionedObjectMaintSync(string serviceName);

        [LoggerMessage(Level = LogLevel.Debug, Message = "Executing NamedDataObjectMaint sync. serviceName={ServiceName}")]
        private partial void LogExecutingNamedDataObjectMaintSync(string serviceName);

        [LoggerMessage(Level = LogLevel.Debug, Message = "Building input data. serviceName={ServiceName}")]
        private partial void LogBuildingInputData(string serviceName);

        [LoggerMessage(Level = LogLevel.Information, Message = "Submitting service. serviceName={ServiceName}")]
        private partial void LogSubmittingService(string serviceName);

        [LoggerMessage(Level = LogLevel.Error, Message = "Service execution failed. serviceName={ServiceName} errorMessage={ErrorMessage}")]
        private partial void LogServiceExecutionFailedWithService(string serviceName, string errorMessage);

        [LoggerMessage(Level = LogLevel.Information, Message = "Service execution succeeded. serviceName={ServiceName} result={Result}")]
        private partial void LogServiceExecutionSucceeded(string serviceName, string result);

        [LoggerMessage(Level = LogLevel.Information, Message = "RequestSelectionValues start. serviceName={ServiceName} fieldName={FieldName}")]
        private partial void LogRequestSelectionValuesStart(string serviceName, string fieldName);

        [LoggerMessage(Level = LogLevel.Debug, Message = "Executing event. eventName={EventName} serviceName={ServiceName}")]
        private partial void LogExecutingEvent(string eventName, string serviceName);

        [LoggerMessage(Level = LogLevel.Information, Message = "Submitting RequestSelectionValues. serviceName={ServiceName} fieldName={FieldName}")]
        private partial void LogSubmittingRequestSelectionValues(string serviceName, string fieldName);

        [LoggerMessage(Level = LogLevel.Error, Message = "RequestSelectionValues failed. serviceName={ServiceName} fieldName={FieldName} errorMessage={ErrorMessage}")]
        private partial void LogRequestSelectionValuesFailed(string serviceName, string fieldName, string errorMessage);

        [LoggerMessage(Level = LogLevel.Information, Message = "RequestSelectionValues succeeded. serviceName={ServiceName} fieldName={FieldName}")]
        private partial void LogRequestSelectionValuesSucceeded(string serviceName, string fieldName);

        [LoggerMessage(Level = LogLevel.Error, Message = "RequestSelectionValues failed. serviceName={ServiceName} fieldName={FieldName}")]
        private partial void LogRequestSelectionValuesFailedException(Exception ex, string serviceName, string fieldName);

        [LoggerMessage(Level = LogLevel.Information, Message = "WorkflowMaint create start. workflowName={WorkflowName} revision={Revision}")]
        private partial void LogWorkflowMaintCreateStart(string workflowName, string revision);

        [LoggerMessage(Level = LogLevel.Information, Message = "Submitting WorkflowMaint. workflowName={WorkflowName}")]
        private partial void LogSubmittingWorkflowMaint(string workflowName);

        [LoggerMessage(Level = LogLevel.Error, Message = "WorkflowMaint failed. workflowName={WorkflowName} errorMessage={ErrorMessage}")]
        private partial void LogWorkflowMaintFailed(string workflowName, string errorMessage);

        [LoggerMessage(Level = LogLevel.Information, Message = "WorkflowMaint succeeded. workflowName={WorkflowName} result={Result}")]
        private partial void LogWorkflowMaintSucceeded(string workflowName, string result);
    }
}
