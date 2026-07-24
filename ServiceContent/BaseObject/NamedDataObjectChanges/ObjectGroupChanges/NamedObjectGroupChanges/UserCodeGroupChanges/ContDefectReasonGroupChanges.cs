namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Changes CDO for ContainerDefectReasonGroup.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class ContDefectReasonGroupChanges : UserCodeGroupChanges
    {
        public ICollection<ContainerDefectReasonRef>? Entries { get; set; }

        public ICollection<ContainerDefectReasonGroupRef>? Groups { get; set; }

    }
}
