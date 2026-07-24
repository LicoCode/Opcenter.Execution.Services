namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Shopfloor service to print container labels.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class PrintContainerLabel : PrintLabelTxn
    {
        public ContainerRef? Container { get; set; }

    }
}
