namespace Phan_mem_quan_li_nha_hang_dokki;

public sealed record DashboardCategoryCount(string Name, int Count);
public sealed record DashboardTableStatusCount(string Status, int Count);
public sealed record DashboardServingOrderItem(
    string BillCode,
    string TableName,
    string TimeIn,
    string CustomerName,
    int ItemCount,
    decimal TotalAmount);
public sealed record DashboardRecentBillItem(
    string BillCode,
    string PaidTime,
    string TableName,
    string CustomerName,
    string PaymentMethod,
    decimal TotalAmount);
public sealed record DashboardSummary(
    decimal TotalRevenue,
    int TotalPaidBills,
    decimal RevenueToday,
    int PaidBillsToday,
    decimal ServingOrderAmount,
    int ServingOrderCount,
    int TotalTables,
    int ServingTables,
    int ActiveMenuItems,
    int TotalMenuItems,
    int ActiveCategories,
    IReadOnlyList<DashboardCategoryCount> CategoryCounts,
    IReadOnlyList<DashboardTableStatusCount> TableStatusCounts,
    IReadOnlyList<BookingItem> Bookings,
    IReadOnlyList<DashboardServingOrderItem> ServingOrders,
    IReadOnlyList<DashboardRecentBillItem> RecentBills);
public sealed record DashboardStaffItem(string Name, string Position, string Phone);
