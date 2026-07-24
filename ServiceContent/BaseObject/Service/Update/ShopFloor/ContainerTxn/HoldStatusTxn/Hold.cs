namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Is a service used to put the container and its ancestors on hold.  Held Containers cannot undergo normal processing (such transactions as MoveIn, Thruput, ChangeQty, Move, etc.).  Transaction that can occur on held containers include to release, collect data, split, disassociate, and change attribute.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class Hold : HoldStatusTxn
    {
    }
}
