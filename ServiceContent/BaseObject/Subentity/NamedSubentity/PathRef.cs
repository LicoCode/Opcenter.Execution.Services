namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description A Path defines an allowable (Standard) move from one Step to another within a Workflow. Each Step contains zero or more (outbound) Paths. Only one of the Paths is the default Path, all others are alternate paths. If a Step contains any Paths, one must be the default. The default Route for a Workflow is determined by traversing through the Steps, starting at the first Step (defined in the workflow), using the default Path for each.Paths are referenced by name or by Id. Path names are unique within the context of their Step.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public abstract class PathRef : NamedSubentity
    {
        public PathRef(string Name) : base(Name){}
    }
}
