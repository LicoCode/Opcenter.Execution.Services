namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description The Combine transaction is used to merge one or more containers to a target container of the same container level.  The target container Qty is thereby increased by the quantity(ies) of the source container(s).  Note that a combine of quantity from a multilevel container structure to another multi-level structure is identical in effect to a disassociate and then an associate.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class Combine : ContainerTxn
    {
    }
}
