namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description History Summary object for a Container or Resource Update Service.  One ServiceHistorySummary will be created for every Container or Resource update transaction. The ServiceHistorySummary object and its associated HistoryDetails subentity lists (if necessary) will contain all the history information needed for the service that is not already contained in the HistoryMainline object.
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public abstract class ServiceHistorySummary : HistoryDetails
    {
    }
}
