namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Performs maintenance on the ReturnDifferenceReason CDO instances
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class RemoveDifferenceReasonMaint : UserCodeMaint
    {
        public RemoveDifferenceReasonChanges? ObjectChanges { get; set; }

        public RemoveDifferenceReasonRef? ObjectToChange { get; set; }

    }
}
