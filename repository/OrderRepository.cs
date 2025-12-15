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
    myDBContext dbContext;
    public OrderRepository(myDBContext dbContext)
    {
      this.dbContext = dbContext;
    }
        public async Task<Order?> GetOrderById(int id)
        {
            return await dbContext.Orders
                                   .Include(o => o.OrderItems)  // כלול את ה-OrderItems בהזמנה
                                   .FirstOrDefaultAsync(o => o.OrderId == id);  // אם לא מצאת את ההזמנה, החזר null
        }
        public async Task<Order> AddNewOrder(Order order)
    {
      await dbContext.Orders.AddAsync(order);
      await dbContext.SaveChangesAsync();
      return order;
    }
  }

}
