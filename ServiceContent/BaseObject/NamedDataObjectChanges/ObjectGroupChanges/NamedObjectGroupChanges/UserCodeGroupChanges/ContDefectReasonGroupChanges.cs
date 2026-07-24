namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Changes CDO for ContainerDefectReasonGroup.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class ContDefectReasonGroupChanges : UserCodeGroupChanges
    {
        public ICollection<ContainerDefectReasonRef>? Entries { get; set; }

        public ICollection<ContainerDefectReasonGroupRef>? Groups { get; set; }

    }
}
