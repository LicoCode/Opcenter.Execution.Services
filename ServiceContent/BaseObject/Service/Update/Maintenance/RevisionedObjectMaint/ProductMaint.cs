namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for Product.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class ProductMaint : RevisionedObjectMaint
    {
        public ProductChanges? ObjectChanges { get; set; }

        public ProductRef? ObjectToChange { get; set; }

    }
}
