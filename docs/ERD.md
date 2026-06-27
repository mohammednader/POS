# POS System — Database ERD

> **Engine**: SQL Server · **ORM**: EF Core 8 · **Pattern**: Code-first with `IEntityTypeConfiguration<T>` Fluent API
> All money columns are `decimal(18,4)`, quantity columns `decimal(18,3)`, tax rates `decimal(5,4)`.
> All entity IDs are `Guid` (uniqueidentifier). Audit fields (`CreatedAt`, `UpdatedAt`, `CreatedBy`, `UpdatedBy`, `IsDeleted`) live on `AuditableEntity` and are inherited by every business entity.

---

## 1. Domain Map (high-level)

```mermaid
flowchart LR
    subgraph Master[Master Data]
        Category
        Product
        Warehouse
        Customer
        Supplier
    end

    subgraph Stock[Stock & Movement]
        StockBalance
        StockMovement
        GRN[GoodsReceiptNote]
        GIN[GoodsIssueNote]
    end

    subgraph Procure[Procurement]
        PO[PurchaseOrder]
        POL[PurchaseOrderLine]
    end

    subgraph Sell[Sales]
        Shift[ShiftSession]
        Order
        OrderLine
        Payment
    end

    subgraph Money[Finance]
        Invoice
        InvoiceLine
        Expense
        PayO[PaymentOrder]
        RecO[ReceiptOrder]
        QR[QRReceivingSession]
    end

    subgraph Trail[Audit]
        AuditLog
        UserActionLog
    end

    Category --> Product
    Product --> StockBalance --> Warehouse
    Product --> StockMovement --> Warehouse
    Supplier --> PO --> POL --> Product
    PO --> GRN --> Warehouse
    Order --> Invoice
    Order --> Payment
    Order --> OrderLine --> Product
    Shift --> Order
    Customer --> Order
    Customer --> Invoice
    GRN --> QR
    PO --> PayO
    Invoice --> RecO
```

---

## 2. Full Entity Relationship Diagram

```mermaid
erDiagram
    %% =============== MASTER DATA ===============
    Category ||--o{ Product            : "categorizes"
    Category ||--o{ Category           : "parent"

    Product  ||--o{ ProductRecipeLine  : "owns recipe"
    Product  ||--o{ ProductRecipeLine  : "consumed as ingredient"

    Product  ||--o{ StockBalance       : "tracked at"
    Warehouse||--o{ StockBalance       : "holds"

    Product  ||--o{ StockMovement      : "moves"
    Warehouse||--o{ StockMovement      : "site of"

    %% =============== PROCUREMENT ===============
    Supplier ||--o{ PurchaseOrder      : "fulfills"
    PurchaseOrder ||--|{ PurchaseOrderLine : "contains"
    Product  ||--o{ PurchaseOrderLine  : "ordered as"

    %% =============== GOODS RECEIPT / ISSUE ===============
    PurchaseOrder ||--o{ GoodsReceiptNote      : "received via"
    Warehouse     ||--o{ GoodsReceiptNote      : "delivered to"
    GoodsReceiptNote ||--|{ GoodsReceiptNoteLine : "lines"
    Product       ||--o{ GoodsReceiptNoteLine  : "in"

    Warehouse     ||--o{ GoodsIssueNote        : "issued from"
    GoodsIssueNote ||--|{ GoodsIssueNoteLine   : "lines"
    Product       ||--o{ GoodsIssueNoteLine    : "in"

    GoodsReceiptNote ||--o| QRReceivingSession : "verified via"

    %% =============== SALES ===============
    ShiftSession ||--o{ Order      : "captures"
    Warehouse    ||--o{ Order      : "sold at"
    Customer     ||--o{ Order      : "placed by"
    Order        ||--|{ OrderLine  : "contains"
    Order        ||--o{ Payment    : "settled by"
    Product      ||--o{ OrderLine  : "sold as"

    %% =============== FINANCE ===============
    Order        ||--o| Invoice         : "generates"
    Customer     ||--o{ Invoice         : "billed to"
    Invoice      ||--|{ InvoiceLine     : "lines"
    Product      ||--o{ InvoiceLine     : "in"
    Invoice      ||--o| Invoice         : "credit-note of"

    Supplier     ||--o{ PaymentOrder    : "paid via"
    Customer     ||--o{ ReceiptOrder    : "paid from"

    %% =============== AUDIT ===============
    AuditLog       }o--|| User : "performed by"
    UserActionLog  }o--|| User : "performed by"
```

> Note: `User` is a conceptual placeholder — the system stores `UserId`/`UserName` strings on audit rows (no FK), so the same audit infrastructure works whether identity is provided by ASP.NET Identity, an external IdP, or a hard-coded WPF cashier.

---

## 3. Entity Catalog

### 3.1 Master Data

#### `Category`
| Column | Type | Notes |
|---|---|---|
| Id | uniqueidentifier (PK) | |
| Name | nvarchar(100) | unique with ParentCategoryId |
| NameAr | nvarchar(100) | |
| ParentCategoryId | uniqueidentifier? (FK self) | |

#### `Product`
| Column | Type | Notes |
|---|---|---|
| Id | uniqueidentifier (PK) | |
| Sku | nvarchar(50) | **UNIQUE** |
| Barcode | nvarchar(50) | **UNIQUE** |
| Name / NameAr | nvarchar(200) | bilingual |
| Description | nvarchar(1000) | |
| CategoryId | uniqueidentifier (FK) | idx |
| UnitOfMeasure | nvarchar(20) | PCS / CUP / BTL / KG / etc. |
| CostPrice | decimal(18,4) | weighted-avg updated on receipt |
| SellingPrice | decimal(18,4) | |
| TaxRate | decimal(5,4) | 0.15 = 15% |
| IsActive | bit | idx |
| HasRecipe | bit | true for prepared items |
| ReorderPoint / MinStock / MaxStock | decimal(18,3) | per product |
| PreferredSupplierId | uniqueidentifier? | |
| ImageUrl | nvarchar(500) | |

#### `ProductRecipeLine` (BOM)
Links a parent product to ingredient products with a quantity per unit. Deducted on sale of the parent.

#### `Warehouse`
| Column | Type | Notes |
|---|---|---|
| Id | uniqueidentifier (PK) | |
| Code | nvarchar(20) | **UNIQUE** |
| Name | nvarchar(200) | |
| Type | nvarchar(30) | BranchStore / CentralDistribution / ProductionKitchen / DamagedQuarantine |
| IsActive | bit | |

#### `Customer`
B2C walk-in + named B2B with optional tax number, credit balance, customer tier.

#### `Supplier`
With tax number, commercial reg, payment terms (days), outstanding balance accumulator.

---

### 3.2 Stock & Movement

#### `StockBalance` — per (Product, Warehouse) snapshot
| Column | Type | Notes |
|---|---|---|
| ProductId + WarehouseId | composite **UNIQUE** index | |
| QuantityOnHand | decimal(18,3) | |
| QuantityReserved | decimal(18,3) | held by open orders |
| QuantityAvailable | computed (ignored by EF) | OnHand − Reserved |
| WeightedAverageCost | decimal(18,4) | re-computed on every receipt |
| LastUpdated | datetime2 | |

#### `StockMovement` — append-only ledger
| Column | Type | Notes |
|---|---|---|
| MovementType | nvarchar(40) | enum: PurchaseReceipt / Sale / TransferOut / TransferIn / ProductionConsumption / ProductionOutput / StockAdjustmentSurplus / StockAdjustmentShrinkage / CustomerReturn / SupplierReturn / Waste |
| Quantity | decimal(18,3) | always positive — sign is in the type |
| UnitCost | decimal(18,4) | at time of movement |
| ReferenceDocumentType / ReferenceDocumentId | nvarchar(30) / Guid? | GRN / GIN / Order / etc. |
| ReasonCode | nvarchar(100) | required for waste/adjustment |
| MovedAt / MovedBy | datetime2 / nvarchar(100) | |

> Movements are **immutable**. Corrections happen via new offsetting entries — never UPDATE/DELETE.

#### `GoodsReceiptNote` (Incoming, الوارد)
| Column | Type | Notes |
|---|---|---|
| GrnNumber | nvarchar(50) | **UNIQUE**, format `GRN-YYYYMMDD-XXXXXXXX` |
| SourceType | nvarchar(30) | Purchase / Transfer / CustomerReturn / Adjustment |
| LinkedPurchaseOrderId | uniqueidentifier? | |
| WarehouseId | uniqueidentifier | |
| ReceivedBy | nvarchar(100) | |
| IsConfirmed / ConfirmedAt | bit / datetime2? | |

`GoodsReceiptNoteLine` lines hold (ProductId, OrderedQty, ReceivedQty, UnitCost, Notes).

#### `GoodsIssueNote` (Outgoing, الصادر)
Mirror of GRN for stock-out: source types Sale / TransferOut / Waste / InternalConsumption / SupplierReturn / StockAdjustment. Required ReasonCode.

---

### 3.3 Procurement

#### `PurchaseOrder`
| Column | Type | Notes |
|---|---|---|
| PoNumber | nvarchar(50) | **UNIQUE** |
| SupplierId | uniqueidentifier (FK) | idx |
| Status | nvarchar(30) | Draft → PendingApproval → Approved → Sent → PartiallyReceived → Received / Cancelled |
| ExpectedDeliveryDate | datetime2? | |
| TotalAmount | decimal(18,4) | sum of lines |

`PurchaseOrderLine` tracks (Product, Quantity, UnitCost, ReceivedQuantity) — drives 3-way match.

---

### 3.4 Sales

#### `ShiftSession`
| Column | Type | Notes |
|---|---|---|
| CashierId | nvarchar(100) | idx |
| WarehouseId | uniqueidentifier | idx |
| OpeningFloat | decimal(18,4) | drawer cash at open |
| ClosingCash / ExpectedCash / Variance | decimal(18,4)? | set on close |
| IsClosed / OpenedAt / ClosedAt | bit / datetime2 / datetime2? | |

#### `Order`
| Column | Type | Notes |
|---|---|---|
| OrderNumber | nvarchar(50) | **UNIQUE** |
| ShiftSessionId | uniqueidentifier (FK) | idx |
| WarehouseId | uniqueidentifier (FK) | idx |
| CustomerId | uniqueidentifier? (FK) | nullable for walk-in |
| Status | nvarchar(20) | Open / Held / Closed / Voided |
| SalesChannel | nvarchar(50) | WalkIn / Dine-in / Takeaway / Delivery / QRSelfOrder / Online |
| TableReference | nvarchar(50) | F&B |
| SubTotal / DiscountAmount / TaxAmount / TotalAmount | decimal(18,4) | recomputed on every line change |
| VoidReason | nvarchar(500) | required when Status = Voided |
| InvoiceId | uniqueidentifier? | set when closed |

Children:
- `OrderLine` (ProductId, ProductName snapshot, Quantity, UnitPrice, TaxRate, DiscountAmount)
- `Payment` (Method enum: Cash/Card/Wallet/Credit/BankTransfer/Cheque, Amount, Reference)

---

### 3.5 Finance

#### `Invoice`
| Column | Type | Notes |
|---|---|---|
| InvoiceNumber | nvarchar(50) | **UNIQUE**, gapless sequence |
| InvoiceType | nvarchar(30) | SimplifiedB2C / StandardB2B / CreditNote / DebitNote / Proforma / SupplierInvoice |
| Status | nvarchar(20) | Draft / Issued / Reported / Cancelled |
| OrderId / CustomerId | uniqueidentifier? | |
| IssueDate | datetime2 | |
| SubTotal / TaxAmount / TotalAmount | decimal(18,4) | |
| Currency | nvarchar(3) | SAR default |
| QrCode | nvarchar(2000) | TLV-encoded (ZATCA) or base64 |
| EInvoiceUuid | nvarchar(100) | authority UUID |
| IsReportedToAuthority | bit | true after ZATCA/ETA submission |
| LinkedInvoiceId | uniqueidentifier? | references original on credit/debit notes |

`InvoiceLine` carries (Product, Description, Quantity, UnitPrice, TaxRate).

#### `Expense`
| Column | Type | Notes |
|---|---|---|
| Category / CostCenter | nvarchar(100) | both indexed |
| Amount | decimal(18,4) | |
| PaymentMethod | nvarchar(30) | enum |
| AttachmentUrl | nvarchar(500) | receipt photo/PDF |
| ExpenseDate | datetime2 | idx |
| Notes | nvarchar(1000) | |

#### `PaymentOrder` (cash out)
| Column | Type | Notes |
|---|---|---|
| PoNumber | nvarchar(50) | **UNIQUE** |
| Beneficiary | nvarchar(200) | supplier / employee / third party |
| Amount + Currency | | |
| PaymentMethod | nvarchar(30) | |
| LinkedReference / LinkedDocumentId | | supplier invoice / PO / expense |
| Status | nvarchar(30) | Draft → PendingApproval → Approved → Paid → Reconciled |
| ApprovedBy / ApprovedAt | | |

#### `ReceiptOrder` (cash in) — dual of PaymentOrder
RoNumber, Payer, Amount, Status (Draft → Verified → Posted → Reconciled), VerifiedBy.

#### `QRReceivingSession`
| Column | Type | Notes |
|---|---|---|
| QrCode | nvarchar(200) | **UNIQUE** |
| LinkedGrnId | uniqueidentifier? | |
| SenderSignature | nvarchar(200) | |
| IsUsed / IsExpired | bit / bit | idx |
| ExpiresAt | datetime2 | idx — time-bounded, single-use |
| ReceivedBy / ReceivedAt | nvarchar(100) / datetime2? | |
| HasDiscrepancy / DiscrepancyNotes | bit / nvarchar(1000) | flagged to manager queue |

---

### 3.6 Audit

#### `AuditLog` — captured automatically by EF Core interceptor
| Column | Type | Notes |
|---|---|---|
| EntityName | nvarchar(100) | idx — e.g. "Product" |
| EntityId | nvarchar(50) | idx |
| Action | nvarchar(20) | Created / Updated / Deleted |
| OldValues / NewValues | nvarchar(max) | JSON snapshots |
| ChangedColumns | nvarchar(2000) | CSV of modified column names |
| UserId / UserName / IpAddress | | resolved via `ICurrentUserService` |
| Timestamp | datetime2 | idx |

#### `UserActionLog` — explicitly logged business actions
| Column | Type | Notes |
|---|---|---|
| ActionType | nvarchar(40) | enum: Login / Logout / OrderVoided / StockAdjusted / PriceChanged / InvoiceReported / ShiftOpened / etc. |
| Description | nvarchar(500) | |
| UserId / UserName | | |
| ReferenceType / ReferenceId | nvarchar(60) / Guid? | target document |
| Metadata | nvarchar(max) | JSON free-form |
| IpAddress / UserAgent | | |
| IsSuccessful | bit | false for failed attempts |
| PerformedAt | datetime2 | idx |

---

## 4. Index Strategy

| Index | Reason |
|---|---|
| `Product.Sku` / `Product.Barcode` UNIQUE | duplicate detection at entry |
| `Warehouse.Code` UNIQUE | rapid scan-resolve |
| `StockBalance(ProductId, WarehouseId)` UNIQUE composite | single row per pairing |
| `StockMovement(ProductId, WarehouseId, MovedAt, MovementType)` | ledger queries |
| `Order(OrderNumber UNIQUE, ShiftSessionId, WarehouseId, Status, CreatedAt)` | POS lookup + Z-report range scans |
| `Invoice(InvoiceNumber UNIQUE, IssueDate, InvoiceType, Status, CustomerId, OrderId)` | compliance + customer history |
| `AuditLog(EntityName, EntityId, Timestamp, UserId)` | "show me everything that happened to X" |
| `UserActionLog(ActionType, UserId, PerformedAt)` | security/forensics filters |

---

## 5. Conventions & Invariants

1. **No physical deletes** on business data — `IsDeleted` flag on `AuditableEntity`. Audit + immutability are first-class.
2. **Stock movements are immutable**. Adjustments are new offsetting movements, never UPDATE/DELETE.
3. **Invoices are gapless and sequential** per legal entity (regulator requirement). Once `Issued`, no edits — corrections via Credit/Debit Note linked back via `LinkedInvoiceId`.
4. **Money** is always `decimal(18,4)` plus an explicit 3-letter `Currency` code. Never use float for money.
5. **Quantity** is always `decimal(18,3)` — supports decimal units (KG, L, M).
6. **Weighted-average cost** is mutated only by `StockBalance.Increase(qty, unitCost)` — never set directly.
7. **QR codes** are single-use and time-bound. Re-use returns 409 from the API.
8. **The audit interceptor excludes `AuditLog` and `UserActionLog` themselves** to avoid recursion.

---

## 6. Migration

```powershell
dotnet ef migrations add InitialCreate `
  -p src\Infrastructure\POS.Persistence `
  -s src\Presentation\POS.WebAPI

dotnet ef database update `
  -p src\Infrastructure\POS.Persistence `
  -s src\Presentation\POS.WebAPI
```

On first API run, `DatabaseSeeder.SeedAsync()` populates warehouses, categories, suppliers, customers, and a starter catalog of 13 products.
