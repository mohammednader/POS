# POS System — Business Analysis & Workflow

> Companion to [ERD.md](./ERD.md). This document describes **what the system does**, **who uses it**, **how the modules connect**, and **how each end-to-end business process flows** through the codebase.

---

## 1. Executive Summary

An integrated Point-of-Sale & retail/F&B management platform built on a single data model that **scales from a one-cashier shop to a multi-branch chain** without re-platforming. It covers the full operating cycle — purchase, receive, stock, sell, invoice, settle, expense, report — and is closed by an auditable QR-handoff and formal Payment/Receipt orders normally only found in full ERPs.

### Strategic differentiators
| | Why it matters |
|---|---|
| **Native QR receiving** | digitizes the physical handoff between supplier driver and warehouse keeper — eliminates paper delivery notes & blind-typing |
| **Formal Payment + Receipt orders** | dual cash trail with multi-level approval, normally bolted on via accounting integration in POS-first competitors |
| **Pluggable e-invoicing layer** | swap a ZATCA profile for an Egypt-ETA profile without rebuilding — one codebase covers KSA, Egypt, UAE |
| **Offline-first POS** | the till must never fail because the internet is down — local queue with deferred sync |
| **Data + Action audit by default** | every write captured before/after; every business action (void, approve, login) explicitly logged |

---

## 2. Architecture Layers

```mermaid
flowchart TB
    subgraph FOH[Front-of-House]
        POS[POS WPF/Angular]
        KDS[Kitchen Display]
        QRO[QR Self-Order]
    end

    subgraph BOH[Back-of-House]
        BOH_INV[Inventory & Recipe]
        BOH_PUR[Purchasing]
        BOH_WH[Warehouse Mgmt]
    end

    subgraph API[Application API · CQRS via MediatR]
        CMD[Commands]
        QRY[Queries]
        VAL[FluentValidation]
    end

    subgraph DOM[Domain]
        ENT[Aggregates · DDD]
        EVT[Domain Events]
    end

    subgraph PER[Persistence]
        DB[(SQL Server)]
        AUDIT[Audit Interceptor]
        SEED[DB Seeder]
    end

    subgraph EXT[Compliance & Integrations]
        ZATCA[ZATCA Fatoora]
        ETA[Egypt ETA]
        PAY[Payment Gateways]
        DEL[Delivery Aggregators]
    end

    FOH --> API
    BOH --> API
    API --> DOM --> PER
    PER --> DB
    AUDIT --> DB
    API --> EXT
```

| Layer | Responsibilities |
|---|---|
| **Presentation** | WPF cashier app + Angular admin portal + Angular Trendyol-style storefront. Localization (AR/EN, RTL) handled here. |
| **Application** | CQRS commands/queries (MediatR), FluentValidation pipeline behaviors, DTOs. No direct DB access. |
| **Domain** | Pure C# entities with private setters and `Create()` factories. Business rules live here (stock cannot go negative, weighted-avg cost rule, etc.). |
| **Persistence** | EF Core 8 with Fluent configs, `GenericRepository<T>`, `UnitOfWork`, `AuditInterceptor`, `DatabaseSeeder`. |
| **Infrastructure** | External services (email, e-invoicing adapters, payment gateways) — pluggable. |

---

## 3. Operating Cycle (A → Z)

The cycle below is the *backbone* — every other workflow is a variation on these eleven steps.

```mermaid
flowchart LR
    A[Purchase Order] --> B[Goods Receipt + QR]
    B --> C[Stock In · Cost layer]
    C --> D[Sales / POS]
    D --> E[Invoice + QR e-receipt]
    E --> F[Goods Issue · stock out]
    F --> G[Payment received]
    G --> H[Daily Z-Report]
    A -.->|due date| I[Payment Order to supplier]
    G -.->|credit| J[Receipt Order from customer]
    K[Operating Expense] --> H
    H --> L[Reconciliation]
```

Each arrow corresponds to a MediatR command in the codebase — there is no business action that bypasses the CQRS pipeline.

---

## 4. The 12 Functional Modules

| # | Module | Core Question Answered | Key Aggregates |
|---|---|---|---|
| 1 | **Sales** | What did we sell, to whom, paid how? | `Order`, `OrderLine`, `Payment`, `ShiftSession` |
| 2 | **Purchases** | What did we order from suppliers? | `PurchaseOrder`, `Supplier` |
| 3 | **Goods Receipt** | What physically came in? | `GoodsReceiptNote` |
| 4 | **Goods Issue** | What physically left, and why? | `GoodsIssueNote` |
| 5 | **Daily Report** | Did the till balance today? | aggregated read model |
| 6 | **Warehouses & Stock** | Where is every unit, right now? | `Warehouse`, `StockBalance`, `StockMovement` |
| 7 | **Products** | What do we sell, at what cost & price? | `Product`, `ProductRecipeLine`, `Category` |
| 8 | **Invoices** | What did we legally bill? | `Invoice`, `InvoiceLine` |
| 9 | **Expenses** | What did the business pay out? | `Expense` |
| 10 | **QR Receiving** | Who signed for what, when? | `QRReceivingSession` |
| 11 | **Payment Order** | Cash going *out* — formal approval trail | `PaymentOrder` |
| 12 | **Receipt Order** | Cash coming *in* — outside the till | `ReceiptOrder` |
| ➕ | **Audit** | Who changed what, when, from where? | `AuditLog`, `UserActionLog` |

---

## 5. Roles & Permission Matrix

| Role | Sales | Products | Purchases | Inventory | Finance | Reports | Audit |
|---|---|---|---|---|---|---|---|
| **Owner / GM** | full | full | full + approve | full + approve | full + approve | full | view |
| **Branch Manager** | full (own branch) | view | request | full (own) | view | branch | view (own) |
| **Cashier** | create order, take payment, open/close own shift | view | — | — | — | own Z-report | — |
| **Warehouse Keeper** | — | view | receive, issue, transfer | full | — | stock reports | — |
| **Purchasing Officer** | — | view | create PO (cannot self-approve over limit) | view | — | procurement | — |
| **Accountant** | view | view | view | view | invoices, expenses, PO, RO | financial | view |
| **Auditor (read-only)** | view | view | view | view | view | view | view |

**Approval thresholds** are *configurable per role + action + amount band*. Example matrix shipped in seed:

| Action | Cashier | Branch Mgr | GM |
|---|---|---|---|
| Void < 50 SAR | ✓ | ✓ | ✓ |
| Void ≥ 50 SAR | requires Mgr PIN | ✓ | ✓ |
| Discount > 10% | — | ✓ | ✓ |
| PO > 10 000 SAR | — | submit | approve |
| Payment Order > 5 000 SAR | — | submit | approve |

---

## 6. End-to-End Workflows

### 6.1 Cashier — Closing a Sale

```mermaid
sequenceDiagram
    actor Cashier
    participant POS as POS UI
    participant API as Web API
    participant App as Application
    participant DB as SQL

    Cashier->>POS: Open shift (opening float)
    POS->>API: POST /api/shifts/open
    API->>App: OpenShiftCommand
    App->>DB: insert ShiftSession

    Cashier->>POS: Scan product / pick from grid
    POS->>API: POST /api/orders
    API->>App: CreateOrderCommand
    App->>DB: insert Order (Open)

    loop per item
        Cashier->>POS: Add line
        POS->>API: POST /api/orders/{id}/lines
        App->>DB: append OrderLine, recompute totals
    end

    Cashier->>POS: Tap "Charge", pick method
    POS->>API: POST /api/orders/{id}/payments
    App->>DB: insert Payment

    Cashier->>POS: Confirm
    POS->>API: POST /api/orders/{id}/close
    API->>App: CloseOrderCommand
    App->>DB: insert Invoice + InvoiceLine, generate QR, set Order.InvoiceId, Status=Closed
    App-->>API: { invoiceId, qrCode }
    API-->>POS: print receipt
    POS->>Cashier: Receipt + change due
```

### 6.2 Purchase → Receive → Pay

```mermaid
sequenceDiagram
    actor Purchaser
    actor Keeper as Warehouse
    actor Accountant
    participant API
    participant DB

    Purchaser->>API: CreatePurchaseOrder (lines)
    API->>DB: Status=Draft
    Purchaser->>API: SubmitPurchaseOrder
    Note over API,DB: routed to approval queue (over threshold)

    actor GM
    GM->>API: ApprovePurchaseOrder
    API->>DB: Status=Approved
    Purchaser->>API: MarkPurchaseOrderSent
    API->>DB: Status=Sent

    Note over Keeper,DB: supplier truck arrives

    Keeper->>API: ScanAndConfirmQR (qrCode)
    API->>DB: QRReceivingSession.Confirm
    Keeper->>API: ReceiveGoods (lines)
    API->>DB: insert GRN + GRNLines<br/>StockBalance.Increase()<br/>WeightedAvgCost recompute<br/>StockMovement(PurchaseReceipt)<br/>PurchaseOrderLine.RecordReceipt

    Note over Accountant,DB: payment terms elapse

    Accountant->>API: CreatePaymentOrder (linked to PO)
    Accountant->>API: SubmitPaymentOrder
    GM->>API: ApprovePaymentOrder
    Accountant->>API: MarkPaymentOrderPaid
    Accountant->>API: ReconcilePaymentOrder (bank statement match)
```

### 6.3 Inter-branch Transfer

```mermaid
sequenceDiagram
    actor SrcKeeper as Source Warehouse
    actor DestKeeper as Destination
    participant API

    SrcKeeper->>API: TransferStock (src→dest, lines)
    API->>API: open GIN at source (TransferOut)
    API->>API: StockBalance.Decrease at source
    API->>API: StockMovement TransferOut
    API->>API: open GRN at destination (Transfer)
    API->>API: StockBalance.Increase at destination<br/>(carries source's weighted-avg cost)
    API->>API: StockMovement TransferIn
    API-->>SrcKeeper: { sourceGinId, destinationGrnId }

    Note over DestKeeper: physical truck arrives
    DestKeeper->>API: ScanAndConfirmQR (linked to GRN)
```

> The system records `TransferIn` immediately to avoid blocking sales at destination, but a discrepancy at scan-time auto-routes to a manager approval queue.

### 6.4 Daily Close (Z-Report)

```mermaid
flowchart LR
    A[Shift End] --> B[Cashier counts drawer]
    B --> C[CloseShiftCommand<br/>opening + total cash payments = expected]
    C --> D[Variance computed]
    D -->|within tolerance| E[Auto-post]
    D -->|over tolerance| F[Flag to manager queue<br/>UserActionLog]

    E --> G[GetDailyReportQuery]
    F --> G
    G --> H[Top sellers · Method split · Tax · Discounts · Voids · Expenses]
    H --> I[Distribute: email / dashboard]
```

### 6.5 Customer Return → Credit Note → Refund

```mermaid
sequenceDiagram
    actor Customer
    actor Cashier
    participant API

    Customer->>Cashier: present receipt + items
    Cashier->>API: lookup invoice GetInvoiceByIdQuery
    Cashier->>API: CreateCreditNoteCommand (links original)
    API->>API: new Invoice(Type=CreditNote, LinkedInvoiceId=orig)
    API->>API: stock back in (GRN of source CustomerReturn)
    API->>API: StockMovement.CustomerReturn
    alt refund in cash
        Cashier->>API: CreateReceiptOrder (negative — or PaymentOrder)
    else store credit
        Cashier->>API: update Customer.CreditBalance
    end
```

### 6.6 Stock Adjustment & Cycle Count

```mermaid
flowchart TB
    A[CycleCountCommand list] --> B{Variance vs balance}
    B -->|positive| C[StockMovement.StockAdjustmentSurplus]
    B -->|negative| D[StockMovement.StockAdjustmentShrinkage]
    B -->|equal| E[skip]
    C --> F[Balance.Increase at last avg cost]
    D --> G[Balance.Decrease]
    F & G --> H[Variances roll into shrinkage report]
    H --> I{Above tolerance?}
    I -->|yes| J[Manager approval required]
    I -->|no| K[Auto-posted]
```

### 6.7 QR Receiving — the key differentiator

```mermaid
sequenceDiagram
    actor Sender as Supplier / Source Branch
    actor Receiver as Warehouse Keeper
    participant API
    participant Phone as Driver's Phone

    Sender->>API: GenerateQRCodeCommand (linkedGrnId, expiry=60min)
    API-->>Sender: { qrCode, expiresAt }
    Sender->>Phone: print or display QR on delivery note

    Note over Phone,Receiver: physical handoff

    Receiver->>API: ScanAndConfirmQRCommand (qrCode, receivedBy, hasDiscrepancy?)
    API->>API: validate not used / not expired
    API->>API: session.Confirm
    alt no discrepancy
        API->>API: auto-create GRN if linked
        API-->>Receiver: 200 OK
    else discrepancy
        API->>API: flag + UserActionLog
        API-->>Receiver: route to manager queue
    end
```

Properties enforced in code:
- **Single use** — second scan returns 409.
- **Time-bounded** — `ExpiresAt` checked; expired session marked & rejected.
- **Tamper-evident** — `SenderSignature` captured at generate; recorded immutably.

### 6.8 Invoice Reporting to Authority (ZATCA / ETA)

```mermaid
sequenceDiagram
    participant POS
    participant API
    participant Adapter as Compliance Adapter
    participant Auth as ZATCA / ETA

    POS->>API: CloseOrder → CreateInvoice (Status=Issued)
    Note over API: invoice carries TLV QR + UUID

    par real-time clearance (B2B)
        API->>Adapter: ReportInvoiceToAuthorityCommand("ZATCA")
        Adapter->>Auth: sign + POST XML
        Auth-->>Adapter: clearance UUID
        Adapter->>API: MarkReported
    and async (B2C, within 24h)
        API->>Adapter: queued by background worker
        Adapter->>Auth: batch report
    end
```

> The adapter is a *swappable* implementation behind an interface — country-specific logic (TLV encoding, certificate handling, batch windows) lives in the implementation, not the core domain.

---

## 7. Cross-Cutting Concerns

### 7.1 Audit Trail

Every entity that inherits from `BaseEntity` is captured by the `AuditInterceptor` on `SaveChanges`:
- **Created** → full snapshot of new values
- **Updated** → old, new, changed column list
- **Deleted** → snapshot of removed row

Plus **user actions** that aren't simple CRUD (login, void, approve, ZATCA report, settings change) are explicitly logged via `LogUserActionCommand` with metadata + IP.

```mermaid
flowchart LR
    A[Cashier voids order] -->|VoidOrderCommand| B[Application]
    B --> C[Order.Void reason]
    B --> D[LogUserActionCommand<br/>OrderVoided]
    C --> E[EF SaveChanges]
    E --> F[AuditInterceptor]
    F --> G[insert AuditLog Updated]
    D --> H[insert UserActionLog]
```

### 7.2 Localization

| Surface | Strategy |
|---|---|
| **Backend** (entities, DTOs) | Bilingual fields: `Name` + `NameAr`, `Description` not translated. |
| **Admin Angular** | `ngx-translate` + `assets/i18n/{en,ar}.json` (80+ keys). RTL toggled via `<html dir>` and `lang` attribute. Persisted in `localStorage`. |
| **Storefront Angular** | Same pattern, separate translation files. Product cards render `name` or `nameAr` based on active language. |
| **WPF** | Resource dictionaries (future) — currently English UI labels with bilingual product names from DB. |

### 7.3 Offline-first POS

The cashier app must never block on the network:
1. Sales are written to a **local queue** (SQLite/IndexedDB in production).
2. A **sync agent** drains the queue when connectivity returns.
3. **Conflict rules** are defined *centrally*: last-write-wins on non-stock fields; server-side reconciliation for stock.
4. Invoice numbers are pre-allocated from a server-issued **range** so offline issuance still satisfies the gapless-sequence rule.

---

## 8. KPIs Surfaced

| KPI | Source | Module |
|---|---|---|
| Total Sales (today / WTD / MTD) | `Order.Status=Closed` × date range | Sales |
| Cash variance | `ShiftSession.Variance` | Daily Report |
| COGS, Gross Profit, Margin % | sum(`OrderLine.Qty × Product.CostPrice`) | Analytics |
| Top sellers | `OrderLine` group by Product | Reports |
| Sales by category | join Lines → Products → Categories | Analytics |
| Sales by payment method | `Payment.Method` group | Analytics |
| Cash flow | sum(`ReceiptOrder`) − sum(`PaymentOrder`) − sum(`Expense`) | Analytics |
| Low-stock items | `StockBalance.OnHand ≤ Product.ReorderPoint` | Inventory |
| Slow-moving SKUs | join `Product` ⟕ `OrderLine` for window | Reports |
| Shrinkage rate | sum(`StockMovement.Shrinkage`) / on-hand | Inventory |
| Cashier performance | `Order` group by `Cashier` | Daily Report |
| Avg basket size | total / order count | Daily Report |

---

## 9. Compliance Snapshot

### Saudi Arabia — ZATCA Phase 2 (Fatoora)
- UUID + sequential counter + cryptographic stamp per invoice
- TLV-encoded QR (9 tags including crypto data)
- B2B: **real-time clearance** before sharing with buyer
- B2C: report within 24 h
- XML or PDF-A3 with embedded XML
- Rollout in waves — Wave 24 (SAR 375,000+) effective mid-2026

### Egypt — ETA E-Invoice / E-Receipt
- B2C e-receipts issued via ETA-integrated POS within 24–72 h
- Mandatory QR on every receipt linking to validated ETA record
- B2B follows separate pre-clearance track
- Mandatory for businesses with gross revenue > EGP 250,000

**Design implication**: the Invoices module treats the e-invoicing connector as a **pluggable compliance adapter** — not hard-coded logic — so the same core POS is configured per country (KSA, Egypt, UAE, others) by swapping the active profile, no rebuild.

---

## 10. Phased Rollout Roadmap

| Phase | Scope | Typical Duration | Modules Activated |
|---|---|---|---|
| **1 — Core Sell** | Sell, invoice, daily summary | 2–4 weeks | Sales · Products · Invoices · Daily Report |
| **2 — Stock Control** | Disciplined inventory | 3–6 weeks | + Warehouses · Incoming · Outgoing · Purchases |
| **3 — Money Trail** | Formal cash control | 2–4 weeks | + Expenses · Payment Orders · Receipt Orders · approval workflows |
| **4 — Scale & Connect** | Multi-branch, integrations | 4–8 weeks | + QR Receiving · multi-branch rollout · BI dashboards · delivery & payment integrations |

**Recommendation**: even single-shop owners should activate **Phase 1 + 2 from day one**. Retrofitting inventory accuracy after a year of guesswork costs far more than disciplined entry from the start. Phases 3 and 4 can be safely deferred until genuine need.

---

## 11. Glossary

| Term | Meaning |
|---|---|
| **GRN** | Goods Receipt Note — physical receipt of incoming stock |
| **GIN** | Goods Issue Note — physical issue of outgoing stock |
| **PO** (procurement) | Purchase Order to supplier |
| **PO** (finance) | Payment Order — formal instruction to pay money out |
| **RO** | Receipt Order — formal record of money received |
| **BOM** | Bill of Materials — ingredient list for prepared products |
| **3-way match** | PO ↔ GRN ↔ Supplier Invoice quantities + costs must agree before payment |
| **FEFO** | First Expired, First Out — picking rule for perishables |
| **Z-Report** | End-of-shift summary that closes the operating day |
| **ZATCA** | Saudi Zakat, Tax and Customs Authority — e-invoice regulator |
| **ETA** | Egyptian Tax Authority — e-receipt/e-invoice regulator |
| **TLV** | Tag-Length-Value — binary encoding scheme for ZATCA QR codes |
| **Walk-in** | Anonymous B2C customer (no account, no tax number) |
| **Shift Variance** | Difference between drawer cash counted and expected cash given opening float + cash sales |

---

## 12. Where to look in the code

| Concern | Path |
|---|---|
| Business rules per aggregate | `src/Core/POS.Domain/Entities/**/*.cs` |
| CQRS handlers | `src/Core/POS.Application/Modules/**/*` |
| Stock math (avg cost, reserve, decrease) | `src/Core/POS.Domain/Entities/Inventory/StockBalance.cs` |
| Audit interceptor | `src/Infrastructure/POS.Persistence/Interceptors/AuditInterceptor.cs` |
| Seeded baseline data | `src/Infrastructure/POS.Persistence/Seed/DatabaseSeeder.cs` |
| REST surface | `src/Presentation/POS.WebAPI/Controllers/*Controller.cs` |
| Cashier UI (Windows) | `src/Presentation/POS.WPF/Views/*.xaml` |
| Admin web UI | `src/Presentation/POS.Angular/src/app/features/` |
| Customer storefront | `src/Presentation/POS.Storefront/src/app/features/` |
