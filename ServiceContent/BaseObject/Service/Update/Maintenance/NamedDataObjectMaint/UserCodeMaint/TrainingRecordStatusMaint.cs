namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Status codes for the Employee Training Records
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class TrainingRecordStatusMaint : UserCodeMaint
    {
        public TrainingRecordStatusChanges? ObjectChanges { get; set; }

        public TrainingRecordStatusRef? ObjectToChange { get; set; }

    }
}
