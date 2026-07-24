namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description WorkflowChanges
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class WorkflowChanges : BusinessProcessWorkflowChanges
    {
        public StepChanges? FirstStep { get; set; }

    }
}
