using Kudurru.DAL.Entities.Identity;
using Kudurru.DAL.Interfaces;
using Kudurru.DAL.Persistence;

namespace Kudurru.DAL.Repositories;

internal class UserRepository(AppDbContext context) : BaseRepository<User, Guid>(context), IUserRepository {}