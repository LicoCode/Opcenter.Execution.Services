namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description A step is an individual tracking point within a workflow.  The list of steps is the primary data structure within a workflow.  Paths control the allowable movements between steps.Each Step contains zero or more Paths, which link to another Step. One Path at each Step is identified as the default Path.A Step normally represents an individual processing point in a workflow, where it references a Spec which in turn describes the work that is to be performed. A Step can reference another workflow, in which case the step represents a series of processing points.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public abstract class StepRef : NamedSubentity
    {
        public StepRef(string Name) : base(Name){}
    }
}
