namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description ERP Manufaturing Order type.  Several different values that can appear here include: "Standard", "Rework", "Test Run", etc
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class OrderTypeMaint : UserCodeMaint
    {
        public OrderTypeChanges? ObjectChanges { get; set; }

        public OrderTypeRef? ObjectToChange { get; set; }

    }
}
