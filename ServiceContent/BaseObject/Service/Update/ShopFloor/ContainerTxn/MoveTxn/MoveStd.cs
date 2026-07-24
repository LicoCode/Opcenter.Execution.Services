namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description This move transaction will adds the requirement that there is a path defined between the current step and the ToStep.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class MoveStd : MoveTxn
    {
        public MovePathRef? Path { get; set; }

    }
}
