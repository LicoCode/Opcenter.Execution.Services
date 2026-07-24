namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description ERP Routes are the closest ERP concept to an InSite workflow.  The ERPRoute object in InSite is meant to be a mirror of the route definitions in the ERP, where the definition stored in the ERP is the "master" and the InSite ERPRoute is populated via LiveConnect.  The ERPRoute is used to be able to relate InSite Moves and ComponentIssues to the ERPStep where the transaction occurred.  Steps in an ERP route are usually defined at a more summarized level than is true for steps in an InSite workflow.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class ERPRouteRef : RevisionedObject
    {
        public ERPRouteRef(string Name, string Revision) : base(Name, Revision){}
        public ERPRouteRef(string Name) : base(Name){}
    }
}
