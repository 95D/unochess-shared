using MagicOnion;
using UnoChessShared.Protocol.Codes;
using UnoChessShared.Protocol.Payloads.Account;
using UnoChessShared.Protocol.Payloads.Common;

namespace UnoChessShared.Protocol.Services
{
    /// <summary>
    /// A unary service that registers accounts and manages their sign-in sessions.
    /// </summary>
    public interface IAccountService : IService<IAccountService>
    {
        /// <summary>
        /// Issues the ID token of a new guest identity that no account owns yet.
        /// </summary>
        UnaryResult<GuestIdTokenResultPayload> IssueGuestIdTokenAsync();

        /// <summary>
        /// Creates an account linked to the identity in the ID token, without starting a session.
        /// Fails with InvalidIdToken, IdentityAlreadyLinked or InvalidNickname.
        /// </summary>
        UnaryResult<RegisterResultPayload> RegisterAsync(
            IdentityProvider provider,
            string idToken,
            string nickname,
            string sharedVersion
        );

        /// <summary>
        /// Starts a new session for the account linked to the identity in the ID token;
        /// also the only way back in once the refresh token is lost. Fails with InvalidIdToken or AccountNotFound.
        /// </summary>
        UnaryResult<SessionResultPayload> SignInAsync(
            IdentityProvider provider,
            string idToken,
            string sharedVersion
        );

        /// <summary>
        /// Rotates the refresh token. A replaced token presented again within 5 minutes, while its successor
        /// is unused, returns that successor so a lost response can be retried; any other reuse revokes every token
        /// of the same sign-in and fails with RefreshTokenReused. An unknown, expired or revoked token fails with
        /// InvalidRefreshToken.
        /// </summary>
        UnaryResult<SessionResultPayload> RefreshSessionAsync(
            string refreshToken,
            string sharedVersion
        );

        /// <summary>
        /// Ends the session by revoking every token of the same sign-in.
        /// Unknown or already revoked tokens also succeed, so retries are safe.
        /// </summary>
        UnaryResult<CommandResultPayload> RevokeSessionAsync(string refreshToken);
    }
}
