namespace UnoChessShared.Protocol.Codes
{
    /// <summary>
    /// A version stamp of this Shared package that the client sends at login so the server can demand an update.
    /// </summary>
    public static class SharedVersion
    {
        /// <summary>
        /// Must equal "version" in the root package.json; bump both together.
        /// </summary>
        public const string Value = "1.0.0";
    }
}
