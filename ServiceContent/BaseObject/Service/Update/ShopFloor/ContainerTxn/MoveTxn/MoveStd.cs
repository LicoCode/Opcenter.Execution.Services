namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description This move transaction will adds the requirement that there is a path defined between the current step and the ToStep.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class MoveStd : MoveTxn
    {
        public MovePathRef? Path { get; set; }

    }
}
