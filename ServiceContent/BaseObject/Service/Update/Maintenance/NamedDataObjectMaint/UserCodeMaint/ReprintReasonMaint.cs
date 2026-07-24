namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description The user code for reprint reason.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class ReprintReasonMaint : UserCodeMaint
    {
        public ReprintReasonChanges? ObjectChanges { get; set; }

        public ReprintReasonRef? ObjectToChange { get; set; }

    }
}
