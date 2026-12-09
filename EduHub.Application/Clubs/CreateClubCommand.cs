
using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;

namespace EduHub.Application.Clubs;

public record CreateClubCommand(string Name, string Description);

public class CreateClubCommandHandler
{
    private const int MaxNameLength = 50;
    private readonly IClubRepository _repository;

    public CreateClubCommandHandler(IClubRepository repository)
    {
        _repository = repository;
    }

    public async Task<Club> HandleAsync(CreateClubCommand command, CancellationToken ct = default)
    {
        // TODO 4a: Kiểm tra tên CLB không được để trống
        if (string.IsNullOrWhiteSpace(command.Name))
        {
            throw new ArgumentException("Tên câu lạc bộ không được để trống.");
        }

        // TODO 4b: Kiểm tra tên CLB không vượt quá 50 ký tự
        if (command.Name.Length > MaxNameLength)
        {
            throw new ArgumentException($"Tên câu lạc bộ không được vượt quá {MaxNameLength} ký tự.");
        }

        // TODO 4c: Tạo CLB và lưu vào Repository
        var club = Club.Create(command.Name, command.Description);
        await _repository.AddAsync(club, ct);

        // TODO 4d: Trả về CLB vừa tạo
        return club;
    }
}
