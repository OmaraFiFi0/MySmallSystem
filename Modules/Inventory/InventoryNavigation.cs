using Serenity.Navigation;
using MyPages = MySmallSystem.Inventory.Pages;

[assembly: NavigationLink(int.MaxValue, "Inventory/Category", typeof(MyPages.CategoryPage), icon: null)]
[assembly: NavigationLink(int.MaxValue, "Inventory/Product", typeof(MyPages.ProductPage), icon: null)]
[assembly: NavigationLink(int.MaxValue, "Inventory/Stock Movement", typeof(MyPages.StockMovementPage), icon: null)]