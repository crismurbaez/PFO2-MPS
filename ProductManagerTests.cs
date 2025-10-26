using NUnit.Framework;

namespace PFO2
{
    [TestFixture]
    public class ProductManagerTests
    {
        [Test]
        public void Product_Creation_IsValid()
        {
            var product = new Product(1, "Celular", 1000m, "Electrónica");
            Assert.That(product.Name, Is.EqualTo("Celular"));
            Assert.That(product.Price, Is.EqualTo(1000m));
            Assert.That(product.Category, Is.EqualTo("Electrónica"));
        }

        [Test]
        public void AddProduct_AddsCorrectly()
        {
            var manager = new ProductManager();
            var product = new Product(2, "Leche", 50m, "Alimentos");
            manager.AddProduct(product);
            var found = manager.FindProductByName("Leche");
            Assert.IsNotNull(found);
            Assert.That(found, Is.EqualTo(product));
        }

        [Test]
        public void FindProductByName_ReturnsCorrectProduct()
        {
            var manager = new ProductManager();
            manager.AddProduct(new Product(3, "TV", 2000m, "Electrónica"));
            manager.AddProduct(new Product(4, "Pan", 30m, "Alimentos"));
            
            var result = manager.FindProductByName("Pan");
            Assert.IsNotNull(result);
            Assert.That(result.Price, Is.EqualTo(30m));
        }

        [Test]
        public void CalculateTotalPrice_Electronics_IsCorrect()
        {
            var manager = new ProductManager();
            var product = new Product(5, "Notebook", 3000m, "Electrónica");
            decimal total = manager.CalculateTotalPrice(product);
            Assert.That(total, Is.EqualTo(3300m));
        }

        [Test]
        public void CalculateTotalPrice_Food_IsCorrect()
        {
            var manager = new ProductManager();
            var product = new Product(6, "Queso", 100m, "Alimentos");
            decimal total = manager.CalculateTotalPrice(product);
            Assert.That(total, Is.EqualTo(105m));
        }
    }
}