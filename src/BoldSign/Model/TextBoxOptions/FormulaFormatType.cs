// <copyright file="FormulaFormatType.cs" company="Syncfusion Inc">
// Copyright (c) Syncfusion Inc. All rights reserved.
// </copyright>

namespace BoldSign.Api.Model.TextBoxOptions
{
    /// <summary>
    /// The values for <c>formulaFormatType</c>: how a formula field formats its result.
    /// These are string constants rather than an enum, so a value the server adds later
    /// does not break reading a response with an older SDK.
    /// </summary>
    public static class FormulaFormatType
    {
        /// <summary>
        /// No formatting. The result is shown as it is.
        /// </summary>
        public const string None = "None";

        /// <summary>
        /// Number formatting, using numberFormatSettings.
        /// </summary>
        public const string Number = "Number";

        /// <summary>
        /// Date and time formatting, using dateFormat and timeFormat.
        /// </summary>
        public const string DateTime = "DateTime";

        /// <summary>
        /// Currency formatting, using currencyFormatSettings.
        /// </summary>
        public const string Currency = "Currency";
    }
}
