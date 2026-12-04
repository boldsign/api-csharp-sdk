// <copyright file="DigitGrouping.cs" company="Syncfusion Inc">
// Copyright (c) Syncfusion Inc. All rights reserved.
// </copyright>

namespace BoldSign.Api.Model.TextBoxOptions
{
    /// <summary>
    /// The values for <c>digitGrouping</c>: how the digits of a number are grouped.
    /// These are string constants rather than an enum, so a value the server adds later
    /// does not break reading a response with an older SDK.
    /// </summary>
    public static class DigitGrouping
    {
        /// <summary>
        /// Groups of three digits, for example 1,234,567.
        /// </summary>
        public const string Thousand = "Thousand";

        /// <summary>
        /// Indian grouping, for example 12,34,567.
        /// </summary>
        public const string Lakh = "Lakh";

        /// <summary>
        /// Groups of four digits, for example 123,4567.
        /// </summary>
        public const string Wan = "Wan";

        /// <summary>
        /// No grouping.
        /// </summary>
        public const string None = "None";
    }
}
