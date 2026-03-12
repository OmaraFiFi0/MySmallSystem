namespace MySmallSystem.Inventory;

[ConnectionKey("Default"), Module("Inventory"), TableName("Categories")]
[DisplayName("Category"), InstanceName("Category")]
[ReadPermission("StoreManagementSystem:Categories")]
[ModifyPermission("StoreManagementSystem:Categories")]
[ServiceLookupPermission("StoreManagementSystem:Categories")]
public sealed class CategoryRow : Row<CategoryRow.RowFields>, IIdRow, INameRow
{
    [DisplayName("Category Id"), Identity, IdProperty]
    public int? CategoryId { get => fields.CategoryId[this]; set => fields.CategoryId[this] = value; }

    [DisplayName("Category Name"), Size(100), NotNull, QuickSearch, NameProperty]
    public string CategoryName { get => fields.CategoryName[this]; set => fields.CategoryName[this] = value; }

    [DisplayName("Is Active"), NotNull]
    public bool? IsActive { get => fields.IsActive[this]; set => fields.IsActive[this] = value; }

    public class RowFields : RowFieldsBase
    {
        public Int32Field CategoryId;
        public StringField CategoryName;
        public BooleanField IsActive;

    }
}