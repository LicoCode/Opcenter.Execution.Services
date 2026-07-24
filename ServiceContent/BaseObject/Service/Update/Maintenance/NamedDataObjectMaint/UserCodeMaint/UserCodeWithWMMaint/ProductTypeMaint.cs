namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for ProductType.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class ProductTypeMaint : UserCodeWithWMMaint
    {
        public ProductTypeChanges? ObjectChanges { get; set; }

        public ProductTypeRef? ObjectToChange { get; set; }

    }
}
