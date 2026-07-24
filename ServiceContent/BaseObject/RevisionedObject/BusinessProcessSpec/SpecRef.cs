namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description A specification (Spec) describes the processing that takes place at a Step within a Workflow. It references many other Modeling components including an Operation, Setup, Data Collection Definitions and Resources. Specs also include detailed scheduling and processing parameter information. A Spec is referenced (used) by a Step within a Workflow. Many Workflow Steps can use one Spec.A Spec is used to define the processing that is to be performed. An Operation is used to define (rules for) the flow or movement of Material through the Factory.See the Operation Definition for Scheduling Details information.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class SpecRef : BusinessProcessSpecRef
    {
        public SpecRef(string Name, string Revision) : base(Name, Revision){}
        public SpecRef(string Name) : base(Name){}
    }
}
