using UnityEngine;

namespace AstroProbe.Core
{
    /// <summary>
    /// Alle Spielzahlen 1:1 aus der Vorlage F:\workspace\Claude\AstroProbe\index.html.
    /// Die Zeilenangaben (L…) verweisen auf die Stelle in der Vorlage. Werte hier nicht "verbessern".
    /// </summary>
    public static class GameConstants
    {
        // ---------- Kamera & Spielfeld (L201-210) ----------
        public const float CamDistance = 80f;      // CAM_Z
        public const float CamFov = 50f;           // vertikal, wie THREE.PerspectiveCamera
        public const float CamNear = 1f;
        public const float CamFar = 500f;
        public static readonly Color32 Background = new Color32(0x02, 0x03, 0x0a, 0xff); // L199
        public const float MaxFrameDt = 0.05f;     // L1627

        // ---------- Allgemein (L673-679) ----------
        public const int MaxHull = 4;
        public const int CargoMax = 4;
        public const float BeamRange = 17f;
        public const float BeamHalfDeg = 32f;
        public static readonly float CosBeamHalf = Mathf.Cos(BeamHalfDeg * Mathf.Deg2Rad);
        public const float BeamNearRange = 4f;     // L1377/L1540: im Nahbereich zählt der Kegel nicht
        public const float DockRadius = 6.5f;
        public const float StationShield = 7.6f;

        // ---------- Schiff (L1081, L1385-1433) ----------
        public static readonly Vector2 ShipStartPos = new Vector2(0f, -11f);
        public const float ShipStartAngle = Mathf.PI;
        public const float ShipStartInvuln = 2.5f;
        public const float ShipZ = 0.5f;           // Vorlage +z = zur Kamera; in Unity als -z
        public const float ShipTurnRate = 3.8f;    // rad/s
        public const float ShipThrustAccel = 30f;
        public const float ShipBrakeRate = 2.4f;   // v *= exp(-2.4 dt)
        public const float ShipDrag = 0.22f;       // v *= exp(-0.22 dt)
        public const float ShipMaxSpeed = 34f;
        public const float ShipWrapMargin = 1.5f;
        public const float ShipBankAmount = 0.45f;
        public const float ShipBankResponse = 6f;
        public const float ShipInvulnBlinkRate = 14f;
        public const float ShipHitRadius = 1.1f;          // Treffer: d < r * 0.85 + 1.1 (L1462)
        public const float AsteroidHitRadiusFactor = 0.85f;
        public const float CollectRadius = 2.5f;          // L1583

        // ---------- Energie & Impuls (L748, L1223-1237, L1436-1438) ----------
        public const float EnergyMax = 100f;
        public const float BeamDrain = 13f;
        public const float EnergyRegen = 5f;
        public const float EnergyRegenDocked = 40f;
        public const float PulseCost = 25f;
        public const float PulseCooldown = 5f;
        public const float PulseRadius = 18f;
        public const float PulseForceBase = 26f;   // f = ((1 - d/18) * 26 + 6) * (3.2 / r)
        public const float PulseForceMin = 6f;
        public const float PulseForceRadiusRef = 3.2f;

        // ---------- Station (L1466-1477) ----------
        public const float StationRepairInterval = 4f;

        // ---------- Treffer (L1194-1221) ----------
        public const float HitKnockback = 15f;
        public const float HitAsteroidVelTransfer = 0.4f;
        public const float HitAsteroidPush = 3f;   // a.v -= n * 3 * (4 / a.r)
        public const float HitAsteroidPushRadiusRef = 4f;
        public const float HitInvuln = 2.2f;
        public const float DieTime = 2.4f;
        public const float LostArtifactSpeed = 8f;

        // ---------- Asteroiden (L801-822, L1480-1527) ----------
        public const float AsteroidRadiusMin = 1.8f;
        public const float AsteroidRadiusMax = 4.8f;
        public const float AsteroidSpeedMin = 2.5f;
        public const float AsteroidSpeedMax = 5.5f;
        public const float AsteroidSectorSpeedUp = 0.12f;
        public const float AsteroidSpinMax = 0.8f;
        public const float AsteroidMaxSpeed = 20f;
        public const float AsteroidSpawnRate = 0.7f;
        public const float AsteroidLeaveRate = 0.8f;
        public const float AsteroidFreeSpotShip = 18f;
        public const float AsteroidFreeSpotStation = 14f;
        public const float AsteroidOverlapFactor = 0.88f;
        public const float AsteroidRestitution = 1.9f; // 1 + e, e = 0.9
        public const float AsteroidShieldFactor = 0.8f;
        public const int AsteroidMaxCount = 18;
        public const int MenuAsteroids = 7;

        // ---------- Artefakte (L837-872, L1142-1172, L1529-1596) ----------
        public const float ArtifactSpawnRate = 1.6f;
        public const float ArtifactSpawnIntervalMin = 1.6f;
        public const float ArtifactSpawnIntervalMax = 3.4f;
        public const float ArtifactFreeSpotShip = 16f;
        public const float ArtifactFreeSpotStation = 12f;
        public const float ArtifactWrapMargin = 2.5f;
        public const float BeamPullBase = 12f;     // pull = 12 + 12 * (1 - d / BEAM_RANGE)
        public const float BeamPullExtra = 12f;
        public const float BeamPullResponse = 3.2f;
        public const float CargoFullPush = 7f;
        public const float MessageCooldown = 1.2f;
        public const int MenuArtifacts = 5;
        public const int MenuMaxField = 6;
        public const int StartArtifacts = 3;

        // ---------- Ablauf (L1095, L1109-1130, L1668, L1678) ----------
        public const float DeliveryMultiplierStep = 0.25f;
        public const int SectorBonusPerSector = 500;
        public const int SectorBonusPerHull = 100;
        public const float WarpTime = 3.6f;
        public const float WarpInvuln = 5f;
        public const float MenuIdleDemoStart = 45f;
        public const float DemoExitDelay = 0.4f;

        public const string BestScoreKey = "astroprobe.best";
    }

    /// <summary>Regelformeln aus der Vorlage.</summary>
    public static class GameRules
    {
        /// <summary>questQuota (L1095)</summary>
        public static int Quota(int sector) => 3 + sector * 2;

        /// <summary>spawnAsteroidField (L820)</summary>
        public static int AsteroidCount(int sector) => Mathf.Min(GameConstants.AsteroidMaxCount, 4 + sector * 2);

        /// <summary>sectorComplete (L1112)</summary>
        public static int SectorBonus(int sector, int hull) =>
            GameConstants.SectorBonusPerSector * sector + hull * GameConstants.SectorBonusPerHull;

        /// <summary>deliver (L1177)</summary>
        public static float DeliveryMultiplier(int count) => 1f + GameConstants.DeliveryMultiplierStep * (count - 1);

        /// <summary>Asteroiden-Tempofaktor (L804)</summary>
        public static float AsteroidSpeedFactor(int sector) => 1f + GameConstants.AsteroidSectorSpeedUp * (sector - 1);

        /// <summary>Maximale Artefaktzahl im Feld (L1591)</summary>
        public static int MaxArtifactField(bool menu, int sector) =>
            menu ? GameConstants.MenuMaxField : 5 + sector / 2;
    }
}
