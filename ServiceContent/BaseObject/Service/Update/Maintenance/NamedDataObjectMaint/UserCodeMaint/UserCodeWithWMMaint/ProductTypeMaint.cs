namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for ProductType.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class ProductTypeMaint : UserCodeWithWMMaint
    {
        public ProductTypeChanges? ObjectChanges { get; set; }

        public ProductTypeRef? ObjectToChange { get; set; }

    }
}
