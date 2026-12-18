using System.Globalization;

namespace OnlineDemo_PL.ViewModels;

/// <summary>Arabic labels, badge colors, money and local-time formatting for the customer's order pages.</summary>
public static class OrderDisplay
{
    public static string StatusLabel(string status) => status switch
    {
        "Pending" => "قيد المراجعة",
        "Confirmed" => "تم التأكيد",
        "Processing" => "قيد التجهيز",
        "Shipped" => "تم الشحن",
        "Delivered" => "تم التسليم",
        "Cancelled" => "ملغي",
        "Rejected" => "مرفوض",
        "Returned" => "مرتجع",
        _ => status
    };

    public static string StatusBadge(string status) => status switch
    {
        "Pending" => "bg-secondary",
        "Confirmed" or "Processing" => "bg-info text-dark",
        "Shipped" => "bg-primary",
        "Delivered" => "bg-success",
        "Cancelled" or "Rejected" => "bg-danger",
        "Returned" => "bg-warning text-dark",
        _ => "bg-secondary"
    };

    public static string PaymentMethodLabel(string method) => method switch
    {
        "CashOnDelivery" => "الدفع عند الاستلام",
        _ => method
    };

    public static string PaymentStatusLabel(string status) => status switch
    {
        "Unpaid" => "غير مدفوع",
        "Pending" => "قيد الانتظار",
        "Paid" => "مدفوع",
        "Failed" => "فشل الدفع",
        "Refunded" => "تم الاسترداد",
        _ => status
    };

    public static string Money(decimal amount, string currency) =>
        $"{amount.ToString("N2", CultureInfo.InvariantCulture)} {currency}";

    public static string LocalTime(DateTime utc)
    {
        var asUtc = DateTime.SpecifyKind(utc, DateTimeKind.Utc);
        var local = TimeZoneInfo.ConvertTimeFromUtc(asUtc, CairoTimeZone);
        return local.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
    }

    private static readonly TimeZoneInfo CairoTimeZone = FindCairo();

    private static TimeZoneInfo FindCairo()
    {
        foreach (var id in new[] { "Egypt Standard Time", "Africa/Cairo" })
        {
            try { return TimeZoneInfo.FindSystemTimeZoneById(id); }
            catch (TimeZoneNotFoundException) { }
            catch (InvalidTimeZoneException) { }
        }
        return TimeZoneInfo.Utc;
    }
}
