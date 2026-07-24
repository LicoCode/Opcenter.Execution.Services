namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Changes CDO for ComponentDefectReasonGroup.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class CompDefectReasonGroupChanges : UserCodeGroupChanges
    {
        public ICollection<ComponentDefectReasonRef>? Entries { get; set; }

        public ICollection<ComponentDefectReasonGroupRef>? Groups { get; set; }

    }
}
