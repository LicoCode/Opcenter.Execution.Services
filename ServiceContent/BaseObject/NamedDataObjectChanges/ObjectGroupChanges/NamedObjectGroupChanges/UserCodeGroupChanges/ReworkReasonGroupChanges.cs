namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Changes CDO for ReworkReasonGroup.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class ReworkReasonGroupChanges : UserCodeGroupChanges
    {
        public ICollection<ReworkReasonRef>? Entries { get; set; }

        public ICollection<ReworkReasonGroupRef>? Groups { get; set; }

    }
}
