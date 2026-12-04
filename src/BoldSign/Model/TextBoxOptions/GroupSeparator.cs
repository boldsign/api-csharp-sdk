// <copyright file="GroupSeparator.cs" company="Syncfusion Inc">
// Copyright (c) Syncfusion Inc. All rights reserved.
// </copyright>

namespace BoldSign.Api.Model.TextBoxOptions
{
    /// <summary>
    /// The values for <c>groupSeparator</c>: the character that separates digit groups.
    /// These are string constants rather than an enum, so a value the server adds later
    /// does not break reading a response with an older SDK.
    /// </summary>
    public static class GroupSeparator
    {
        /// <summary>
        /// Comma (",") as group separator.
        /// </summary>
        public const string Comma = "Comma";

        /// <summary>
        /// Dot (".") as group separator.
        /// </summary>
        public const string Dot = "Dot";

        /// <summary>
        /// Space (" ") as group separator.
        /// </summary>
        public const string Space = "Space";

        /// <summary>
        /// Apostrophe ("'") as group separator.
        /// </summary>
        public const string Apostrophe = "Apostrophe";
    }
}
