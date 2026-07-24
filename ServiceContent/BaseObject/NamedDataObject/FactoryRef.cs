namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description A Factory often represent a physical or logical plant. A Factory can be any division, department, section, or group that is separated for accounting and reporting purposes. A Factory often represents a physical manufacturing building. 
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class FactoryRef : NamedDataObject
    {
        public FactoryRef(string Name) : base(Name){}
    }
}
