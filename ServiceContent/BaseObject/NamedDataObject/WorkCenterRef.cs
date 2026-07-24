namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description A work center is typically an area where work of a similar nature is performed.  A work Center contains zero or more operations.The work center is the component through which scheduling is performed through InSite. Scheduling can be conducted according to either employees or resources.  A work center may have multiple operations if the operations are sharing employees, resources, or both. For example, an operation called Grind and an operation called Polish both use the same resources so they point to the same work center for scheduling purposes. There can also be one operation to one work center.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class WorkCenterRef : NamedDataObject
    {
        public WorkCenterRef(string Name) : base(Name){}
    }
}
