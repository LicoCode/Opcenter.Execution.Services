namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Used for changes to User Attributes on a Container
    ///    @Source Siemens Opcenter Execution
    ///    @author lichong
    public class ContainerAttrDetail : ServiceDetails
    {
        public string? AttributeValue { get; set; }

        public TrivialTypeEnum? DataType { get; set; }

        public bool? IsExpression { get; set; }

        public string? Name { get; set; }

    }
}
