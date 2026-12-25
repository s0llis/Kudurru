using Kudurru.DAL.Entities.Identity;

namespace Kudurru.DAL.Interfaces;

public interface IUserRepository : IBaseRepository<User, Guid> {}