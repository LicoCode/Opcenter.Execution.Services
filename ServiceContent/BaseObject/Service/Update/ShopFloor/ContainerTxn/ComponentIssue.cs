namespace Opcenter.Execution.Services.ServiceContent
{
    ///    @Description Component Issue is used to select and (optionally) track which raw material lots or subassemblies were used at a particular manufacturing step. The correct components to issue and the proper quantities are indicated by the Material List CDO collection of the Bill of Material. Another variation of component issue is an issue from “floor-stock”. In this case, material is decremented against a location or bin not a container. InSite should support both material issues as defined in a Bill structure ( Bill Control condition ) as well as material issues that are not specified in a predefined  BOM ( Non-Bill Control condition ). 
    ///    @notice This wrapper relies on Siemens Opcenter Execution runtime environment. Do not use without valid Opcenter license.
    ///    @author lichong
    public class ComponentIssue : ContainerTxn
    {
        public ICollection<IssueDetails>? ServiceDetails { get; set; }

    }
}
