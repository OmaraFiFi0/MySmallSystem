
namespace MySmallSystem.StoreSystem;

[ConnectionKey("Default"), Module("StoreSystem"), TableName("StockMovements")]
[DisplayName("Stock Movements"), InstanceName("Stock Movements")]
[ReadPermission("StockMovement")]
[ModifyPermission("StockMovement")]
[ServiceLookupPermission("StockMovement")]
public sealed class StockMovementsRow : Row<StockMovementsRow.RowFields>, IIdRow, INameRow
{

    const string jProduct = nameof(jProduct);
    const string jInsertUser = nameof(jInsertUser);

    [DisplayName("Movement Id"), Identity, IdProperty]
    public int? MovementId { get => fields.MovementId[this]; set => fields.MovementId[this] = value; }

    [DisplayName("Product"), NotNull, ForeignKey(typeof(ProductsRow)), LeftJoin(jProduct), TextualField(nameof(ProductCode))]
    [ServiceLookupEditor(typeof(ProductsRow))]
    public int? ProductId { get => fields.ProductId[this]; set => fields.ProductId[this] = value; }

    [DisplayName("Movement Type"), NotNull]
    public int? MovementType { get => fields.MovementType[this]; set => fields.MovementType[this] = (int?)value; }

    [DisplayName("Quantity"), NotNull]
    public int? Quantity { get => fields.Quantity[this]; set => fields.Quantity[this] = value; }

    [DisplayName("Movement Date"), NotNull, DefaultValue("getdate()")]
    public DateTime? MovementDate { get => fields.MovementDate[this]; set => fields.MovementDate[this] = value; }

    [DisplayName("Notes"), Size(500), QuickSearch, NameProperty]
    public string Notes { get => fields.Notes[this]; set => fields.Notes[this] = value; }

    [DisplayName("Insert User"), NotNull, ForeignKey(typeof(Administration.UserRow)), LeftJoin(jInsertUser)]
    [TextualField(nameof(InsertUserUsername)), LookupEditor(typeof(Administration.UserRow), Async = true)]
    public int? InsertUserId { get => fields.InsertUserId[this]; set => fields.InsertUserId[this] = value; }

    [DisplayName("Product Product Code"), Origin(jProduct, nameof(ProductsRow.ProductCode))]
    public string ProductCode { get => fields.ProductCode[this]; set => fields.ProductCode[this] = value; }

    [DisplayName("Insert User Username"), Origin(jInsertUser, nameof(Administration.UserRow.Username))]
    public string InsertUserUsername { get => fields.InsertUserUsername[this]; set => fields.InsertUserUsername[this] = value; }

    public class RowFields : RowFieldsBase
    {
        public Int32Field MovementId;
        public Int32Field ProductId;
        public Int32Field MovementType;
        public Int32Field Quantity;
        public DateTimeField MovementDate;
        public StringField Notes;
        public Int32Field InsertUserId;

        public StringField ProductCode;
        public StringField InsertUserUsername;
    }
}


