namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description GetMaintenanceStatuses
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class GetMaintenanceStatuses : Inquiry
    {
        public bool? NoState { get; set; }

        public bool? PastDue { get; set; }

        public ResourceRef? Resource { get; set; }

        public bool? WithinTolerance { get; set; }

        public bool? WithinWarning { get; set; }

    }
}
