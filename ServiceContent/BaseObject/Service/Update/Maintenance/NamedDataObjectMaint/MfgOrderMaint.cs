namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for MfgOrder.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class MfgOrderMaint : NamedDataObjectMaint
    {
        public MfgOrderChanges? ObjectChanges { get; set; }

        public MfgOrderRef? ObjectToChange { get; set; }

    }
}
