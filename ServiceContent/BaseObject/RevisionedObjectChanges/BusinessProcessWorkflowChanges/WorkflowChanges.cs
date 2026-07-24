namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description WorkflowChanges
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class WorkflowChanges : BusinessProcessWorkflowChanges
    {
        public StepChanges? FirstStep { get; set; }

    }
}
