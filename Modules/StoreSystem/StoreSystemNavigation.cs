using Serenity.Navigation;
using MyPages = MySmallSystem.StoreSystem.Pages;

[assembly: NavigationLink(int.MaxValue, "StoreSystem/Categories", typeof(MyPages.CategoriesPage), icon: null)]
[assembly: NavigationLink(int.MaxValue, "StoreSystem/Products", typeof(MyPages.ProductsPage), icon: null)]
[assembly: NavigationLink(int.MaxValue, "StoreSystem/Stock Movements", typeof(MyPages.StockMovementsPage), icon: null)]