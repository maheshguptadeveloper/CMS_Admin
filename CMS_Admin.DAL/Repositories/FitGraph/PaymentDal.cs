using System.Data;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using CMS_Admin.Models.FitGraph;

namespace CMS_Admin.DAL.Repositories.FitGraph;

public class PaymentDal : IPaymentDal
{
    private readonly IDbConnectionFactory _connectionFactory;

    public PaymentDal(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public PaymentGatewayConfigDto GetGatewayConfig()
    {
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("fit.uspGetPaymentGatewayConfig", conn) { CommandType = CommandType.StoredProcedure };
        conn.Open();
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? ReadConfig(reader) : new PaymentGatewayConfigDto();
    }

    public PaymentGatewayConfigDto UpdateGatewayConfig(UpdatePaymentGatewayConfigRequest request, string updatedBy)
    {
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("fit.uspUpdatePaymentGatewayConfig", conn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.Add("@GatewayName", SqlDbType.NVarChar, 100).Value = request.GatewayName;
        cmd.Parameters.Add("@IsDummyEnabled", SqlDbType.Bit).Value = request.IsDummyEnabled;
        cmd.Parameters.Add("@AllowedEnvironments", SqlDbType.NVarChar, 200).Value = request.AllowedEnvironments;
        cmd.Parameters.Add("@EnabledMethodsJson", SqlDbType.NVarChar, 500).Value = JsonSerializer.Serialize(request.EnabledMethods);
        cmd.Parameters.Add("@TaxRatePercent", SqlDbType.Decimal).Value = request.TaxRatePercent;
        cmd.Parameters.Add("@FreeShippingThreshold", SqlDbType.Decimal).Value = request.FreeShippingThreshold;
        cmd.Parameters.Add("@FlatShippingFee", SqlDbType.Decimal).Value = request.FlatShippingFee;
        cmd.Parameters.Add("@AllowSimulationInDev", SqlDbType.Bit).Value = request.AllowSimulationInDev;
        cmd.Parameters.Add("@UpdatedBy", SqlDbType.NVarChar, 150).Value = updatedBy;

        conn.Open();
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? ReadConfig(reader) : new PaymentGatewayConfigDto();
    }

    public OrderSummaryDto CreateOrderFromCart(long customerId, string itemsJson, string? shippingAddressJson)
    {
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("fit.uspCreateOrderFromCart", conn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.Add("@CustomerId", SqlDbType.BigInt).Value = customerId;
        cmd.Parameters.Add("@ItemsJson", SqlDbType.NVarChar, -1).Value = itemsJson;
        cmd.Parameters.Add("@ShippingAddressJson", SqlDbType.NVarChar, -1).Value = (object?)shippingAddressJson ?? DBNull.Value;

        conn.Open();
        using var reader = cmd.ExecuteReader();
        var order = new OrderSummaryDto();
        if (reader.Read())
        {
            order.OrderId = reader.GetInt64(reader.GetOrdinal("OrderId"));
            order.OrderNumber = reader.GetString(reader.GetOrdinal("OrderNumber"));
            order.CustomerId = reader.GetInt64(reader.GetOrdinal("CustomerId"));
            order.SubtotalAmount = reader.GetDecimal(reader.GetOrdinal("SubtotalAmount"));
            order.DiscountAmount = reader.GetDecimal(reader.GetOrdinal("DiscountAmount"));
            order.TaxAmount = reader.GetDecimal(reader.GetOrdinal("TaxAmount"));
            order.ShippingAmount = reader.GetDecimal(reader.GetOrdinal("ShippingAmount"));
            order.TotalAmount = reader.GetDecimal(reader.GetOrdinal("TotalAmount"));
            order.CurrencyCode = reader.GetString(reader.GetOrdinal("CurrencyCode"));
            order.OrderStatus = reader.GetString(reader.GetOrdinal("OrderStatus"));
            order.PaymentStatus = reader.GetString(reader.GetOrdinal("PaymentStatus"));
            order.CreatedAtUtc = reader.GetDateTime(reader.GetOrdinal("CreatedAtUtc"));
        }

        if (reader.NextResult())
        {
            while (reader.Read())
            {
                order.Items.Add(ReadOrderItem(reader));
            }
        }

        return order;
    }

    public (bool Found, bool AlreadyPaid, long? TransactionId) CreatePaymentTransaction(
        long orderId, long customerId, string transactionRef, string? idempotencyKey, string paymentMethod, string? maskedInstrument)
    {
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("fit.uspCreatePaymentTransaction", conn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.Add("@OrderId", SqlDbType.BigInt).Value = orderId;
        cmd.Parameters.Add("@CustomerId", SqlDbType.BigInt).Value = customerId;
        cmd.Parameters.Add("@TransactionRef", SqlDbType.NVarChar, 60).Value = transactionRef;
        cmd.Parameters.Add("@IdempotencyKey", SqlDbType.NVarChar, 100).Value = (object?)idempotencyKey ?? DBNull.Value;
        cmd.Parameters.Add("@PaymentMethod", SqlDbType.NVarChar, 40).Value = paymentMethod;
        cmd.Parameters.Add("@MaskedInstrument", SqlDbType.NVarChar, 80).Value = (object?)maskedInstrument ?? DBNull.Value;

        conn.Open();
        using var reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            return (
                reader.GetBoolean(reader.GetOrdinal("Found")),
                reader.GetBoolean(reader.GetOrdinal("AlreadyPaid")),
                GetNullableInt64(reader, "TransactionId")
            );
        }
        return (false, false, null);
    }

    public (bool Updated, string Message) UpdatePaymentStatus(
        long transactionId, long? customerId, string newStatus, string? failureReason, string? gatewayResponseJson, string? simulatedOutcome)
    {
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("fit.uspUpdatePaymentStatus", conn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.Add("@TransactionId", SqlDbType.BigInt).Value = transactionId;
        cmd.Parameters.Add("@CustomerId", SqlDbType.BigInt).Value = (object?)customerId ?? DBNull.Value;
        cmd.Parameters.Add("@NewStatus", SqlDbType.NVarChar, 30).Value = newStatus;
        cmd.Parameters.Add("@FailureReason", SqlDbType.NVarChar, 400).Value = (object?)failureReason ?? DBNull.Value;
        cmd.Parameters.Add("@GatewayResponseJson", SqlDbType.NVarChar, -1).Value = (object?)gatewayResponseJson ?? DBNull.Value;
        cmd.Parameters.Add("@SimulatedOutcome", SqlDbType.NVarChar, 30).Value = (object?)simulatedOutcome ?? DBNull.Value;

        conn.Open();
        using var reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            return (reader.GetBoolean(reader.GetOrdinal("Updated")), reader.GetString(reader.GetOrdinal("Message")));
        }
        return (false, "Unable to update payment status.");
    }

    public PaymentDetailsDto? GetPaymentDetails(long? transactionId, long? orderId, long? customerId)
    {
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("fit.uspGetPaymentDetails", conn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.Add("@TransactionId", SqlDbType.BigInt).Value = (object?)transactionId ?? DBNull.Value;
        cmd.Parameters.Add("@OrderId", SqlDbType.BigInt).Value = (object?)orderId ?? DBNull.Value;
        cmd.Parameters.Add("@CustomerId", SqlDbType.BigInt).Value = (object?)customerId ?? DBNull.Value;

        conn.Open();
        using var reader = cmd.ExecuteReader();
        if (!reader.Read()) return null;

        var dto = new PaymentDetailsDto
        {
            TransactionId = reader.GetInt64(reader.GetOrdinal("TransactionId")),
            TransactionRef = reader.GetString(reader.GetOrdinal("TransactionRef")),
            OrderId = reader.GetInt64(reader.GetOrdinal("OrderId")),
            OrderNumber = reader.GetString(reader.GetOrdinal("OrderNumber")),
            CustomerId = reader.GetInt64(reader.GetOrdinal("CustomerId")),
            CustomerName = reader.GetString(reader.GetOrdinal("CustomerName")),
            CustomerEmail = reader.GetString(reader.GetOrdinal("CustomerEmail")),
            IdempotencyKey = GetNullableString(reader, "IdempotencyKey"),
            PaymentMethod = reader.GetString(reader.GetOrdinal("PaymentMethod")),
            MaskedInstrument = GetNullableString(reader, "MaskedInstrument"),
            Amount = reader.GetDecimal(reader.GetOrdinal("Amount")),
            CurrencyCode = reader.GetString(reader.GetOrdinal("CurrencyCode")),
            Status = reader.GetString(reader.GetOrdinal("Status")),
            FailureReason = GetNullableString(reader, "FailureReason"),
            GatewayResponseJson = GetNullableString(reader, "GatewayResponseJson"),
            IsSimulated = reader.GetBoolean(reader.GetOrdinal("IsSimulated")),
            SimulatedOutcome = GetNullableString(reader, "SimulatedOutcome"),
            CapturedAtUtc = GetNullableDateTime(reader, "CapturedAtUtc"),
            CreatedAtUtc = reader.GetDateTime(reader.GetOrdinal("CreatedAtUtc")),
            UpdatedAtUtc = reader.GetDateTime(reader.GetOrdinal("UpdatedAtUtc")),
            SubtotalAmount = reader.GetDecimal(reader.GetOrdinal("SubtotalAmount")),
            DiscountAmount = reader.GetDecimal(reader.GetOrdinal("DiscountAmount")),
            TaxAmount = reader.GetDecimal(reader.GetOrdinal("TaxAmount")),
            ShippingAmount = reader.GetDecimal(reader.GetOrdinal("ShippingAmount")),
            TotalAmount = reader.GetDecimal(reader.GetOrdinal("TotalAmount")),
            OrderStatus = reader.GetString(reader.GetOrdinal("OrderStatus")),
            OrderPaymentStatus = reader.GetString(reader.GetOrdinal("OrderPaymentStatus"))
        };

        if (reader.NextResult())
        {
            while (reader.Read())
            {
                dto.Items.Add(ReadOrderItem(reader));
            }
        }

        if (reader.NextResult())
        {
            while (reader.Read())
            {
                dto.Refunds.Add(new PaymentRefundDto
                {
                    RefundId = reader.GetInt64(reader.GetOrdinal("RefundId")),
                    RefundRef = reader.GetString(reader.GetOrdinal("RefundRef")),
                    TransactionId = reader.GetInt64(reader.GetOrdinal("TransactionId")),
                    OrderId = reader.GetInt64(reader.GetOrdinal("OrderId")),
                    CustomerId = reader.GetInt64(reader.GetOrdinal("CustomerId")),
                    Amount = reader.GetDecimal(reader.GetOrdinal("Amount")),
                    RefundType = reader.GetString(reader.GetOrdinal("RefundType")),
                    Status = reader.GetString(reader.GetOrdinal("Status")),
                    Reason = GetNullableString(reader, "Reason"),
                    ProcessedAtUtc = GetNullableDateTime(reader, "ProcessedAtUtc"),
                    CreatedAtUtc = reader.GetDateTime(reader.GetOrdinal("CreatedAtUtc"))
                });
            }
        }

        return dto;
    }

    public List<PaymentHistoryItemDto> GetPaymentHistory(long? customerId, string? search, string? status, string? paymentMethod, DateTime? dateFrom, DateTime? dateTo)
    {
        var list = new List<PaymentHistoryItemDto>();
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("fit.uspGetPaymentHistory", conn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.Add("@CustomerId", SqlDbType.BigInt).Value = (object?)customerId ?? DBNull.Value;
        cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 100).Value = (object?)search ?? DBNull.Value;
        cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 30).Value = (object?)status ?? DBNull.Value;
        cmd.Parameters.Add("@PaymentMethod", SqlDbType.NVarChar, 40).Value = (object?)paymentMethod ?? DBNull.Value;
        cmd.Parameters.Add("@DateFrom", SqlDbType.Date).Value = (object?)dateFrom?.Date ?? DBNull.Value;
        cmd.Parameters.Add("@DateTo", SqlDbType.Date).Value = (object?)dateTo?.Date ?? DBNull.Value;

        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new PaymentHistoryItemDto
            {
                TransactionId = reader.GetInt64(reader.GetOrdinal("TransactionId")),
                TransactionRef = reader.GetString(reader.GetOrdinal("TransactionRef")),
                OrderId = reader.GetInt64(reader.GetOrdinal("OrderId")),
                OrderNumber = reader.GetString(reader.GetOrdinal("OrderNumber")),
                CustomerId = reader.GetInt64(reader.GetOrdinal("CustomerId")),
                CustomerName = reader.GetString(reader.GetOrdinal("CustomerName")),
                CustomerEmail = reader.GetString(reader.GetOrdinal("CustomerEmail")),
                PaymentMethod = reader.GetString(reader.GetOrdinal("PaymentMethod")),
                MaskedInstrument = GetNullableString(reader, "MaskedInstrument"),
                Amount = reader.GetDecimal(reader.GetOrdinal("Amount")),
                CurrencyCode = reader.GetString(reader.GetOrdinal("CurrencyCode")),
                Status = reader.GetString(reader.GetOrdinal("Status")),
                FailureReason = GetNullableString(reader, "FailureReason"),
                IsSimulated = reader.GetBoolean(reader.GetOrdinal("IsSimulated")),
                SimulatedOutcome = GetNullableString(reader, "SimulatedOutcome"),
                CapturedAtUtc = GetNullableDateTime(reader, "CapturedAtUtc"),
                CreatedAtUtc = reader.GetDateTime(reader.GetOrdinal("CreatedAtUtc")),
                RefundedAmount = reader.GetDecimal(reader.GetOrdinal("RefundedAmount"))
            });
        }
        return list;
    }

    public (bool Success, string Message, long RefundId) CreatePaymentRefund(long transactionId, long? customerId, string refundRef, decimal amount, string? reason, string targetStatus)
    {
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("fit.uspCreatePaymentRefund", conn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.Add("@TransactionId", SqlDbType.BigInt).Value = transactionId;
        cmd.Parameters.Add("@CustomerId", SqlDbType.BigInt).Value = (object?)customerId ?? DBNull.Value;
        cmd.Parameters.Add("@RefundRef", SqlDbType.NVarChar, 60).Value = refundRef;
        cmd.Parameters.Add("@Amount", SqlDbType.Decimal).Value = amount;
        cmd.Parameters.Add("@Reason", SqlDbType.NVarChar, 400).Value = (object?)reason ?? DBNull.Value;
        cmd.Parameters.Add("@TargetStatus", SqlDbType.NVarChar, 30).Value = targetStatus;

        conn.Open();
        using var reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            return (
                reader.GetBoolean(reader.GetOrdinal("Success")),
                reader.GetString(reader.GetOrdinal("Message")),
                reader.GetInt64(reader.GetOrdinal("RefundId"))
            );
        }
        return (false, "Unable to create refund.", 0);
    }

    public (bool Updated, string Message) UpdateRefundStatus(long refundId, string status)
    {
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("fit.uspUpdateRefundStatus", conn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.Add("@RefundId", SqlDbType.BigInt).Value = refundId;
        cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 30).Value = status;

        conn.Open();
        using var reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            return (reader.GetBoolean(reader.GetOrdinal("Updated")), reader.GetString(reader.GetOrdinal("Message")));
        }
        return (false, "Refund not found.");
    }

    public PaymentRefundDto? GetRefundById(long refundId, long? customerId)
    {
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("fit.uspGetRefundById", conn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.Add("@RefundId", SqlDbType.BigInt).Value = refundId;
        cmd.Parameters.Add("@CustomerId", SqlDbType.BigInt).Value = (object?)customerId ?? DBNull.Value;

        conn.Open();
        using var reader = cmd.ExecuteReader();
        if (!reader.Read()) return null;

        return new PaymentRefundDto
        {
            RefundId = reader.GetInt64(reader.GetOrdinal("RefundId")),
            RefundRef = reader.GetString(reader.GetOrdinal("RefundRef")),
            TransactionId = reader.GetInt64(reader.GetOrdinal("TransactionId")),
            TransactionRef = GetNullableString(reader, "TransactionRef"),
            OrderId = reader.GetInt64(reader.GetOrdinal("OrderId")),
            OrderNumber = GetNullableString(reader, "OrderNumber"),
            CustomerId = reader.GetInt64(reader.GetOrdinal("CustomerId")),
            Amount = reader.GetDecimal(reader.GetOrdinal("Amount")),
            RefundType = reader.GetString(reader.GetOrdinal("RefundType")),
            Status = reader.GetString(reader.GetOrdinal("Status")),
            Reason = GetNullableString(reader, "Reason"),
            ProcessedAtUtc = GetNullableDateTime(reader, "ProcessedAtUtc"),
            CreatedAtUtc = reader.GetDateTime(reader.GetOrdinal("CreatedAtUtc"))
        };
    }

    public WebhookSimulationResultDto InsertPaymentWebhookLog(SimulateWebhookRequest request)
    {
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("fit.uspInsertPaymentWebhookLog", conn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.Add("@EventId", SqlDbType.NVarChar, 100).Value = request.EventId;
        cmd.Parameters.Add("@EventType", SqlDbType.NVarChar, 60).Value = request.EventType;
        cmd.Parameters.Add("@TransactionRef", SqlDbType.NVarChar, 60).Value = (object?)request.TransactionRef ?? DBNull.Value;
        cmd.Parameters.Add("@RefundRef", SqlDbType.NVarChar, 60).Value = (object?)request.RefundRef ?? DBNull.Value;
        cmd.Parameters.Add("@PayloadJson", SqlDbType.NVarChar, -1).Value = (object?)request.PayloadJson ?? DBNull.Value;

        conn.Open();
        using var reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            return new WebhookSimulationResultDto
            {
                IsDuplicate = reader.GetBoolean(reader.GetOrdinal("IsDuplicate")),
                Applied = reader.GetBoolean(reader.GetOrdinal("Applied")),
                Message = reader.GetString(reader.GetOrdinal("Message")),
                WebhookLogId = GetNullableInt64(reader, "WebhookLogId")
            };
        }
        return new WebhookSimulationResultDto { Message = "Webhook execution failed." };
    }

    public PaymentDashboardDto GetPaymentDashboardAndReports()
    {
        var dto = new PaymentDashboardDto();
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("fit.uspGetPaymentDashboardAndReports", conn) { CommandType = CommandType.StoredProcedure };

        conn.Open();
        using var reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            dto.TotalTransactions = reader.GetInt32(reader.GetOrdinal("TotalTransactions"));
            dto.SuccessfulCount = reader.GetInt32(reader.GetOrdinal("SuccessfulCount"));
            dto.FailedCount = reader.GetInt32(reader.GetOrdinal("FailedCount"));
            dto.PendingCount = reader.GetInt32(reader.GetOrdinal("PendingCount"));
            dto.CancelledCount = reader.GetInt32(reader.GetOrdinal("CancelledCount"));
            dto.GrossCapturedAmount = reader.GetDecimal(reader.GetOrdinal("GrossCapturedAmount"));
            dto.TotalRefundedAmount = reader.GetDecimal(reader.GetOrdinal("TotalRefundedAmount"));
        }

        if (reader.NextResult())
        {
            while (reader.Read())
            {
                dto.MethodBreakdown.Add(new PaymentMethodBreakdownDto
                {
                    PaymentMethod = reader.GetString(reader.GetOrdinal("PaymentMethod")),
                    TxnCount = reader.GetInt32(reader.GetOrdinal("TxnCount")),
                    CapturedVolume = reader.GetDecimal(reader.GetOrdinal("CapturedVolume"))
                });
            }
        }

        if (reader.NextResult())
        {
            while (reader.Read())
            {
                dto.RecentRefunds.Add(new PaymentRefundDto
                {
                    RefundId = reader.GetInt64(reader.GetOrdinal("RefundId")),
                    RefundRef = reader.GetString(reader.GetOrdinal("RefundRef")),
                    TransactionId = reader.GetInt64(reader.GetOrdinal("TransactionId")),
                    TransactionRef = GetNullableString(reader, "TransactionRef"),
                    OrderId = reader.GetInt64(reader.GetOrdinal("OrderId")),
                    OrderNumber = GetNullableString(reader, "OrderNumber"),
                    CustomerName = GetNullableString(reader, "CustomerName"),
                    Amount = reader.GetDecimal(reader.GetOrdinal("Amount")),
                    RefundType = reader.GetString(reader.GetOrdinal("RefundType")),
                    Status = reader.GetString(reader.GetOrdinal("Status")),
                    Reason = GetNullableString(reader, "Reason"),
                    ProcessedAtUtc = GetNullableDateTime(reader, "ProcessedAtUtc"),
                    CreatedAtUtc = reader.GetDateTime(reader.GetOrdinal("CreatedAtUtc"))
                });
            }
        }

        return dto;
    }

    public List<WebhookLogDto> GetWebhookLogs()
    {
        var list = new List<WebhookLogDto>();
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("fit.uspGetWebhookLogs", conn) { CommandType = CommandType.StoredProcedure };
        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new WebhookLogDto
            {
                WebhookLogId = reader.GetInt64(reader.GetOrdinal("WebhookLogId")),
                EventId = reader.GetString(reader.GetOrdinal("EventId")),
                EventType = reader.GetString(reader.GetOrdinal("EventType")),
                TransactionRef = GetNullableString(reader, "TransactionRef"),
                RefundRef = GetNullableString(reader, "RefundRef"),
                PayloadJson = GetNullableString(reader, "PayloadJson"),
                Status = reader.GetString(reader.GetOrdinal("Status")),
                ProcessingMessage = GetNullableString(reader, "ProcessingMessage"),
                CreatedAtUtc = reader.GetDateTime(reader.GetOrdinal("CreatedAtUtc"))
            });
        }
        return list;
    }

    private static PaymentGatewayConfigDto ReadConfig(SqlDataReader r)
    {
        var methodsJson = r.GetString(r.GetOrdinal("EnabledMethodsJson"));
        var methods = JsonSerializer.Deserialize<List<string>>(methodsJson) ?? new List<string>();
        return new PaymentGatewayConfigDto
        {
            ConfigId = r.GetInt32(r.GetOrdinal("ConfigId")),
            GatewayName = r.GetString(r.GetOrdinal("GatewayName")),
            IsDummyEnabled = r.GetBoolean(r.GetOrdinal("IsDummyEnabled")),
            AllowedEnvironments = r.GetString(r.GetOrdinal("AllowedEnvironments")),
            EnabledMethods = methods,
            TaxRatePercent = r.GetDecimal(r.GetOrdinal("TaxRatePercent")),
            FreeShippingThreshold = r.GetDecimal(r.GetOrdinal("FreeShippingThreshold")),
            FlatShippingFee = r.GetDecimal(r.GetOrdinal("FlatShippingFee")),
            AllowSimulationInDev = r.GetBoolean(r.GetOrdinal("AllowSimulationInDev")),
            UpdatedAtUtc = r.GetDateTime(r.GetOrdinal("UpdatedAtUtc")),
            UpdatedBy = GetNullableString(r, "UpdatedBy")
        };
    }

    private static OrderItemDto ReadOrderItem(SqlDataReader r) => new()
    {
        OrderItemId = r.GetInt64(r.GetOrdinal("OrderItemId")),
        OrderId = r.GetInt64(r.GetOrdinal("OrderId")),
        ProductId = r.GetInt64(r.GetOrdinal("ProductId")),
        ProductName = r.GetString(r.GetOrdinal("ProductName")),
        SKU = r.GetString(r.GetOrdinal("SKU")),
        UnitPrice = r.GetDecimal(r.GetOrdinal("UnitPrice")),
        Quantity = r.GetInt32(r.GetOrdinal("Quantity")),
        LineTotal = r.GetDecimal(r.GetOrdinal("LineTotal"))
    };

    private static string? GetNullableString(SqlDataReader r, string col)
    {
        var ord = r.GetOrdinal(col);
        return r.IsDBNull(ord) ? null : r.GetString(ord);
    }

    private static long? GetNullableInt64(SqlDataReader r, string col)
    {
        var ord = r.GetOrdinal(col);
        return r.IsDBNull(ord) ? null : r.GetInt64(ord);
    }

    private static DateTime? GetNullableDateTime(SqlDataReader r, string col)
    {
        var ord = r.GetOrdinal(col);
        return r.IsDBNull(ord) ? null : r.GetDateTime(ord);
    }
}
