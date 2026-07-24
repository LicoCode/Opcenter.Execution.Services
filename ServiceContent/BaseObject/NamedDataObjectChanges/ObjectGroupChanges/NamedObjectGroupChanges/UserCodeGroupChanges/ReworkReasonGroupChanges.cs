namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Changes CDO for ReworkReasonGroup.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class ReworkReasonGroupChanges : UserCodeGroupChanges
    {
        public ICollection<ReworkReasonRef>? Entries { get; set; }

        public ICollection<ReworkReasonGroupRef>? Groups { get; set; }

    }
}
