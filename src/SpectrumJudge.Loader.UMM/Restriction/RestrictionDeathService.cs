using System;

namespace SpectrumJudge
{
    internal static class RestrictionDeathService
    {
        internal static bool TryKill(
            scrPlanet planet,
            HitCaptureContext context,
            string reason)
        {
            if (planet == null || context == null)
                return false;

            bool automated =
                context.Automated ||
                AutoPlayRuntimeService.IsGlobalActive ||
                GameAccess.IsAutoTile(planet);

            if (AutoPlayRuntimeService.ProtectionAndCorrectionEnabled &&
                automated)
            {
                return false;
            }

            if (!TryResolveTargetPlayer(
                planet,
                context.PlayerId,
                out scrPlayer targetPlayer))
            {
                RestrictionRuntimeService.LogKillFailure(
                    "could not resolve the triggering player.");
                return false;
            }

            try
            {
                targetPlayer.DieByHitbox(null);
                return true;
            }
            catch (Exception ex)
            {
                RestrictionRuntimeService.LogKillFailure(
                    (string.IsNullOrEmpty(reason) ? string.Empty : reason + ": ") +
                    ex.GetType().Name + " - " + ex.Message);
                return false;
            }
        }

        private static bool TryResolveTargetPlayer(
            scrPlanet planet,
            int playerId,
            out scrPlayer player)
        {
            player = planet.player;
            if (player != null)
                return true;

            return GameAccess.TryGetPlayer(playerId, out player);
        }
    }
}
