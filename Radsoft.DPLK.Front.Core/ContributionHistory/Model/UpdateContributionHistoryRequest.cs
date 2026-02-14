namespace Radsoft.DPLK.Front.Core.Model;

public class UpdateContributionHistoryOuterRequest
{
    public long Id { get; set; }
}

public class UpdateContributionHistoryRequest : UpdateContributionHistoryOuterRequest
{
    public Guid UserAccountId { get; set; }
}

public class UpdateContributionHistoryIndividuRequest : UpdateContributionHistoryRequest, IRequest<StatusResponse>
{

}

public class UpdateContributionHistoryGroupPicRequest : UpdateContributionHistoryRequest, IRequest<StatusResponse>
{

}

public class UpdateContributionHistoryGroupMemberRequest : UpdateContributionHistoryRequest, IRequest<StatusResponse>
{

}