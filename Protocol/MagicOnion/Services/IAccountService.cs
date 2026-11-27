using MagicOnion;
using UnoChessShared.Protocol.Payloads.Account;
using UnoChessShared.Protocol.Payloads.Common;

namespace UnoChessShared.Protocol.Services
{
    /// <summary>
    /// A unary service for guest accounts, where logins prove identity with the guest secret and other calls with the access token
    /// (the public playerId is never a credential).
    /// </summary>
    public interface IAccountService : IService<IAccountService>
    {
        /// <summary>
        /// Anonymous. Creates a guest account and returns its guest secret together with the first session.
        /// sharedVersion is <see cref="Codes.SharedVersion.Value"/>; a mismatch fails with UpdateRequired.
        /// </summary>
        UnaryResult<GuestAccountPayload> CreateGuestAsync(string nickname, string sharedVersion);

        /// <summary>
        /// Anonymous. Issues a new session for the account that owns the guest secret; also used to renew an expiring token.
        /// sharedVersion is <see cref="Codes.SharedVersion.Value"/>; a mismatch fails with UpdateRequired.
        /// </summary>
        UnaryResult<LoginResultPayload> LoginGuestAsync(string guestSecret, string sharedVersion);

        /// <summary>
        /// Authenticated. Changes the caller's nickname; the server normalizes it before saving.
        /// </summary>
        UnaryResult<CommandResultPayload> SetNicknameAsync(string nickname);
    }
}
