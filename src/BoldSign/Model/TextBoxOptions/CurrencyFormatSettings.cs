// <copyright file="CurrencyFormatSettings.cs" company="Syncfusion Inc">
// Copyright (c) Syncfusion Inc. All rights reserved.
// </copyright>

namespace BoldSign.Api.Model.TextBoxOptions
{
    using System.Runtime.Serialization;

    /// <summary>
    /// CurrencyFormatSettings dto.
    /// </summary>
    [DataContract]
    public class CurrencyFormatSettings : NumericFormatSettingsBase
    {
        /// <summary>
        /// Gets or sets the ISO 4217 currency code, as one of the <see cref="TextBoxOptions.CurrencyCode"/> values.
        /// Leave it null to use the server default (USD).
        /// </summary>
        [DataMember(Name = "currencyCode", EmitDefaultValue = false)]
        public string CurrencyCode { get; set; }

        /// <summary>
        /// Gets or sets how the currency is displayed (symbol, code or both), as one of the
        /// <see cref="TextBoxOptions.CurrencyDisplay"/> values. Leave it null to use the server default (SymbolOnly).
        /// </summary>
        [DataMember(Name = "currencyDisplay", EmitDefaultValue = false)]
        public string CurrencyDisplay { get; set; }
    }
}
