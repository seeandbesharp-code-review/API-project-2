using Microsoft.EntityFrameworkCore;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Repository;
namespace Repository
{
  public class CategoryRepository : ICategoryRepository
  {
    MyDbContext _dbContext;
    public CategoryRepository(MyDbContext dbContext)
    {
      _dbContext = dbContext;
    }
    public async Task<List<Category>> GetCategories()
    {
      return await _dbContext.Categories.ToListAsync();
    }
  }
}
