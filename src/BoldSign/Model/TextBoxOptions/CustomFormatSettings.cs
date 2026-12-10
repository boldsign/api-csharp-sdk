// <copyright file="CustomFormatSettings.cs" company="Syncfusion Inc">
// Copyright (c) Syncfusion Inc. All rights reserved.
// </copyright>

namespace BoldSign.Api.Model.TextBoxOptions
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Runtime.Serialization;
    using Newtonsoft.Json;

    /// <summary>
    /// CustomFormatSettings dto.
    /// </summary>
    [DataContract]
    public class CustomFormatSettings
    {
        /// <summary>
        /// Gets or sets the array of block lengths.
        /// Each block length must be between 1 and 16, with up to 8 blocks. Defaults to [4, 4, 4].
        /// </summary>
        [MaxLength(8)]
        [DataMember(Name = "blockLengths", EmitDefaultValue = false)]
        [JsonProperty("blockLengths", ObjectCreationHandling = ObjectCreationHandling.Replace)]
        public List<int> BlockLengths { get; set; } = new List<int> { 4, 4, 4 };

        /// <summary>
        /// Gets or sets a value indicating whether numbers are allowed.
        /// </summary>
        [DataMember(Name = "allowNumbers", EmitDefaultValue = false)]
        public bool AllowNumbers { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether uppercase letters are allowed.
        /// </summary>
        [DataMember(Name = "allowUppercase", EmitDefaultValue = false)]
        public bool AllowUppercase { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether lowercase letters are allowed.
        /// </summary>
        [DataMember(Name = "allowLowercase", EmitDefaultValue = false)]
        public bool AllowLowercase { get; set; }

        /// <summary>
        /// Gets or sets the static prefix to prepend to the input.
        /// The maximum length is 30 characters.
        /// </summary>
        [StringLength(30)]
        [DataMember(Name = "prefix", EmitDefaultValue = false)]
        public string Prefix { get; set; }

        /// <summary>
        /// Gets or sets the character used to separate the blocks, as one of the
        /// <see cref="TextBoxOptions.BlockSeparator"/> values. Leave it null to use the server default (Dash).
        /// </summary>
        [DataMember(Name = "blockSeparator", EmitDefaultValue = false)]
        public string BlockSeparator { get; set; }
    }
}
