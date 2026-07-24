namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Changes CDO for LossReasonGroup.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class LossReasonGroupChanges : UserCodeGroupChanges
    {
        public ICollection<LossReasonRef>? Entries { get; set; }

        public ICollection<LossReasonGroupRef>? Groups { get; set; }

    }
}
