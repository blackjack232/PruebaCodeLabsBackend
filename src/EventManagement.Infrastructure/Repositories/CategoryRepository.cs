namespace EventManagement.Infrastructure.Repositories;

using Microsoft.EntityFrameworkCore;
using EventManagement.Domain.Interfaces;
using EventManagement.Domain.Entities;
using EventManagement.Infrastructure.Persistence;

public class CategoryRepository : Repository<Category>, ICategoryRepository
{
    public CategoryRepository(ApplicationDbContext context) : base(context)
    {
    }
}
