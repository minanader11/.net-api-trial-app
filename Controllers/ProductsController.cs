using ApiApp.Authorization;
using ApiApp.Data;
using ApiApp.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiApp.Controllers
{

    [ApiController]
    [Route("[controller]")]
    [ServiceFilter(typeof(ExecutionTimeAttribute))]
    [Authorize]// ✅ uses DI to inject ILogger
    public class ProductsController : ControllerBase
    {
        private readonly ApplicationDbContext _dbContext;
        public ProductsController(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        [HttpGet]
        [Route("")]
        [CheckPermission(Permission.readProducts)]
        public ActionResult<IEnumerable<Product>> get() {
            var records = _dbContext.Set<Product>().ToList();
            return Ok(records);
        }
        [HttpGet]
        [Route("{id}")]
        [CheckPermission(Permission.readProducts)]

        public ActionResult<IEnumerable<Product>> getById(int id)
        {
            var record = _dbContext.Set<Product>().Find(id);
            return record == null?NotFound():Ok(record);
        }
        [HttpPost]
        [Route("")]
        public ActionResult<int> AddProducts(Product product){
            product.Id = 0;
            _dbContext.Set<Product>().Add(product);
            _dbContext.SaveChanges();
            return Ok(product.Id);
        }
        [HttpPut]
        [Route("")]
        public ActionResult updateProduct(Product product) {
          var exisitingProduct=  _dbContext.Set<Product>().Find(product.Id);
            exisitingProduct.Sku = product.Sku;
            exisitingProduct.Name = product.Name;
            _dbContext.Set<Product>().Update(exisitingProduct);
            _dbContext.SaveChanges();
                return Ok();

        }
        [HttpDelete]
        [Route("{id}")]
        public ActionResult deleteProduct(int id)
        {
            var exisitingProduct = _dbContext.Set<Product>().Find(id);
           
            _dbContext.Set<Product>().Remove(exisitingProduct);
            _dbContext.SaveChanges();
            return Ok();

        }
    }
}
