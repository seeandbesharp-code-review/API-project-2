using AutoMapper;
using Dto;
using Model;
using Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
  public class ProductService : IProductService
  {
    IProductRepository _r;
    IMapper _mapper;
        public ProductService(IProductRepository i, IMapper mapper)
            {
                  _r = i;
                 _mapper= mapper;
             }

        public async Task<(List<DtoProduct_Id_Name_Category_Price_Desc_Image> Items, int TotalCount)> getProducts(int position, int skip, string? desc, double? minPrice, double? maxPrice, int?[] categoryIds)
        {
            var u = await _r.getProducts( position,  skip, desc, minPrice, maxPrice, categoryIds);
            var r = _mapper.Map<List<Product>, List<DtoProduct_Id_Name_Category_Price_Desc_Image>>(u.Items);
            return (r,u.TotalCount);
    }
  }
}
