using Dto;
using Model;

namespace Services
{
  public interface IProductService
  {
        public  Task<(List<DtoProduct_Id_Name_Category_Price_Desc_Image> Items, int TotalCount)> getProducts(int position, int skip, string? desc, double? minPrice, double? maxPrice, int?[] categoryIds);
  }
}