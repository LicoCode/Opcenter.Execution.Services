namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Buy reason group
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class BuyReasonGroupChanges : UserCodeGroupChanges
    {
        public ICollection<BuyReasonRef>? Entries { get; set; }

        public ICollection<BuyReasonGroupRef>? Groups { get; set; }

    }
}
