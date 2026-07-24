namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description A Workflow defines the route and processing required for a process, A Workflow is a collection of Steps that are linked by Paths, Steps reference either other Workflows or Specs
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public abstract class BusinessProcessWorkflowChanges : RevisionedObjectChanges
    {
        public ICollection<StepChanges>? Steps { get; set; }

    }
}
