namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Shopfloor service to print container labels.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class PrintContainerLabel : PrintLabelTxn
    {
        public ContainerRef? Container { get; set; }

    }
}
