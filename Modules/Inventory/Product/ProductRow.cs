
namespace MySmallSystem.Inventory;

[ConnectionKey("Default"), Module("Inventory"), TableName("Products")]
[DisplayName("Product"), InstanceName("Product")]
[ReadPermission("StoreManagementSystem:Products")]
[ModifyPermission("StoreManagementSystem:Products")]
[ServiceLookupPermission("StoreManagementSystem:Products")]
public sealed class ProductRow : Row<ProductRow.RowFields>, IIdRow, INameRow
{

    [DisplayName("Category"), ForeignKey(typeof(CategoryRow)), LeftJoin("c")]
    public int? CategoryId { get; set; }

    [Origin("c")]
    public string CategoryName { get; set; }

    const string jCategory = nameof(jCategory);

    [DisplayName("Product Id"), Identity, IdProperty]
    public int? ProductId { get => fields.ProductId[this]; set => fields.ProductId[this] = value; }

    [DisplayName("Product Code"), Size(20), NotNull, QuickSearch, NameProperty]
    public string ProductCode { get => fields.ProductCode[this]; set => fields.ProductCode[this] = value; }

    [DisplayName("Product Name"), Size(200), NotNull]
    public string ProductName { get => fields.ProductName[this]; set => fields.ProductName[this] = value; }

    [DisplayName("Current Stock"), NotNull, DefaultValue(0)]
    public int? CurrentStock { get => fields.CurrentStock[this]; set => fields.CurrentStock[this] = value; }

    [DisplayName("Minimum Stock"), NotNull, DefaultValue(0)]
    public int? MinimumStock { get => fields.MinimumStock[this]; set => fields.MinimumStock[this] = value; }

    [DisplayName("Unit Price"), Size(18), Scale(2), NotNull]
    public decimal? UnitPrice { get => fields.UnitPrice[this]; set => fields.UnitPrice[this] = value; }

    [DisplayName("Is Active"), NotNull, DefaultValue(1)]
    public bool? IsActive { get => fields.IsActive[this]; set => fields.IsActive[this] = value; }

    [DisplayName("Category Category Name"), Origin(jCategory, nameof(CategoryRow.CategoryName))]

    public class RowFields : RowFieldsBase
    {
        public Int32Field ProductId;
        public StringField ProductCode;
        public StringField ProductName;
        public Int32Field CategoryId;
        public Int32Field CurrentStock;
        public Int32Field MinimumStock;
        public DecimalField UnitPrice;
        public BooleanField IsActive;

        public StringField CategoryName;
    }

    public class UpdateHandler
    {
        private IRequestContext context;

        public UpdateHandler(IRequestContext context)
        {
            this.context = context;
        }
        public void Update(IDbConnection connection, ProductRow product)
        {
            connection.UpdateById<ProductRow>(product);
        }
    }
}