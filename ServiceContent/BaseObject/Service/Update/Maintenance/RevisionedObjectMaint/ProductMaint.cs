namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Maint service for Product.
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class ProductMaint : RevisionedObjectMaint
    {
        public ProductChanges? ObjectChanges { get; set; }

        public ProductRef? ObjectToChange { get; set; }

    }
}
