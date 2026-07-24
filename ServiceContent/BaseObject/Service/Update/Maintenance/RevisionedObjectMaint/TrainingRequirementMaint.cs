namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Definition of the training required before a user is allowed to perform a specific task
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class TrainingRequirementMaint : RevisionedObjectMaint
    {
        public TrainingRequirementChanges? ObjectChanges { get; set; }

        public TrainingRequirementRef? ObjectToChange { get; set; }

    }
}
