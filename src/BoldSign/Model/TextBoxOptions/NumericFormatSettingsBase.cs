// <copyright file="NumericFormatSettingsBase.cs" company="Syncfusion Inc">
// Copyright (c) Syncfusion Inc. All rights reserved.
// </copyright>

namespace BoldSign.Api.Model.TextBoxOptions
{
    using System.ComponentModel.DataAnnotations;
    using System.Runtime.Serialization;

    /// <summary>
    /// Represents the format settings shared by number and currency format settings.
    /// </summary>
    [DataContract]
    public class NumericFormatSettingsBase
    {
        /// <summary>
        /// Gets or sets the character used to separate digit groups, as one of the
        /// <see cref="TextBoxOptions.GroupSeparator"/> values. Leave it null to use the server default (Comma).
        /// </summary>
        [DataMember(Name = "groupSeparator", EmitDefaultValue = false)]
        public string GroupSeparator { get; set; }

        /// <summary>
        /// Gets or sets the number of decimal places to be displayed.
        /// The allowed range is 0 to 5.
        /// </summary>
        [Range(0, 5)]
        [DataMember(Name = "decimalPlaces", EmitDefaultValue = true)]
        public int DecimalPlaces { get; set; }

        /// <summary>
        /// Gets or sets the character used to separate whole and fractional parts, as one of the
        /// <see cref="TextBoxOptions.DecimalSeparator"/> values. Leave it null to use the server default (Dot).
        /// </summary>
        [DataMember(Name = "decimalSeparator", EmitDefaultValue = false)]
        public string DecimalSeparator { get; set; }

        /// <summary>
        /// Gets or sets the digit grouping pattern, as one of the <see cref="TextBoxOptions.DigitGrouping"/> values:
        /// Thousand (groups of 3 digits), Lakh (Indian grouping), Wan (groups of 4 digits) or None.
        /// Leave it null to use the server default (Thousand).
        /// </summary>
        [DataMember(Name = "digitGrouping", EmitDefaultValue = false)]
        public string DigitGrouping { get; set; }
    }
}
