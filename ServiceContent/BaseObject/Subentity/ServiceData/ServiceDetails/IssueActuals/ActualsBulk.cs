namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Used for Bulk Container IssuesDo not decrement the qty for RecipeIssues where the UOM's don't match
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class ActualsBulk : IssueActuals
    {
        public ContainerRef? FromContainer { get; set; }

    }
}
