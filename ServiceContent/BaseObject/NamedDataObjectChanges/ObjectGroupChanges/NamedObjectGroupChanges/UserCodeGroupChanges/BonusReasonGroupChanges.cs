namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Changes CDO for BonusReasonGroup.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class BonusReasonGroupChanges : UserCodeGroupChanges
    {
        public ICollection<BonusReasonRef>? Entries { get; set; }

        public ICollection<BonusReasonGroupRef>? Groups { get; set; }

    }
}
