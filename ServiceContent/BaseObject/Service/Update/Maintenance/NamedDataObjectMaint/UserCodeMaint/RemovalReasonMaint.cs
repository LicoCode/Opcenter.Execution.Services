namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Performs maintenance on the ReturnReason CDO instances
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class RemovalReasonMaint : UserCodeMaint
    {
        public RemovalReasonChanges? ObjectChanges { get; set; }

        public RemovalReasonRef? ObjectToChange { get; set; }

    }
}
