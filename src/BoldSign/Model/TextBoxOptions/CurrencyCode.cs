// <copyright file="CurrencyCode.cs" company="Syncfusion Inc">
// Copyright (c) Syncfusion Inc. All rights reserved.
// </copyright>

namespace BoldSign.Api.Model.TextBoxOptions
{
    /// <summary>
    /// The values for <c>currencyCode</c>: ISO 4217 currency codes.
    /// These are string constants rather than an enum, so a currency the server adds later
    /// does not break reading a response with an older SDK.
    /// </summary>
    public static class CurrencyCode
    {
        /// <summary>
        /// United States Dollar ($).
        /// </summary>
        public const string USD = "USD";

        /// <summary>
        /// Australian Dollar (A$).
        /// </summary>
        public const string AUD = "AUD";

        /// <summary>
        /// Brazilian Real (R$).
        /// </summary>
        public const string BRL = "BRL";

        /// <summary>
        /// Canadian Dollar (C$).
        /// </summary>
        public const string CAD = "CAD";

        /// <summary>
        /// Swiss Franc (CHF).
        /// </summary>
        public const string CHF = "CHF";

        /// <summary>
        /// Colombian Peso (COL$).
        /// </summary>
        public const string COP = "COP";

        /// <summary>
        /// Euro (€).
        /// </summary>
        public const string EUR = "EUR";

        /// <summary>
        /// British Pound (£).
        /// </summary>
        public const string GBP = "GBP";

        /// <summary>
        /// Indian Rupee (₹).
        /// </summary>
        public const string INR = "INR";

        /// <summary>
        /// Japanese Yen (¥).
        /// </summary>
        public const string JPY = "JPY";

        /// <summary>
        /// Mexican Peso (MX$).
        /// </summary>
        public const string MXN = "MXN";

        /// <summary>
        /// Chinese Renminbi (¥).
        /// </summary>
        public const string CNY = "CNY";

        /// <summary>
        /// Singapore Dollar (S$).
        /// </summary>
        public const string SGD = "SGD";

        /// <summary>
        /// Vietnamese Dong (₫).
        /// </summary>
        public const string VND = "VND";

        /// <summary>
        /// South Korean Won (₩).
        /// </summary>
        public const string KRW = "KRW";
    }
}
