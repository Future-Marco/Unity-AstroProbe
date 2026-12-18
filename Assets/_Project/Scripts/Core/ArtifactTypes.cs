using System;
using System.Collections.Generic;
using UnityEngine;

namespace AstroProbe.Core
{
    public enum ArtifactKind { Datacore, Probe, Relic, Obelisk, Orb, Cell, Repair }

    public sealed class ArtifactType
    {
        public ArtifactKind Kind;
        public string Name;
        public int Value;          // 0 = kein Punktwert (Energiezelle, Reparatur)
        public Color32 Color;
        public int Weight;
        public bool IsCargo;
        public float SpeedMin, SpeedMax;
        public float Lifetime;     // 0 = unbegrenzt
        public string Desc;
        public Func<string> Names; // null = Name des Typs

        public string RollName() => Names != null ? Names() : Name;
    }

    /// <summary>Artefakt-Typen 1:1 aus TYPES (Vorlage L681-715). Die Reihenfolge ist für die gewichtete Auswahl relevant.</summary>
    public static class ArtifactTypes
    {
        static Color32 Hex(uint c) => new Color32((byte)(c >> 16), (byte)(c >> 8), (byte)c, 0xff);

        public static readonly IReadOnlyList<ArtifactType> All = new[]
        {
            new ArtifactType {
                Kind = ArtifactKind.Datacore, Name = "Datenkern", Value = 80, Color = Hex(0x33ff99), Weight = 34, IsCargo = true,
                SpeedMin = 1.5f, SpeedMax = 3.5f,
                Names = () => "Fragment " + Mathf.FloorToInt(MathUtil.Rand(4096, 65535)).ToString("X"),
                Desc = "Speicherkristalle verschollener Expeditionen",
            },
            new ArtifactType {
                Kind = ArtifactKind.Probe, Name = "Antike Raumsonde", Value = 150, Color = Hex(0xffc857), Weight = 28, IsCargo = true,
                SpeedMin = 1.5f, SpeedMax = 3f,
                Names = () => MathUtil.Pick(new[] { "Hermes-7", "Kepler-Relais", "Odyssee IV", "Vesta-Lander", "Aurora-2", "Nomade-9", "Pfadfinder-X", "Ikarus-3", "Tethys-1", "Herold-12" }),
                Desc = "Frühe Erkundungssonden der Menschheit",
            },
            new ArtifactType {
                Kind = ArtifactKind.Relic, Name = "Xeno-Relikt", Value = 300, Color = Hex(0xb066ff), Weight = 14, IsCargo = true,
                SpeedMin = 2f, SpeedMax = 4f,
                Names = () => MathUtil.Pick(new[] { "Kristallherz der Vael", "Resonanzspirale", "Singender Knoten", "Sternenschlüssel", "Echo der Ohm’ri" }),
                Desc = "Technologie einer unbekannten Zivilisation",
            },
            new ArtifactType {
                Kind = ArtifactKind.Obelisk, Name = "Obelisk-Splitter", Value = 450, Color = Hex(0x55e0ff), Weight = 7, IsCargo = true,
                SpeedMin = 2f, SpeedMax = 4f,
                Names = () => MathUtil.Pick(new[] { "Glyphe der Ersten", "Stilles Fragment", "Leuchtende Säule", "Wächterstein" }),
                Desc = "Rätselhafte Bruchstücke mit leuchtenden Runen",
            },
            new ArtifactType {
                Kind = ArtifactKind.Orb, Name = "Singularitätskern", Value = 800, Color = Hex(0xff4fd8), Weight = 3, IsCargo = true,
                SpeedMin = 5f, SpeedMax = 8f, Lifetime = 14f,
                Names = () => "Klasse " + MathUtil.Pick(new[] { "Ω", "Σ", "Ψ" }) + "-" + Mathf.FloorToInt(MathUtil.Rand(1, 99)),
                Desc = "Extrem selten, instabil – verschwindet nach kurzer Zeit",
            },
            new ArtifactType {
                Kind = ArtifactKind.Cell, Name = "Energiezelle", Color = Hex(0xffe14d), Weight = 9, IsCargo = false,
                SpeedMin = 1.5f, SpeedMax = 3f,
                Desc = "+50 Energie",
            },
            new ArtifactType {
                Kind = ArtifactKind.Repair, Name = "Reparatur-Drohne", Color = Hex(0xff5a5a), Weight = 5, IsCargo = false,
                SpeedMin = 1.5f, SpeedMax = 3f,
                Desc = "+1 Hülle",
            },
        };

        public static ArtifactType Get(ArtifactKind kind) => All[(int)kind];
    }
}
