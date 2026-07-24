namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Defines the properties of a printer label.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class PrinterLabelDefinitionRef : RevisionedObject
    {
        public PrinterLabelDefinitionRef(string Name, string Revision) : base(Name, Revision){}
        public PrinterLabelDefinitionRef(string Name) : base(Name){}
    }
}
