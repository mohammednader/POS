namespace POS.Domain.Enums;
public enum StockMovementType
{
    PurchaseReceipt, Sale, TransferOut, TransferIn,
    ProductionConsumption, ProductionOutput,
    StockAdjustmentSurplus, StockAdjustmentShrinkage,
    CustomerReturn, SupplierReturn, Waste
}
