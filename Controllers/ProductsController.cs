using AutoMapper;
using CRUD.API.DTOs;
using CRUD.API.Entities;
using CRUD.API.UnitOfWork;
using Microsoft.AspNetCore.Mvc;

namespace CRUD.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController:ControllerBase
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public ProductsController(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetAll()
        {
            var products = await _uow.Products.GetAllAsync();
            return Ok(_mapper.Map<IEnumerable<ProductDto>>(products));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDto>> Get(int id)
        {
            var product = await _uow.Products.GetByIdAsync(id);
            if (product == null) return NotFound();
            return Ok(_mapper.Map<ProductDto>(product));
        }

        [HttpPost]
        public async Task<ActionResult<ProductDto>> Create(ProductCreateDto dto)
        {
            var product = _mapper.Map<Product>(dto);
            await _uow.Products.AddAsync(product);
            await _uow.CommitAsync();
            var mapped = _mapper.Map<ProductDto>(product);
            return CreatedAtAction(nameof(Get), new { id = mapped.Id }, mapped);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, ProductUpdateDto dto)
        {
            var product = await _uow.Products.GetByIdAsync(id);
            if (product == null) return NotFound();

            _mapper.Map(dto, product);
            _uow.Products.Update(product);
            await _uow.CommitAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _uow.Products.GetByIdAsync(id);
            if (product == null) return NotFound();

            _uow.Products.Delete(product);
            await _uow.CommitAsync();
            return NoContent();
        }
    }
}
