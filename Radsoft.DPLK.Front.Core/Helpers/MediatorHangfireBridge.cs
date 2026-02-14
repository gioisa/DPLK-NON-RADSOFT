using MediatR;
using System.ComponentModel;

namespace Radsoft.DPLK.Front.Core.Helpers;

public class MediatorHangfireBridge
{
    #region Field and Constructor
    private readonly IMediator _Mediator;

    public MediatorHangfireBridge(IMediator mediator)
    {
        _Mediator = mediator;
    }
    #endregion

    [DisplayName("{0}")]
    public async Task Send(string jobName, IBaseRequest request, CancellationToken cancellationToken = default)
    {
        await _Mediator.Send(request, cancellationToken);
    }
}
