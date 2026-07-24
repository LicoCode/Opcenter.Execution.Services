namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Status codes for the Employee Training Records
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class TrainingRecordStatusMaint : UserCodeMaint
    {
        public TrainingRecordStatusChanges? ObjectChanges { get; set; }

        public TrainingRecordStatusRef? ObjectToChange { get; set; }

    }
}
