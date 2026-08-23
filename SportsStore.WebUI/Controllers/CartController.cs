using Microsoft.AspNetCore.Mvc;
using SportsStore.Domain;
using SportsStore.WebUI.Models;

namespace SportsStore.WebUI.Controllers
{
    public class CartController : Controller
    {
        private IProductRepository _repository;
        private Cart cartService;
        public CartController(IProductRepository repository, Cart cartService)
        {
            _repository = repository;
            this.cartService = cartService;
        }

        public IActionResult Index(string returnUrl)
        {
            return View(new CartIndexViewModel
                {
                    Cart = cartService,
                    ReturnUrl = returnUrl??"/"
            })
            ;
        }
        public RedirectToActionResult AddToCart(int productId, string returnUrl)
        {
            Product? product = _repository.Products
                .FirstOrDefault(p => p.ProductID == productId);
            if (product != null)
            {
                cartService.AddItem(product, 1);
            }
            return RedirectToAction("Index", new { returnUrl });
        }
        public ActionResult RemoveFromCart(int productId, string returnUrl)
        {
            Product? product = _repository.Products
                .FirstOrDefault(p => p.ProductID == productId);
            if (product != null)
            {
                cartService.RemoveLine(product);
            }
            return RedirectToAction("Index", new { returnUrl });
        }

    }
}
