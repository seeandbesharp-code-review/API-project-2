using Microsoft.EntityFrameworkCore;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository
{
  public class OrderRepository : IOrderRepository
  {
    MyDbContext _dbContext;
    public OrderRepository(MyDbContext dbContext)
    {
      _dbContext = dbContext;
    }
        public async Task<Order?> GetOrderById(int id)
        {
            return await _dbContext.Orders
                                   .Include(o => o.OrderItems)  // כלול את ה-OrderItems בהזמנה
                                   .FirstOrDefaultAsync(o => o.OrderId == id);  // אם לא מצאת את ההזמנה, החזר null
        }
        public async Task<Order> AddNewOrder(Order order)
    {
      await _dbContext.Orders.AddAsync(order);
      await _dbContext.SaveChangesAsync();
      return order;
    }
  }

}
