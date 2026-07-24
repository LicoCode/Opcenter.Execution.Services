namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description SpecStepChanges
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class SpecStepChanges : StepChanges
    {
        public SpecStepRef? ObjectToChange { get; set; }

    }
}
