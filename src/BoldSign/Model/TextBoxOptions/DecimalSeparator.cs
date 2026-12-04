// <copyright file="DecimalSeparator.cs" company="Syncfusion Inc">
// Copyright (c) Syncfusion Inc. All rights reserved.
// </copyright>

namespace BoldSign.Api.Model.TextBoxOptions
{
    /// <summary>
    /// The values for <c>decimalSeparator</c>: the character that separates the whole and fractional parts.
    /// These are string constants rather than an enum, so a value the server adds later
    /// does not break reading a response with an older SDK.
    /// </summary>
    public static class DecimalSeparator
    {
        /// <summary>
        /// Dot (".") as decimal separator.
        /// </summary>
        public const string Dot = "Dot";

        /// <summary>
        /// Comma (",") as decimal separator.
        /// </summary>
        public const string Comma = "Comma";
    }
}
