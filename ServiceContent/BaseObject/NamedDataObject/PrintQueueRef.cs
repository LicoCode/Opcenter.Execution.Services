namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Printers InSite can use to print labels.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class PrintQueueRef : NamedDataObject
    {
        public PrintQueueRef(string Name) : base(Name){}
    }
}
