namespace UnoChessShared.Protocol.Codes
{
    /// <summary>
    /// A wire enum of identity providers whose ID tokens the server verifies.
    /// None is not a provider and fails with InvalidArgument.
    /// </summary>
    public enum IdentityProvider : byte
    {
        None = 0,

        /// <summary>
        /// ID tokens issued and signed by this server.
        /// </summary>
        Guest = 1,

        Google = 2,
    }
}
