
using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;

namespace EduHub.Infrastructure.Repositories;

/// <summary>
/// Kho CLB lưu tạm trong bộ nhớ — dùng cho Chương 3 khi chưa có database.
/// Chương 4 sẽ thay bằng bản dùng EF Core và PostgreSQL.
/// </summary>
public class InMemoryClubRepository : IClubRepository
{
    // Lưu danh sách câu lạc bộ trong bộ nhớ
    private static readonly List<Club> _clubs = new();

    // TODO 1a: Lấy toàn bộ danh sách CLB
    public Task<IEnumerable<Club>> GetAllAsync(CancellationToken ct = default)
    {
        IEnumerable<Club> result = _clubs.ToList();
        return Task.FromResult(result);
    }

    // TODO 1b: Tìm CLB theo Id
    public Task<Club?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var club = _clubs.FirstOrDefault(c => c.Id == id);
        return Task.FromResult(club);
    }

    // TODO 1c: Thêm CLB mới
    public Task AddAsync(Club club, CancellationToken ct = default)
    {
        _clubs.Add(club);
        return Task.CompletedTask;
    }

    // TODO 1d: Cập nhật CLB
    public Task UpdateAsync(Club club, CancellationToken ct = default)
    {
        var index = _clubs.FindIndex(c => c.Id == club.Id);

        if (index == -1)
        {
            throw new KeyNotFoundException(
                $"Không tìm thấy câu lạc bộ có Id: {club.Id}");
        }

        _clubs[index] = club;
        return Task.CompletedTask;
    }

    // TODO 1e: Xóa CLB
    public Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var club = _clubs.FirstOrDefault(c => c.Id == id);

        if (club == null)
        {
            throw new KeyNotFoundException(
                $"Không tìm thấy câu lạc bộ có Id: {id}");
        }

        _clubs.Remove(club);
        return Task.CompletedTask;
    }
}
