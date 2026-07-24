namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Sell reason group maint
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class SellReasonGroupMaint : UserCodeGroupMaint
    {
        public SellReasonGroupChanges? ObjectChanges { get; set; }

        public SellReasonGroupRef? ObjectToChange { get; set; }

    }
}
