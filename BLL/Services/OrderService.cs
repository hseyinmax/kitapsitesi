using CORE.Abstracts.IServices;
using CORE.Concretes.DTOs;
using CORE.Concretes.Entities;
using CORE.Utils;
using Microsoft.EntityFrameworkCore;

namespace BLL.Services
{
    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork unitOfWork;

        public OrderService(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        public IEnumerable<Order> GetOrders()
        {
            var repo = unitOfWork.GetRepository<Order>();
            return repo.Query().Include(o => o.Items).OrderByDescending(o => o.CreatedAt).ToList();
        }

        public IEnumerable<Order> GetOrdersByUser(string userId)
        {
            var repo = unitOfWork.GetRepository<Order>();
            return repo.Query().Include(o => o.Items).Where(o => o.UserId == userId).OrderByDescending(o => o.CreatedAt).ToList();
        }

        public async Task<Reply> CreateOrderAsync(string userId, OrderCreateDto dto, Dictionary<int, int> cart)
        {
            if (cart.Count == 0)
            {
                return Reply.Fail("Sepetiniz boş.");
            }

            var order = new Order { UserId = userId, FullName = dto.FullName, Phone = dto.Phone, Address = dto.Address };
            var bookRepo = unitOfWork.GetRepository<Book>();
            foreach (var (bookId, quantity) in cart)
            {
                var book = await bookRepo.Query().FirstOrDefaultAsync(b => b.Id == bookId);
                if (book == null)
                {
                    return Reply.Fail("Sepetinizdeki bir kitap artık satışta değil.");
                }
                if (quantity > book.Stock)
                {
                    return Reply.Fail($"{book.Title} için stokta {book.Stock} adet kaldı. Sepetinizi güncelleyin.");
                }

                book.Stock -= quantity;
                order.Items.Add(new OrderItem
                {
                    BookId = book.Id,
                    BookTitle = book.Title,
                    UnitPrice = book.DiscountedPrice,
                    Quantity = quantity
                });
            }

            if (order.Total != dto.Total)
            {
                return Reply.Fail("Sepet tutarı değişti. Yeni tutarı kontrol edin.");
            }

            await unitOfWork.GetRepository<Order>().InsertOneAsync(order);
            return await unitOfWork.CommitAsync();
        }
    }
}
