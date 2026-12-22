
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using WellBeingPharmacy.Models;
using Xunit;

namespace WellBeingPharmacy.Tests
{
    public class ProductTests
    {
        private static IList<ValidationResult> ValidateProduct(Product product)
        {
            var results = new List<ValidationResult>();
            var context = new ValidationContext(product);

            Validator.TryValidateObject(
                product,
                context,
                results,
                validateAllProperties: true
            );

            return results;
        }

        [Fact]
        public void ValidProduct_ShouldPassValidation()
        {
            // Arrange
            var product = new Product
            {
                Name = "Vitamin C",
                Description = "Vitamin C supplement",
                Price = 500,
                StockQuantity = 50,
                CategoryId = 1
            };

            // Act
            var results = ValidateProduct(product);

            // Assert
            Assert.Empty(results);
        }

        [Fact]
        public void EmptyProductName_ShouldFailValidation()
        {
            var product = new Product
            {
                Name = "",
                Price = 500,
                StockQuantity = 50
            };

            var results = ValidateProduct(product);

            Assert.Contains(results, r =>
                r.MemberNames.Contains(nameof(Product.Name)));
        }

        [Fact]
        public void NegativePrice_ShouldFailValidation()
        {
            var product = new Product
            {
                Name = "Test Product",
                Price = -10,
                StockQuantity = 10
            };

            var results = ValidateProduct(product);

            Assert.Contains(results, r =>
                r.MemberNames.Contains(nameof(Product.Price)));
        }

        [Fact]
        public void PriceAboveMaximum_ShouldFailValidation()
        {
            var product = new Product
            {
                Name = "Test Product",
                Price = 1000001,
                StockQuantity = 10
            };

            var results = ValidateProduct(product);

            Assert.Contains(results, r =>
                r.MemberNames.Contains(nameof(Product.Price)));
        }

        [Fact]
        public void NegativeStock_ShouldFailValidation()
        {
            var product = new Product
            {
                Name = "Test Product",
                Price = 500,
                StockQuantity = -1
            };

            var results = ValidateProduct(product);

            Assert.Contains(results, r =>
                r.MemberNames.Contains(nameof(Product.StockQuantity)));
        }

        [Fact]
        public void StockAboveMaximum_ShouldFailValidation()
        {
            var product = new Product
            {
                Name = "Test Product",
                Price = 500,
                StockQuantity = 100001
            };

            var results = ValidateProduct(product);

            Assert.Contains(results, r =>
                r.MemberNames.Contains(nameof(Product.StockQuantity)));
        }
    }
}
