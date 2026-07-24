namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Defines the properties of a printer label.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class PrinterLabelDefinitionRef : RevisionedObject
    {
        public PrinterLabelDefinitionRef(string Name, string Revision) : base(Name, Revision){}
        public PrinterLabelDefinitionRef(string Name) : base(Name){}
    }
}
