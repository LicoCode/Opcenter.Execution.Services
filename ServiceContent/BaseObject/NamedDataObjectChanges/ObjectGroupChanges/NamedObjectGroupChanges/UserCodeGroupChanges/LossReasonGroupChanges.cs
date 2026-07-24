namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Changes CDO for LossReasonGroup.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class LossReasonGroupChanges : UserCodeGroupChanges
    {
        public ICollection<LossReasonRef>? Entries { get; set; }

        public ICollection<LossReasonGroupRef>? Groups { get; set; }

    }
}
