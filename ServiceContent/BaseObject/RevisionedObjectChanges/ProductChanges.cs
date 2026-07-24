namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Changes CDO for Product.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class ProductChanges : RevisionedObjectChanges
    {
        public BOMRef? BOM { get; set; }

        public CustomerRef? Customer { get; set; }

        public ProductFamilyRef? ProductFamily { get; set; }

        public ProductTypeRef? ProductType { get; set; }

        public WorkflowRef? Workflow { get; set; }

    }
}
