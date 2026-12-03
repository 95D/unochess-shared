using MagicOnion;
using UnoChessShared.Protocol.Codes;
using UnoChessShared.Protocol.Payloads.Common;

namespace UnoChessShared.Protocol.Services
{
    /// <summary>
    /// A unary service that links more identities to the caller's account.
    /// </summary>
    public interface IIdentityLinkService : IService<IIdentityLinkService>
    {
        /// <summary>
        /// Links the identity in the ID token to the caller's account as another way to sign in.
        /// Fails with InvalidIdToken or IdentityAlreadyLinked.
        /// </summary>
        UnaryResult<CommandResultPayload> LinkIdentityAsync(
            IdentityProvider provider,
            string idToken
        );
    }
}
