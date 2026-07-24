namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Buy reason group
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class BuyReasonGroupMaint : UserCodeGroupMaint
    {
        public BuyReasonGroupChanges? ObjectChanges { get; set; }

        public BuyReasonGroupRef? ObjectToChange { get; set; }

    }
}
