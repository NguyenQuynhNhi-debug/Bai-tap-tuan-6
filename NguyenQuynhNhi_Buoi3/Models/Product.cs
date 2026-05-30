using System.ComponentModel.DataAnnotations;

namespace NguyenQuynhNhi_Buoi3.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên sản phẩm không được để trống")]
        [StringLength(100, ErrorMessage = "Tên sản phẩm không được quá 100 ký tự")]
        [Display(Name = "Tên sản phẩm")]
        public string Name { get; set; }

        // Cập nhật Range lên 100.000.000 để thoải mái nhập 175.000
        [Range(0.01, 100000000.00, ErrorMessage = "Giá phải nằm trong khoảng từ 0.01 đến 100.000.000")]
        [Display(Name = "Giá tiền")]
        public decimal Price { get; set; }

        [Display(Name = "Mô tả")]
        public string Description { get; set; }

        [Display(Name = "Ảnh sản phẩm")]
        public string? ImageUrl { get; set; }

        public List<ProductImage>? Images { get; set; }

        [Display(Name = "Danh mục")]
        public int CategoryId { get; set; }

        public Category? Category { get; set; }
    }
}