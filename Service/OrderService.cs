using Repositories;
using Entities;

namespace Service
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _repository;
        private readonly IProductRepository _productRepository;

        public OrderService(IOrderRepository repository, IProductRepository productRepository)
        {
            _repository = repository;
            _productRepository = productRepository;
        }

        // The total is calculated from the prices in the database; the client's value is ignored.
        public async Task<Order> AddOrder(Order order)
        {
            var ids = order.OrderItems.Select(i => i.ProductId).Distinct();
            var prices = (await _productRepository.GetProductsByIds(ids)).ToDictionary(p => p.Id, p => p.Price);

            order.TotalPrice = order.OrderItems.Sum(i => prices.GetValueOrDefault(i.ProductId) * i.Quantity);
            return await _repository.AddOrder(order);
        }

        public async Task<Order> GetOrderById(int id)
        {
            return await _repository.GetOrderById(id);
        }
    }
}
