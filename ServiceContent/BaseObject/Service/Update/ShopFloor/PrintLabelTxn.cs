namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Standalone services provided to print Container and NCR labels.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class PrintLabelTxn : ShopFloor
    {
        public int? LabelCount { get; set; }

        public PrinterLabelDefinitionRef? PrinterLabelDefinition { get; set; }

    }
}
