// <copyright file="CurrencyDisplay.cs" company="Syncfusion Inc">
// Copyright (c) Syncfusion Inc. All rights reserved.
// </copyright>

namespace BoldSign.Api.Model.TextBoxOptions
{
    /// <summary>
    /// The values for <c>currencyDisplay</c>: how the currency is shown next to the amount.
    /// These are string constants rather than an enum, so a value the server adds later
    /// does not break reading a response with an older SDK.
    /// </summary>
    public static class CurrencyDisplay
    {
        /// <summary>
        /// Only the currency symbol, for example $1000.
        /// </summary>
        public const string SymbolOnly = "SymbolOnly";

        /// <summary>
        /// Only the currency code, for example 1000 USD.
        /// </summary>
        public const string CodeOnly = "CodeOnly";

        /// <summary>
        /// Both the symbol and the code, for example $1000 USD.
        /// </summary>
        public const string SymbolAndCode = "SymbolAndCode";

        /// <summary>
        /// No currency symbol or code.
        /// </summary>
        public const string None = "None";
    }
}
