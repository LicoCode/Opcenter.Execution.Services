namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description The user code for reprint reason.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class ReprintReasonMaint : UserCodeMaint
    {
        public ReprintReasonChanges? ObjectChanges { get; set; }

        public ReprintReasonRef? ObjectToChange { get; set; }

    }
}
