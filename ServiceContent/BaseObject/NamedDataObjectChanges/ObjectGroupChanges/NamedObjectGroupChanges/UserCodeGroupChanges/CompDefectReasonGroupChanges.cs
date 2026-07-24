namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Changes CDO for ComponentDefectReasonGroup.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class CompDefectReasonGroupChanges : UserCodeGroupChanges
    {
        public ICollection<ComponentDefectReasonRef>? Entries { get; set; }

        public ICollection<ComponentDefectReasonGroupRef>? Groups { get; set; }

    }
}
