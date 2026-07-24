namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description The idea behind a Bill is that manufactured products are built using  an enumerated, and well defined list of raw materials and sub-assemblies. These are called Material Lists. A Bill CDO allows a collection of Material Lists to be created.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public abstract class BillRef : RevisionedObject
    {
        public BillRef(string Name, string Revision) : base(Name, Revision){}
        public BillRef(string Name) : base(Name){}
    }
}
