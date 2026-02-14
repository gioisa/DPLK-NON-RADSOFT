namespace Radsoft.DPLK.Front.Core.Model;

public class UpdateFundPositionOuterRequest
{
    public long Id { get; set; }
}

public class UpdateFundPositionRequest : UpdateFundPositionOuterRequest
{
    public Guid UserAccountId { get; set; }
}

public class UpdateFundPositionIndividuRequest : UpdateFundPositionRequest, IRequest<StatusResponse>
{

}

public class UpdateFundPositionGroupPicRequest : UpdateFundPositionRequest, IRequest<StatusResponse>
{

}

public class UpdateFundPositionGroupMemberRequest : UpdateFundPositionRequest, IRequest<StatusResponse>
{

}
