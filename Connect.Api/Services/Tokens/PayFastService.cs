using System.Net;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;

namespace Connect.Api.Services.Tokens;

public class PayFastService(IOptions<PayFastOptions> options, IHttpClientFactory httpClientFactory)
{
    private readonly PayFastOptions _opts = options.Value;

    // Known PayFast ITN source IPs (production)
    private static readonly HashSet<string> PayFastIps =
    [
        "197.97.145.144", "197.97.145.145", "197.97.145.146", "197.97.145.147",
        "197.97.145.148", "197.97.145.149", "197.97.145.150", "197.97.145.151",
        "197.97.145.152", "197.97.145.153", "197.97.145.154", "197.97.145.155",
        "197.97.145.156", "197.97.145.157", "197.97.145.158", "197.97.145.159",
        "41.74.179.192",  "41.74.179.193",  "41.74.179.194",  "41.74.179.195",
        "41.74.179.196",  "41.74.179.197",  "41.74.179.198",  "41.74.179.199",
        "41.74.179.200",  "41.74.179.201",  "41.74.179.202",  "41.74.179.203",
        "41.74.179.204",  "41.74.179.205",  "41.74.179.206",  "41.74.179.207"
    ];

    /// <summary>
    /// Builds the signed form fields to POST to PayFast.
    /// </summary>
    public Dictionary<string, string> BuildPaymentFields(
        int purchaseId, decimal amountZar, string itemName, string buyerEmail)
    {
        var fields = new Dictionary<string, string>
        {
            ["merchant_id"]   = _opts.MerchantId,
            ["merchant_key"]  = _opts.MerchantKey,
            ["return_url"]    = _opts.ReturnUrl,
            ["cancel_url"]    = _opts.CancelUrl,
            ["notify_url"]    = _opts.NotifyUrl,
            ["email_address"] = buyerEmail,
            ["m_payment_id"]  = purchaseId.ToString(),
            ["amount"]        = amountZar.ToString("F2"),
            ["item_name"]     = itemName,
        };

        fields["signature"] = GenerateSignature(fields);
        return fields;
    }

    /// <summary>
    /// Validates a PayFast ITN POST.
    /// Returns true when the ITN is genuine and payment is complete.
    /// </summary>
    public async Task<bool> ValidateItnAsync(
        IReadOnlyDictionary<string, string> itnData,
        string? requestIp,
        CancellationToken ct)
    {
        // 1. IP check (skip in sandbox)
        if (!_opts.Sandbox && requestIp is not null && !PayFastIps.Contains(requestIp))
            return false;

        // 2. Signature check
        var receivedSignature = itnData.GetValueOrDefault("signature");
        var dataWithoutSig    = itnData
            .Where(kv => kv.Key != "signature")
            .ToDictionary(kv => kv.Key, kv => kv.Value);

        var expectedSignature = GenerateSignature(dataWithoutSig);
        if (!string.Equals(receivedSignature, expectedSignature, StringComparison.OrdinalIgnoreCase))
            return false;

        // 3. Payment status check
        if (itnData.GetValueOrDefault("payment_status") != "COMPLETE")
            return false;

        // 4. Server-side verification with PayFast
        var verifyUrl = _opts.Sandbox
            ? "https://sandbox.payfast.co.za/eng/query/validate"
            : "https://www.payfast.co.za/eng/query/validate";

        var postBody  = string.Join("&", dataWithoutSig.Select(kv =>
            $"{WebUtility.UrlEncode(kv.Key)}={WebUtility.UrlEncode(kv.Value)}"));

        var client   = httpClientFactory.CreateClient();
        var response = await client.PostAsync(
            verifyUrl,
            new StringContent(postBody, Encoding.UTF8, "application/x-www-form-urlencoded"),
            ct);

        var body = await response.Content.ReadAsStringAsync(ct);
        return body.Trim() == "VALID";
    }

    private string GenerateSignature(IReadOnlyDictionary<string, string> fields)
    {
        var queryString = string.Join("&", fields.Select(kv =>
            $"{WebUtility.UrlEncode(kv.Key)}={WebUtility.UrlEncode(kv.Value)}"));

        if (!string.IsNullOrEmpty(_opts.PassPhrase))
            queryString += $"&passphrase={WebUtility.UrlEncode(_opts.PassPhrase)}";

        var hash = MD5.HashData(Encoding.UTF8.GetBytes(queryString));
        return Convert.ToHexString(hash).ToLowerInvariant();
    }
}
