--[[
Monster Action Moves
Generated from the 1.23b client command sheet
--]]
Moves = {
    Genus = {
        [1] = { Action.HeadButt, Action.AlpineFury }, -- Aldgoat
        [2] = { Action.Stampede, Action.Hoofkick }, -- Antelope
        [3] = { Action.MidnightHowl, Action.ThreateningGrowl, Action.FoulBite, Action.SanguineBite }, -- Wolf
        [4] = { Action.Kibosh, Action.Sandspray, Action.Misdirection }, -- Opo-opo
        [5] = { Action.ChargedWhisker, Action.Blaster, Action.ChaoticEye, Action.WhiskerCharge }, -- Coeurl
        [6] = { Action.ViolentSneeze, Action.Beatdown, Action.Inhale }, -- Goobbue
        [7] = { Action.Lullaby, Action.DreamBubble }, -- Sheep
        [9] = { Action.RecklessCharge, Action.Bristle, Action.BellowingGrunt }, -- Boar
        [11] = { Action.HairBall, Action.Furfall, Action.Fursquall }, -- Mole
        [13] = { Action.N1000Needles, Action.TenderThrust, Action.SunSpines, Action.DesertRespite }, -- Cactuar
        [14] = { Action.SlumberCloud, Action.HyphaWhip, Action.QueasyCloud }, -- Funguar
        [15] = { Action.Germinate, Action.Seedspray, Action.Sough }, -- Flytrap
        [16] = { Action.SourBreath, Action.VineProbe, Action.SweepingLash, Action.TendrilTremor, Action.BadBreath, Action.SweetBreath }, -- Morbol
        [17] = { Action.RageOfTheDeep, Action.FeedingFrenzy }, -- Angler
        [18] = { Action.RanineStare, Action.SlimySecretion, Action.LividLap, Action.GutPress, Action.RanineGlare }, -- Gigantoad
        [19] = { Action.MortalMist }, -- Salamander
        [20] = { Action.BindingTendrils, Action.NumbingTendrils }, -- Jellyfish
        [21] = { Action.ViscousDischarge, Action.MucousDischarge }, -- Slug
        [22] = { Action.ClawGuard, Action.BubbleShower, Action.Backclip }, -- Crab
        [23] = { Action.Devastate, Action.Decimate, Action.Pulverize, Action.Scrutinize, Action.Infuriate }, -- Amalj'aa
        [24] = { Action.WindClaw, Action.Updraft, Action.SunsetPlumes, Action.SwiftGust, Action.SwiftGale }, -- Ixal
        [25] = { Action.Yawn, Action.FlyingMarlin }, -- Qiqirn
        [26] = { Action.BombToss, Action.HailMary, Action.FirecrackerShower }, -- Goblin
        [27] = { Action.TitansSoul, Action.TitansAnger, Action.TitansBoon }, -- Kobold
        [28] = { Action.LayOfTheLeaves, Action.WoodlandLullaby }, -- Sylph
        [30] = { Action.Smoulder, Action.Surge, Action.RagingHorn, Action.BurningCyclone, Action.Levinshower, Action.FlamesOfDefiance, Action.BoltOfDefiance, Action.SerpentineTail }, -- Drake
        [31] = { Action.ColdGaze, Action.StoneGaze, Action.SandBreath, Action.HeavyStomp, Action.BodySlam, Action.WallOfScales }, -- Basilisk
        [32] = { Action.RipperFang, Action.FoulBreath23030, Action.ScytheTail }, -- Raptor
        [33] = { Action.TrapJaws, Action.Stridulation, Action.MandibleBite, Action.FormicPheromones }, -- Antling
        [34] = { Action.RotBreath, Action.CloudOfPestilence }, -- Swarm
        [35] = { Action.StickyWeb }, -- Diremite
        [37] = { Action.CorrosiveSpit, Action.BrainSpike }, -- Gnat
        [38] = { Action.Spoil }, -- Beetle
        [39] = { Action.Breakout, Action.Spinout }, -- Yarzon
        [41] = { Action.WingCutter, Action.YolkShower, Action.DeafeningCaw, Action.SilencingCaw }, -- Vulture
        [42] = { Action.RancidBelch, Action.FowlStench, Action.Regurgitate23020 }, -- Dodo
        [43] = { Action.Ultrasonics, Action.BloodDrain }, -- Bat
        [44] = { Action.Shriek, Action.OvertoneShriek, Action.BeakSnap }, -- Hippogryph
        [45] = { Action.Backflip, Action.TailChase }, -- Puk
        [46] = { Action.Curse, Action.GraveReel }, -- Ghost
        [48] = { Action.MagickedSkull, Action.ShadowSickle, Action.MinionsOfThePit }, -- Wight
        [49] = { Action.ClusterGeyser }, -- Coblyn
        [50] = { Action.FreneticFlurry, Action.Romp, Action.TripleTumble, Action.ForbiddenMagicks }, -- Spriggan
        [51] = { Action.Level5Petrify, Action.AuralVacuum, Action.TailWhip, Action.Caterwaul }, -- Ahriman
        [52] = { Action.ImpishIncantations }, -- Imp
        [53] = { Action.BlindingBurst, Action.Innernova, Action.Hypernova }, -- Will-o'-wisp
        [54] = { Action.AetherialBarrier, Action.AetherialTorrent }, -- Fire Elemental
        [55] = { Action.AetherialBarrier, Action.AetherialTorrent }, -- Water Elemental
        [56] = { Action.AetherialBarrier, Action.AetherialTorrent }, -- Earth Elemental
        [57] = { Action.AetherialBarrier, Action.AetherialTorrent }, -- Lightning Elemental
        [58] = { Action.AetherialBarrier, Action.AetherialTorrent }, -- Ice Elemental
        [59] = { Action.AetherialBarrier, Action.AetherialTorrent }, -- Wind Elemental
        [60] = { Action.DoubleSmash, Action.ElbowDrop, Action.InfernoDrop, Action.BoneBreaker, Action.BoomingBellow, Action.PrimalScream }, -- Ogre
        [62] = { Action.Thundervapor, Action.KineticPulse, Action.MagneticPulse }, -- Plasmoid
        [63] = { Action.Glossolalia, Action.AmorphicSpear, Action.CustardCuff }, -- Flan
        [64] = { Action.SelfDestruct, Action.FastBurn }, -- Bomb
    },
    ClassPath = {
        { genus = 12, path = "NuteaterStandard", moves = { Action.SomersaultSlash, Action.BarkToArms, Action.Nutshell } },
        { genus = 12, path = "HareStandard", moves = { Action.DropKick, Action.DeepScratch, Action.SoilSmear } },
    },
    Sets = {
        GarleanImperial = { Action.DeftSlash, Action.ImperialGuard, Action.MagitekCannon },
        Sahagin = { Action.CausticBlow, Action.DeadlyThrust, Action.RealmShaker },
        Golem = { Action.PulverizingPound, Action.Onrush, Action.SeismicRift, Action.SonorousBlast, Action.TerreneBlast, Action.Remembrance, Action.ChthonicCall },
        Gillbrations = { Action.Gillbrations, Action.GoodGillbrations },
        PoisonBreath = { Action.PoisonBreath, Action.CircleAttack, Action.Stunner, Action.SoulEater },
        GrimCleaver = { Action.GrimCleaver, Action.GrimHalo, Action.GrimFate, Action.CorruptedTail, Action.Desolation, Action.ShadowBurst, Action.AncientWrath, Action.ImmortalEffigy },
        Ifrit = { Action.Sear, Action.VulcanBurst, Action.Incinerate, Action.CrimsonCyclone, Action.Hellfire, Action.Eruption, Action.RadiantPlume },
        Titan = { Action.HeavyHeel, Action.Plaincracker, Action.BoulderClap, Action.Landslide, Action.StoneSkull, Action.MoltenCore, Action.ScreeScatter, Action.TrueGrit, Action.WingClipper, Action.StrongShoulder, Action.Firedamp, Action.TitansHeart },
        Attrition = { Action.Attrition, Action.Mindwipe, Action.SoundOfTheSea },
        MoggleMog = { Action.Mogdive, Action.WhiskerBash, Action.MoogleGoRound, Action.RangedAttack23419, Action.MoogleEyeShot, Action.PomFlare, Action.Maximoogle, Action.Mognesia, Action.MementoMoogle },
        Treant = { Action.BoughDown, Action.SwitchSwipe, Action.Canopy, Action.ArborealStorm, Action.RiseAndFall, Action.BackhandBlow, Action.Entangle, Action.Photosynthesis, Action.PineconeBomb },
        Chimera = { Action.BreathOfTheLion, Action.VoiceOfTheLion, Action.BreathOfTheDragon, Action.VoiceOfTheDragon, Action.BreathOfTheRam, Action.VoiceOfTheRam, Action.DissentOfTheBat, Action.ChaoticChorus, Action.TheScorpionsSting },
        Cyclops = { Action.N10TonzeSwipe, Action.N10TonzeSwing, Action.EyeOfTheBeholder, Action.Glower, Action.N100TonzeSwipe, Action.N100TonzeSwing },
        JobMimic = { Action.SteelCycloneMob, Action.DragonKickMob, Action.SecondWindMob, Action.FistsOfWindMob, Action.WhirlwindMob, Action.GodsbaneMob, Action.BloodbathMob, Action.InvigorateMob, Action.JumpMob, Action.WyvernDive, Action.DragonsGrasp, Action.RingOfThorns },
        Sandtrap = { Action.Sandtrap, Action.SandPillar, Action.SandSpire },
        Garuda = { Action.Downburst, Action.WickedWheel, Action.Slipstream, Action.MistralSong, Action.MistralShriek, Action.AerialBlast, Action.Featherlance, Action.ThermalTumult, Action.GreatWhirlwind, Action.EyeOfTheStorm },
        MagitekVanguard = { Action.CermetDrill, Action.DrillCannon, Action.Overcharge },
        NaelVanDarnus = { Action.Megaflare, Action.ThermionicBeam, Action.ThermionicBurst, Action.PlasmaAcoustics, Action.DalamudDive, Action.IronChariot, Action.LunarDynamo, Action.Ravensbeak, Action.ChaosThrustMob, Action.TwistingVice, Action.Explosion, Action.AetherialEmission, Action.CavernousMaw, Action.Voidbrume, Action.AetherialEruption, Action.Cataclysm, Action.FierceRavensbeak },
    },
}

function Moves.of(genusId, classPath)
    for _, e in ipairs(Moves.ClassPath) do
        if e.genus == genusId and classPath and classPath:sub(-#e.path) == e.path then return e.moves end
    end
    return Moves.Genus[genusId] or {}
end

return Moves
