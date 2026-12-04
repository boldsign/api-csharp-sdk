// <copyright file="BlockSeparator.cs" company="Syncfusion Inc">
// Copyright (c) Syncfusion Inc. All rights reserved.
// </copyright>

namespace BoldSign.Api.Model.TextBoxOptions
{
    /// <summary>
    /// The values for <c>blockSeparator</c>: the character that separates the blocks of a custom format.
    /// These are string constants rather than an enum, so a value the server adds later
    /// does not break reading a response with an older SDK.
    /// </summary>
    public static class BlockSeparator
    {
        /// <summary>
        /// Dash ("-") as block separator.
        /// </summary>
        public const string Dash = "Dash";

        /// <summary>
        /// Dot (".") as block separator.
        /// </summary>
        public const string Dot = "Dot";

        /// <summary>
        /// Space (" ") as block separator.
        /// </summary>
        public const string Space = "Space";

        /// <summary>
        /// Slash ("/") as block separator.
        /// </summary>
        public const string Slash = "Slash";

        /// <summary>
        /// Colon (":") as block separator.
        /// </summary>
        public const string Colon = "Colon";

        /// <summary>
        /// Underscore ("_") as block separator.
        /// </summary>
        public const string Underscore = "Underscore";
    }
}
