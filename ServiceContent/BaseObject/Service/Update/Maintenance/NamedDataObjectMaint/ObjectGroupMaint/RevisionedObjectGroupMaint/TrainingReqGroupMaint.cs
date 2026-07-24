namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description TrainingRequirement Group
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class TrainingReqGroupMaint : RevisionedObjectGroupMaint
    {
        public TrainingReqGroupChanges? ObjectChanges { get; set; }

        public TrainingReqGroupRef? ObjectToChange { get; set; }

    }
}
