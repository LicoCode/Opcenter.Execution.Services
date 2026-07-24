namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description A training plan defines a schedule of training requirements (certifications) and target dates for when employees should be trained on the listed requirement.  Training plans can also be used as components in larger training plans.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class TrainingPlanRef : NamedDataObject
    {
        public TrainingPlanRef(string Name) : base(Name){}
    }
}
