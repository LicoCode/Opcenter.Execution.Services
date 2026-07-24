namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Performs maintenance on the ReturnReason CDO instances
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class RemovalReasonMaint : UserCodeMaint
    {
        public RemovalReasonChanges? ObjectChanges { get; set; }

        public RemovalReasonRef? ObjectToChange { get; set; }

    }
}
