
using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;

namespace EduHub.Application.Clubs;

public record GetClubsQuery;

public class GetClubsQueryHandler
{
    private readonly IClubRepository _repository;

    public GetClubsQueryHandler(IClubRepository repository)
    {
        _repository = repository;
    }

    public Task<IEnumerable<Club>> HandleAsync(GetClubsQuery query, CancellationToken ct = default)
    {
        // TODO 2: gọi repository để lấy danh sách CLB
        return _repository.GetAllAsync(ct);
    }
}
