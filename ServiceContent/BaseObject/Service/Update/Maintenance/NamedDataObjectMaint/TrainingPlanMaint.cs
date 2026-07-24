namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Employee Training Plan
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class TrainingPlanMaint : NamedDataObjectMaint
    {
        public TrainingPlanChanges? ObjectChanges { get; set; }

        public TrainingPlanRef? ObjectToChange { get; set; }

    }
}
