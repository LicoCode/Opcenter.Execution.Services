namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description A training plan defines a schedule of training requirements (certifications) and target dates for when employees should be trained on the listed requirement.  Training plans can also be used as components in larger training plans.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class TrainingPlanRef : NamedDataObject
    {
        public TrainingPlanRef(string Name) : base(Name){}
    }
}
