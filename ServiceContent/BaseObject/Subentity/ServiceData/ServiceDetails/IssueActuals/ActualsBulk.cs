namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Used for Bulk Container IssuesDo not decrement the qty for RecipeIssues where the UOM's don't match
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class ActualsBulk : IssueActuals
    {
        public ContainerRef? FromContainer { get; set; }

    }
}
