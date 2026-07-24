namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Standalone services provided to print Container and NCR labels.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class PrintLabelTxn : ShopFloor
    {
        public int? LabelCount { get; set; }

        public PrinterLabelDefinitionRef? PrinterLabelDefinition { get; set; }

    }
}
