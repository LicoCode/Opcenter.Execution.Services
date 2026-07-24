namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maintains the IssueDifferenceReason codes
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class IssueDifferenceReasonMaint : UserCodeMaint
    {
        public IssueDifferenceReasonChanges? ObjectChanges { get; set; }

        public IssueDifferenceReasonRef? ObjectToChange { get; set; }

    }
}
