namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description The workflow maintenance is used to modify a workflow and its steps, paths, path selectors and other sub entities.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class WorkflowMaint : BusinessProcessWorkflowMaint
    {
        public WorkflowChanges? ObjectChanges { get; set; }

        public WorkflowRef? ObjectToChange { get; set; }

    }
}
