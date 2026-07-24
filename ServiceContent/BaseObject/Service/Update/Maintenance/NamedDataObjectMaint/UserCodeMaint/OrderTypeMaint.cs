namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description ERP Manufaturing Order type.  Several different values that can appear here include: "Standard", "Rework", "Test Run", etc
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class OrderTypeMaint : UserCodeMaint
    {
        public OrderTypeChanges? ObjectChanges { get; set; }

        public OrderTypeRef? ObjectToChange { get; set; }

    }
}
