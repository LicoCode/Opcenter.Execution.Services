namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Changes CDO for BonusReasonGroup.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class BonusReasonGroupChanges : UserCodeGroupChanges
    {
        public ICollection<BonusReasonRef>? Entries { get; set; }

        public ICollection<BonusReasonGroupRef>? Groups { get; set; }

    }
}
