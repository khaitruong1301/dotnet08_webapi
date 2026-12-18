

public class ResultDTOCategoryByShopDTO
{
    public int ShopId { get; set; }
    public string ShopName { get; set; }
    public List<CategoryDTO> Categories { get; set; }
}

public class CategoryDTO
{
    public int CategoryId { get; set; }
    public string CategoryName { get; set; }
}