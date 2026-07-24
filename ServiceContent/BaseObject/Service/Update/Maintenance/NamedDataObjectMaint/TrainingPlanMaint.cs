namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Employee Training Plan
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class TrainingPlanMaint : NamedDataObjectMaint
    {
        public TrainingPlanChanges? ObjectChanges { get; set; }

        public TrainingPlanRef? ObjectToChange { get; set; }

    }
}
