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

        /// <summary>
        /// Google ID tokens. The server no longer accepts them; Google sign-in goes through <see cref="Federated"/>.
        /// </summary>
        Google = 2,

        /// <summary>
        /// ID tokens this server signs after a browser sign-in with an external provider (Google, LINE, ...).
        /// One value covers every such provider, so adding one changes only the server.
        /// </summary>
        Federated = 3,
    }
}
