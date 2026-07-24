namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description ERP Manufaturing Order type.  Several different values that can appear here include: "Standard", "Rework", "Test Run", etc
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class OrderTypeRef : UserCodeRef
    {
        public OrderTypeRef(string Name) : base(Name){}
    }
}
