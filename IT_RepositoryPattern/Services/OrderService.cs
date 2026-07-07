using IT_RepositoryPattern.Models.Concrete;
using IT_RepositoryPattern.Models.Entities;

namespace IT_RepositoryPattern.Services
{
    public class OrderService
    {
        private readonly UnitOfWork _unitOfWork;
        public OrderService(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task PlaceOrderAsync(Order order)
        {
            await _unitOfWork.Orders.AddAsync(order);

            var product = await _unitOfWork.Products.GetByIdAsync(order.ProductId);
            product.Stock -= order.Quantity;
            _unitOfWork.Products.Update(product);

            await _unitOfWork.CommitAsync();
        }
    }
}
