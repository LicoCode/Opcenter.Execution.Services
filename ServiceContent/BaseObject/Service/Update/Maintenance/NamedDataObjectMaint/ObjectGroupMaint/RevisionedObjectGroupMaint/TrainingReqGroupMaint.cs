namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description TrainingRequirement Group
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class TrainingReqGroupMaint : RevisionedObjectGroupMaint
    {
        public TrainingReqGroupChanges? ObjectChanges { get; set; }

        public TrainingReqGroupRef? ObjectToChange { get; set; }

    }
}
