namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description User codes are most often used to define loss reasons through selection lists for data entry fields. InSite provides several user codes such as Bonus Reason and Loss Reason. User Defined Codes are used to allow each customer to specify a list of allowable values for a specific field. In many cases a User Defined Code will merely consist of a Name and Description with no additional attributes. They may also include additional attributes, typically used for additional validations.The name for each Code must be unique within its type. This value is used as an alternate key for lookup-up, data entry and validation.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public abstract class UserCodeRef : NamedDataObject
    {
        public UserCodeRef(string Name) : base(Name){}
    }
}
