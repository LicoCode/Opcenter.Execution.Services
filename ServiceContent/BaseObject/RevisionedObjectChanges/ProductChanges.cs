namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Changes CDO for Product.
    ///    @Source Siemens Opcenter Execution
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
