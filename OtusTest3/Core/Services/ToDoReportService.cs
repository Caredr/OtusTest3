using OtusTest3.Core.DataAccess;
using OtusTest3.Core.Entities;
using OtusTest3.Core.Infrastructure.DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OtusTest3.Core.Services
{
    internal class ToDoReportService : IToDoReportService
    {
        private readonly IToDoRepository _iToDoRepository;
        public ToDoReportService(IToDoRepository inMemoryToDoRepository)
        {
            _iToDoRepository = inMemoryToDoRepository;
        }
        public async Task<(int total, int completed, int active, DateTime generatedAt)>  GetUserStats(Guid userId, CancellationToken ct)
        {
            // Берём все задачи пользователя (и активные, и завершённые)
            var items = await _iToDoRepository.GetAllByUserId(userId, ct);
            int total = items.Count;
            int completed = items.Count(i => i.State == ToDoItemState.Completed);
            int active = total - completed;
            DateTime generatedAt = DateTime.UtcNow;
            return (total, completed, active, generatedAt);
        }
    }
}
