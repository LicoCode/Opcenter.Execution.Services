namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for MfgOrder.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class MfgOrderMaint : NamedDataObjectMaint
    {
        public MfgOrderChanges? ObjectChanges { get; set; }

        public MfgOrderRef? ObjectToChange { get; set; }

    }
}
