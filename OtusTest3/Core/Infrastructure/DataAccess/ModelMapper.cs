using OtusTest3.Core.DataAccess.Models;
using OtusTest3.Core.Entities;


namespace OtusTest3.Core.Infrastructure.DataAccess
{
    internal static class ModelMapper
    {
        public static ToDoUser MapFromModel(ToDoUserModel model)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));

            return new ToDoUser
            {
                UserId = model.UserId,
                TelegramUserName = model.TelegramUserName,
                RegisteredAt = model.RegisteredAt,
                TelegramUserId = model.TelegramUserId
            };
        }

        public static ToDoUserModel MapToModel(ToDoUser entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            return new ToDoUserModel
            {
                UserId = entity.UserId,
                TelegramUserName = entity.TelegramUserName,
                RegisteredAt = entity.RegisteredAt,
                TelegramUserId = entity.TelegramUserId
            };
        }

        public static ToDoItem MapFromModel(ToDoItemModel model)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));

            return new ToDoItem
            {
                Id = model.Id,
                Name = model.Name,
                CreatedAt = model.CreatedAt,
                State = (ToDoItemState)model.State,
                StateChangedAt = model.StateChangedAt,
                Deadline = model.DeadLine,
                // Связь может отсутствовать (задача «без списка») — не падаем, а отдаём null
                User = model.User is null ? null : MapFromModel(model.User),
                List = model.List is null ? null : MapFromModel(model.List)
            };
        }

        public static ToDoItemModel MapToModel(ToDoItem entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            return new ToDoItemModel
            {
                Id = entity.Id,
                Name = entity.Name,
                CreatedAt = entity.CreatedAt,
                State = entity.State,   // ПОПРАВКА: одно преобразование
                StateChangedAt = entity.StateChangedAt,
                DeadLine = entity.Deadline,
                // Внешние ключи обязательно проставляем явно — LinqToDB при InsertAsync
                // не выводит FK из навигационных свойств, иначе в БД уходили бы Guid.Empty/null
                // и нарушался бы констрейнт fk_todoitem_user / fk_todoitem_list.
                UserId = entity.User?.UserId ?? Guid.Empty,
                ListId = entity.List?.Id,
                User = entity.User is null ? null : MapToModel(entity.User),
                List = entity.List is null ? null : MapToModel(entity.List)
            };
        }

        public static ToDoList MapFromModel(ToDoListModel model)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));

            return new ToDoList
            {
                Id = model.Id,
                Name = model.Name,
                CreatedAt = model.CreatedAt,
                UserId = model.UserId,
                User = model.User is null ? null : MapFromModel(model.User)
            };
        }

        public static ToDoListModel MapToModel(ToDoList entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            return new ToDoListModel
            {
                Id = entity.Id,
                Name = entity.Name,
                CreatedAt = entity.CreatedAt,
                UserId = entity.UserId,
                User = entity.User is null ? null : MapToModel(entity.User)
            };
        }
    }
}
