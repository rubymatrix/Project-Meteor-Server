# Monster moves

Where each monster battle command in `Data/Sql/Seed/seed_mobskill_01_commands.sql` gets its
animation, potency and target. Ids and names come from the 1.23b client command sheet.

Animation (`battleAnimation`):

- `capture`: taken from a retail capture of the move.
- `slot_rule`: `0x21<<24 | slot<<12`, the slot taken from the command's place in its family's block.
  Confirmed by captures for a few commands only.
- `slot_rule_boss_unverified`: the same rule for boss moves, with no capture to check it against.
- `slot_rule_variant`: copies the command named in `variant_of`.
- `ranged_guess`, `default_guess`: a stand-in animation; nothing confirms it.
- `player_spell_design`: reuses the matching player spell's animation, a design choice.

Notes: `potency_placeholder` means `basePotency` is a stand-in; `target_self_guess` and
`target_self_captured` say whether a self target is a guess or seen in a capture; `tp_default_1000`
and `tp_capture` say where the TP cost comes from.

| Id | Name | Client type | Family | Animation | Notes |
|---|---|---|---|---|---|
| 23009 | Nutkick | MonsterRangeAttack | squirrel | ranged_guess | potency_placeholder |
| 23010 | Somersault Slash | MonsterAttackWeaponSkill | squirrel | slot_rule | potency_placeholder |
| 23011 | Bark to Arms | MonsterAbility | squirrel | slot_rule | target_self_guess |
| 23012 | Nutshell | MonsterAbility | squirrel | slot_rule | target_self_guess |
| 23013 | Regurgitate | MonsterRangeAttack | dodo | ranged_guess | potency_placeholder |
| 23014 | Rancid Belch | MonsterAttackWeaponSkill | dodo | slot_rule | status_only_no_status_mapped |
| 23015 | Rancid Belch | MonsterAttackWeaponSkill | dodo | slot_rule | status_only_no_status_mapped |
| 23016 | Rancid Belch | MonsterAttackWeaponSkill | dodo | slot_rule | status_only_no_status_mapped |
| 23017 | Fowl Stench | MonsterAttackWeaponSkill | dodo | slot_rule | status_only_no_status_mapped |
| 23018 | Fowl Stench | MonsterAttackWeaponSkill | dodo | slot_rule | status_only_no_status_mapped |
| 23019 | Fowl Stench | MonsterAttackWeaponSkill | dodo | slot_rule | status_only_no_status_mapped |
| 23020 | Regurgitate | MonsterAttackWeaponSkill | dodo | slot_rule | status_only_no_status_mapped |
| 23021 | Vorpal Roar | MonsterRangeAttack | basilisk | ranged_guess | potency_placeholder |
| 23022 | Cold Gaze | MonsterSubStatWeaponSkill | basilisk | slot_rule | status_only_no_status_mapped |
| 23023 | Stone Gaze | MonsterSubStatWeaponSkill | basilisk | slot_rule | status_only_no_status_mapped |
| 23024 | Sand Breath | MonsterAttackWeaponSkill | basilisk | slot_rule | potency_placeholder |
| 23025 | Heavy Stomp | MonsterAttackWeaponSkill | basilisk | slot_rule | potency_placeholder |
| 23026 | Body Slam | MonsterAttackWeaponSkill | basilisk | slot_rule | potency_placeholder |
| 23027 | Wall of Scales | MonsterShieldCommand | basilisk | slot_rule | tp_default_1000,target_self_guess |
| 23028 | Foul Breath | MonsterRangeAttack | raptor | ranged_guess | potency_placeholder |
| 23029 | Ripper Fang | MonsterAttackWeaponSkill | raptor | slot_rule | potency_placeholder |
| 23030 | Foul Breath | MonsterAttackWeaponSkill | raptor | slot_rule | potency_placeholder |
| 23031 | Scythe Tail | MonsterAttackWeaponSkill | raptor | slot_rule | potency_placeholder |
| 23032 | Fireball | MonsterRangeAttack | bomb | ranged_guess | potency_placeholder |
| 23033 | Self-destruct | MonsterAttackWeaponSkill | bomb | slot_rule | potency_placeholder |
| 23036 | Fast Burn | MonsterAbility | bomb | slot_rule | target_self_guess |
| 23037 | Tendril Spines | MonsterRangeAttack | jellyfish | ranged_guess | potency_placeholder |
| 23038 | Binding Tendrils | MonsterAttackWeaponSkill | jellyfish | slot_rule | potency_placeholder |
| 23039 | Numbing Tendrils | MonsterAttackWeaponSkill | jellyfish | slot_rule | potency_placeholder |
| 23040 | Firespit | MonsterRangeAttack | ogre | ranged_guess | potency_placeholder,aoe_circle_on_target |
| 23041 | Double Smash | MonsterSubStatWeaponSkill | ogre | slot_rule | potency_placeholder |
| 23042 | Elbow Drop | MonsterSubStatWeaponSkill | ogre | slot_rule | potency_placeholder |
| 23043 | Inferno Drop | MonsterSubStatWeaponSkill | ogre | slot_rule | potency_placeholder |
| 23044 | Bone Breaker | MonsterAttackWeaponSkill | ogre | slot_rule | potency_placeholder |
| 23045 | Booming Bellow | MonsterSubStatAbility | ogre | slot_rule | target_self_guess |
| 23046 | Primal Scream | MonsterAbility | ogre | slot_rule | target_self_guess |
| 23047 | Guano Lob | MonsterRangeAttack | bat | ranged_guess | potency_placeholder |
| 23048 | Ultrasonics | MonsterAttackWeaponSkill | bat | slot_rule | potency_placeholder |
| 23049 | Blood Drain | MonsterAbsorbWeaponSkill | bat | slot_rule | absorb_no_dmg_class,absorb,potency_placeholder |
| 23050 | Digestive Ooze | MonsterRangeAttack | salamander | ranged_guess | potency_placeholder |
| 23051 | Mortal Mist | MonsterAttackWeaponSkill | salamander | slot_rule | potency_placeholder |
| 23052 | Gravel Burst | MonsterRangeAttack | yarzon | ranged_guess | potency_placeholder |
| 23055 | Breakout | MonsterSubStatWeaponSkill | yarzon | slot_rule | potency_placeholder |
| 23056 | Spinout | MonsterSubStatWeaponSkill | yarzon | slot_rule | potency_placeholder |
| 23057 | Cliff Cry | MonsterRangeAttack | puk | ranged_guess | potency_placeholder |
| 23058 | Backflip | MonsterAttackWeaponSkill | puk | slot_rule | potency_placeholder |
| 23059 | Tail Chase | MonsterAttackWeaponSkill | puk | slot_rule | potency_placeholder |
| 23060 | Brine Blast | MonsterRangeAttack | angler | ranged_guess | potency_placeholder |
| 23061 | Rage of the Deep | MonsterAbility | angler | capture | target_self_captured |
| 23062 | Feeding Frenzy | MonsterAbility | angler | slot_rule | target_self_guess |
| 23063 | Shockbreath | MonsterRangeAttack | firefly | ranged_guess | potency_placeholder |
| 23066 | Thunderstrike | MonsterAttackWeaponSkill | firefly | slot_rule | potency_placeholder |
| 23067 | Thunderwall | MonsterAttackWeaponSkill | firefly | slot_rule | potency_placeholder |
| 23068 | Thunderstorm | MonsterAttackWeaponSkill | firefly | slot_rule | potency_placeholder |
| 23069 | Prickle | MonsterRangeAttack | mole | ranged_guess | potency_placeholder |
| 23070 | Hair Ball | MonsterAttackWeaponSkill | mole | slot_rule | potency_placeholder |
| 23071 | Furfall | MonsterAttackWeaponSkill | mole | slot_rule | status_only_no_status_mapped |
| 23072 | Fursquall | MonsterAbility | mole | slot_rule | target_self_guess |
| 23073 | Reaching Scratch | MonsterRangeAttack | marmot | ranged_guess | potency_placeholder |
| 23074 | Drop Kick | MonsterAttackWeaponSkill | marmot | slot_rule | potency_placeholder |
| 23075 | Deep Scratch | MonsterAttackWeaponSkill | marmot | slot_rule | potency_placeholder |
| 23076 | Soil Smear | MonsterAttackWeaponSkill | marmot | slot_rule | potency_placeholder |
| 23077 | Sneeze | MonsterRangeAttack | antelope | ranged_guess | potency_placeholder |
| 23078 | Stampede | MonsterAttackWeaponSkill | antelope | slot_rule | potency_placeholder |
| 23079 | Hoofkick | MonsterAttackWeaponSkill | antelope | capture | potency_placeholder |
| 23080 | Gale Switch | MonsterRangeAttack | hippogryph | ranged_guess | potency_placeholder |
| 23081 | Shriek | MonsterAttackWeaponSkill | hippogryph | slot_rule | status_only_no_status_mapped |
| 23082 | Overtone Shriek | MonsterAttackWeaponSkill | hippogryph | slot_rule | status_only_no_status_mapped |
| 23083 | Beak Snap | MonsterAttackWeaponSkill | hippogryph | slot_rule | potency_placeholder |
| 23084 | Bombardier | MonsterRangeAttack | beetle | ranged_guess | potency_placeholder |
| 23085 | Spoil | MonsterAttackWeaponSkill | beetle | slot_rule | potency_placeholder |
| 23086 | Seedvolley | MonsterRangeAttack | flytrap | ranged_guess | potency_placeholder |
| 23087 | Germinate | MonsterAttackWeaponSkill | flytrap | slot_rule | potency_placeholder,aoe_circle_on_target |
| 23088 | Seedspray | MonsterAttackWeaponSkill | flytrap | slot_rule | potency_placeholder,aoe_circle_on_target |
| 23089 | Sough | MonsterAttackWeaponSkill | flytrap | slot_rule | potency_placeholder |
| 23090 | Bleat | MonsterRangeAttack | aldgoat | ranged_guess | potency_placeholder |
| 23091 | Head Butt | MonsterAttackWeaponSkill | aldgoat | capture | potency_placeholder |
| 23092 | Alpine Fury | MonsterAbility | aldgoat | capture | target_self_captured |
| 23093 | Seismic Scream | MonsterRangeAttack | ahriman | ranged_guess | potency_placeholder |
| 23094 | Level 5 Petrify | MonsterAttackWeaponSkill | ahriman | slot_rule | status_only_no_status_mapped |
| 23095 | Aural Vacuum | MonsterAttackWeaponSkill | ahriman | slot_rule | potency_placeholder |
| 23096 | Tail Whip | MonsterAttackWeaponSkill | ahriman | slot_rule | potency_placeholder |
| 23097 | Caterwaul | MonsterAbility | ahriman | slot_rule | target_self_guess |
| 23098 | Aqueous Discharge | MonsterRangeAttack | slug | ranged_guess | potency_placeholder |
| 23099 | Viscous Discharge | MonsterAttackWeaponSkill | slug | slot_rule | potency_placeholder |
| 23100 | Mucous Discharge | MonsterAttackWeaponSkill | slug | slot_rule | potency_placeholder |
| 23113 | Mine Dust | MonsterRangeAttack | coblyn | ranged_guess | potency_placeholder |
| 23114 | Cluster Geyser | MonsterAttackWeaponSkill | coblyn | slot_rule | potency_placeholder |
| 23115 | Sphere of Cold | MonsterRangeAttack | imp | ranged_guess | potency_placeholder |
| 23116 | Impish Incantations | MonsterAttackWeaponSkill | imp | slot_rule | status_only_no_status_mapped |
| 23117 | Impish Incantations | MonsterAttackWeaponSkill | imp | slot_rule | potency_placeholder,aoe_circle_on_target |
| 23118 | Impish Incantations | MonsterAttackWeaponSkill | imp | slot_rule | potency_placeholder,aoe_circle_on_target |
| 23121 | Quickchant | MonsterRangeAttack | spriggan | ranged_guess | potency_placeholder |
| 23122 | Frenetic Flurry | MonsterAttackWeaponSkill | spriggan | slot_rule | potency_placeholder |
| 23123 | Romp | MonsterAttackWeaponSkill | spriggan | slot_rule | potency_placeholder |
| 23124 | Triple Tumble | MonsterAttackWeaponSkill | spriggan | slot_rule | potency_placeholder |
| 23125 | Forbidden Magicks | MonsterSubStatWeaponSkill | spriggan | slot_rule | potency_placeholder |
| 23127 | Dark Cloud | MonsterRangeAttack | ghost | ranged_guess | potency_placeholder |
| 23128 | Curse | MonsterAttackWeaponSkill | ghost | slot_rule | potency_placeholder |
| 23129 | Grave Reel | MonsterAbsorbWeaponSkill | ghost | slot_rule | absorb_no_dmg_class,absorb,potency_placeholder |
| 23132 | Brackish Bubble | MonsterRangeAttack | crab | ranged_guess | potency_placeholder |
| 23133 | Claw Guard | MonsterShieldCommand | crab | slot_rule | tp_default_1000,target_self_guess |
| 23134 | Bubble Shower | MonsterAttackWeaponSkill | crab | slot_rule | potency_placeholder |
| 23135 | Backclip | MonsterAttackWeaponSkill | crab | slot_rule | potency_placeholder |
| 23138 | Piercing Din | MonsterRangeAttack | gnat | ranged_guess | potency_placeholder |
| 23139 | Corrosive Spit | MonsterAttackWeaponSkill | gnat | slot_rule | potency_placeholder |
| 23140 | Brain Spike | MonsterAttackWeaponSkill | gnat | slot_rule | status_only_no_status_mapped |
| 23141 | Vertical Lash | MonsterRangeAttack | wolf | ranged_guess | potency_placeholder |
| 23142 | Midnight Howl | MonsterAbility | wolf | slot_rule | target_self_guess |
| 23143 | Threatening Growl | MonsterAbility | wolf | slot_rule | target_self_guess |
| 23144 | Foul Bite | MonsterAttackWeaponSkill | wolf | slot_rule | potency_placeholder |
| 23145 | Sanguine Bite | MonsterAbsorbWeaponSkill | wolf | slot_rule | absorb,potency_placeholder |
| 23146 | Needleshot | MonsterRangeAttack | cactuar | ranged_guess | potency_placeholder |
| 23147 | 1000 Needles | MonsterAttackWeaponSkill | cactuar | slot_rule | potency_placeholder |
| 23148 | Tender Thrust | MonsterAttackWeaponSkill | cactuar | slot_rule | potency_placeholder |
| 23149 | Sun Spines | MonsterAttackWeaponSkill | cactuar | slot_rule | potency_placeholder |
| 23150 | Desert Respite | MonsterAttackWeaponSkill | cactuar | slot_rule | status_only_no_status_mapped |
| 23151 | Aetherial Wave | MonsterRangeAttack | elemental_fire | ranged_guess | potency_placeholder |
| 23152 | Aetherial Barrier | MonsterAbility | elemental_fire | slot_rule | target_self_guess |
| 23153 | Aetherial Torrent | MonsterAbility | elemental_fire | slot_rule | target_self_guess |
| 23154 | Snort | MonsterRangeAttack | boar | ranged_guess | potency_placeholder |
| 23155 | Reckless Charge | MonsterAttackWeaponSkill | boar | slot_rule | potency_placeholder |
| 23156 | Bristle | MonsterAbility | boar | slot_rule | target_self_guess |
| 23157 | Bellowing Grunt | MonsterAttackWeaponSkill | boar | slot_rule | status_only_no_status_mapped |
| 23158 | Circlespark | MonsterRangeAttack | plasmoid | ranged_guess | potency_placeholder |
| 23159 | Thundervapor | MonsterAttackWeaponSkill | plasmoid | slot_rule | potency_placeholder |
| 23160 | Kinetic Pulse | MonsterAttackWeaponSkill | plasmoid | slot_rule | status_only_no_status_mapped |
| 23161 | Kinetic Pulse | MonsterAttackWeaponSkill | plasmoid | slot_rule | status_only_no_status_mapped |
| 23162 | Kinetic Pulse | MonsterAttackWeaponSkill | plasmoid | slot_rule | status_only_no_status_mapped |
| 23163 | Magnetic Pulse | MonsterAttackWeaponSkill | plasmoid | slot_rule | status_only_no_status_mapped |
| 23164 | Magnetic Pulse | MonsterAttackWeaponSkill | plasmoid | slot_rule | status_only_no_status_mapped |
| 23165 | Magnetic Pulse | MonsterAttackWeaponSkill | plasmoid | slot_rule | status_only_no_status_mapped |
| 23166 | Stampede | MonsterAttackWeaponSkill | antelope variant_of=23078 | slot_rule_variant | potency_placeholder |
| 23167 | Head Butt | MonsterAttackWeaponSkill | aldgoat variant_of=23091 | capture | potency_placeholder |
| 23168 | Quickchant | MonsterRangeAttack | spriggan variant_of=23121 | ranged_guess | potency_placeholder |
| 23169 | Quickchant | MonsterRangeAttack | spriggan variant_of=23121 | ranged_guess | potency_placeholder |
| 23170 | Quickchant | MonsterRangeAttack | spriggan variant_of=23121 | ranged_guess | potency_placeholder |
| 23171 | Quickchant | MonsterRangeAttack | spriggan variant_of=23121 | ranged_guess | potency_placeholder |
| 23172 | Quickchant | MonsterRangeAttack | spriggan variant_of=23121 | ranged_guess | potency_placeholder |
| 23173 | Forbidden Magicks | MonsterSubStatWeaponSkill | spriggan variant_of=23125 | slot_rule_variant | potency_placeholder |
| 23174 | Forbidden Magicks | MonsterSubStatWeaponSkill | spriggan variant_of=23125 | slot_rule_variant | potency_placeholder |
| 23175 | Forbidden Magicks | MonsterSubStatWeaponSkill | spriggan variant_of=23125 | slot_rule_variant | potency_placeholder |
| 23176 | Forbidden Magicks | MonsterSubStatWeaponSkill | spriggan variant_of=23125 | slot_rule_variant | potency_placeholder |
| 23177 | Forbidden Magicks | MonsterSubStatWeaponSkill | spriggan variant_of=23125 | slot_rule_variant | potency_placeholder |
| 23178 | Aetherial Wave | MonsterRangeAttack | elemental_ice | ranged_guess | potency_placeholder |
| 23179 | Aetherial Wave | MonsterRangeAttack | elemental_lightning | ranged_guess | potency_placeholder |
| 23180 | Aetherial Wave | MonsterRangeAttack | elemental_water | ranged_guess | potency_placeholder |
| 23181 | Aetherial Wave | MonsterRangeAttack | elemental_wind | ranged_guess | potency_placeholder |
| 23182 | Aetherial Wave | MonsterRangeAttack | elemental_earth | ranged_guess | potency_placeholder |
| 23183 | Titan's Flesh | MonsterRangeAttack | kobold | ranged_guess | potency_placeholder |
| 23184 | Titan's Soul | MonsterAttackWeaponSkill | kobold | slot_rule | potency_placeholder |
| 23185 | Titan's Anger | MonsterAttackWeaponSkill | kobold | slot_rule | potency_placeholder,aoe_circle_on_target |
| 23187 | Titan's Boon | MonsterShieldCommand | kobold | slot_rule | tp_default_1000,target_self_guess |
| 23188 | Ranged Attack | MonsterRangeAttack | sylph | ranged_guess | potency_placeholder |
| 23189 | Lay of the Leaves | MonsterAbility | sylph | slot_rule | target_self_guess |
| 23190 | Woodland Lullaby | MonsterAttackWeaponSkill | sylph | slot_rule | status_only_no_status_mapped |
| 23191 | Ranged Attack | MonsterRangeAttack | ixal | ranged_guess | potency_placeholder |
| 23192 | Wind Claw | MonsterAttackWeaponSkill | ixal | slot_rule | potency_placeholder |
| 23193 | Updraft | MonsterAttackWeaponSkill | ixal | slot_rule | potency_placeholder |
| 23194 | Sunset Plumes | MonsterAttackWeaponSkill | ixal | slot_rule | potency_placeholder |
| 23195 | Swift Gust | MonsterAbility | ixal | slot_rule | target_self_guess |
| 23196 | Swift Gale | MonsterAbility | ixal | slot_rule | target_self_guess |
| 23197 | Ranged Attack | MonsterRangeAttack | amaljaa | ranged_guess | potency_placeholder |
| 23198 | Devastate | MonsterAttackWeaponSkill | amaljaa | slot_rule | potency_placeholder |
| 23199 | Decimate | MonsterAttackWeaponSkill | amaljaa | slot_rule | potency_placeholder |
| 23200 | Pulverize | MonsterAttackWeaponSkill | amaljaa | slot_rule | potency_placeholder |
| 23201 | Scrutinize | MonsterAbility | amaljaa | slot_rule | target_self_guess |
| 23202 | Infuriate | MonsterAbility | amaljaa | slot_rule | target_self_guess |
| 23203 | Mud Sling | MonsterRangeAttack | opo_opo | ranged_guess | potency_placeholder |
| 23204 | Kibosh | MonsterAttackWeaponSkill | opo_opo | slot_rule | potency_placeholder |
| 23205 | Sandspray | MonsterAttackWeaponSkill | opo_opo | slot_rule | potency_placeholder |
| 23206 | Misdirection | MonsterAttackWeaponSkill | opo_opo | slot_rule | potency_placeholder |
| 23207 | Flying Sardine | MonsterRangeAttack | qiqirn | ranged_guess | potency_placeholder |
| 23208 | Yawn | MonsterAttackWeaponSkill | qiqirn | slot_rule | status_only_no_status_mapped |
| 23209 | Flying Marlin | MonsterAttackWeaponSkill | qiqirn | slot_rule | potency_placeholder |
| 23210 | Loam Cough | MonsterRangeAttack | goobbue | ranged_guess | potency_placeholder |
| 23211 | Violent Sneeze | MonsterAttackWeaponSkill | goobbue | slot_rule | potency_placeholder |
| 23212 | Violent Sneeze | MonsterAttackWeaponSkill | goobbue | slot_rule | potency_placeholder |
| 23213 | Beatdown | MonsterAttackWeaponSkill | goobbue | slot_rule | potency_placeholder |
| 23214 | Violent Sneeze | MonsterAttackWeaponSkill | goobbue | slot_rule | potency_placeholder |
| 23215 | Inhale | MonsterAttackWeaponSkill | goobbue | slot_rule | potency_placeholder |
| 23216 | Ranged Attack | MonsterRangeAttack | imperial | ranged_guess | potency_placeholder |
| 23217 | Deft Slash | MonsterAttackWeaponSkill | imperial | slot_rule_boss_unverified | potency_placeholder |
| 23223 | Imperial Guard | MonsterShieldCommand | imperial | slot_rule_boss_unverified | tp_default_1000,target_self_guess |
| 23224 | Magitek Cannon | MonsterAttackWeaponSkill | imperial | slot_rule_boss_unverified | tp_default_1000,potency_placeholder,aoe_circle_on_target |
| 23225 | Ranged Attack | MonsterRangeAttack | antling | ranged_guess | potency_placeholder |
| 23226 | Trap Jaws | MonsterAttackWeaponSkill | antling | capture | potency_placeholder |
| 23227 | Stridulation | MonsterAbility | antling | slot_rule | target_self_guess |
| 23228 | Mandible Bite | MonsterAttackWeaponSkill | antling | slot_rule | potency_placeholder |
| 23229 | Formic Pheromones | MonsterAbility | antling | slot_rule | target_self_guess |
| 23230 | Stone's Throw | MonsterRangeAttack | swarm | ranged_guess | potency_placeholder |
| 23231 | Rot Breath | MonsterAttackWeaponSkill | swarm | slot_rule | potency_placeholder |
| 23232 | Cloud of Pestilence | MonsterAttackWeaponSkill | swarm | slot_rule | potency_placeholder |
| 23233 | Feather Flurry | MonsterRangeAttack | vulture | ranged_guess | potency_placeholder |
| 23234 | Wing Cutter | MonsterAttackWeaponSkill | vulture | slot_rule | potency_placeholder |
| 23235 | Yolk Shower | MonsterAttackWeaponSkill | vulture | slot_rule | potency_placeholder |
| 23236 | Deafening Caw | MonsterAttackWeaponSkill | vulture | slot_rule | status_only_no_status_mapped |
| 23237 | Silencing Caw | MonsterAttackWeaponSkill | vulture | slot_rule | status_only_no_status_mapped |
| 23238 | Wooly Spindle | MonsterRangeAttack | sheep | ranged_guess | potency_placeholder |
| 23239 | Lullaby | MonsterSubStatWeaponSkill | sheep | slot_rule | status_only_no_status_mapped |
| 23240 | Dream Bubble | MonsterSubStatWeaponSkill | sheep | slot_rule | potency_placeholder |
| 23244 | Doomwave | MonsterRangeAttack | wight | ranged_guess | potency_placeholder |
| 23245 | Magicked Skull | MonsterSubStatWeaponSkill | wight | slot_rule | potency_placeholder,aoe_circle_on_target |
| 23246 | Shadow Sickle | MonsterAttackWeaponSkill | wight | slot_rule | potency_placeholder |
| 23247 | Minions of the Pit | MonsterSubStatWeaponSkill | wight | slot_rule | potency_placeholder |
| 23250 | Slumber Spores | MonsterRangeAttack | funguar | ranged_guess | potency_placeholder |
| 23251 | Slumber Cloud | MonsterSubStatWeaponSkill | funguar | slot_rule | potency_placeholder |
| 23254 | Queasy Spores | MonsterRangeAttack | funguar | ranged_guess | potency_placeholder |
| 23255 | Hypha Whip | MonsterSubStatWeaponSkill | funguar | slot_rule | potency_placeholder |
| 23256 | Queasy Cloud | MonsterSubStatWeaponSkill | funguar | slot_rule | potency_placeholder |
| 23257 | Agitation | MonsterRangeAttack | wisp | ranged_guess | potency_placeholder |
| 23258 | Stellar Flame | MonsterRangeAttack | wisp | ranged_guess | potency_placeholder |
| 23259 | Blinding Burst | MonsterAttackWeaponSkill | wisp | slot_rule | status_only_no_status_mapped |
| 23260 | Innernova | MonsterAttackWeaponSkill | wisp | slot_rule | status_only_no_status_mapped |
| 23261 | Hypernova | MonsterAttackWeaponSkill | wisp | slot_rule | status_only_no_status_mapped |
| 23262 | Sticky Tongue | MonsterRangeAttack | toad | ranged_guess | potency_placeholder |
| 23263 | Ranine Stare | MonsterAttackWeaponSkill | toad | slot_rule | status_only_no_status_mapped |
| 23264 | Slimy Secretion | MonsterAbility | toad | slot_rule | target_self_guess |
| 23265 | Livid Lap | MonsterAttackWeaponSkill | toad | slot_rule | potency_placeholder |
| 23266 | Gut Press | MonsterAttackWeaponSkill | toad | slot_rule | potency_placeholder |
| 23269 | Ranine Glare | MonsterAttackWeaponSkill | toad | slot_rule | status_only_no_status_mapped |
| 23270 | Caudal Spine | MonsterRangeAttack | drake | ranged_guess | potency_placeholder |
| 23271 | Smoulder | MonsterSubStatWeaponSkill | drake | slot_rule | potency_placeholder |
| 23272 | Surge | MonsterSubStatWeaponSkill | drake | slot_rule | potency_placeholder |
| 23273 | Raging Horn | MonsterAttackWeaponSkill | drake | slot_rule | potency_placeholder |
| 23274 | Burning Cyclone | MonsterAttackWeaponSkill | drake | slot_rule | potency_placeholder |
| 23275 | Levinshower | MonsterAttackWeaponSkill | drake | slot_rule | potency_placeholder |
| 23276 | Flames of Defiance | MonsterAttackWeaponSkill | drake | slot_rule | potency_placeholder,aoe_circle_on_target |
| 23277 | Bolt of Defiance | MonsterAttackWeaponSkill | drake | slot_rule | potency_placeholder,aoe_circle_on_target |
| 23278 | Serpentine Tail | MonsterAttackWeaponSkill | drake | slot_rule | potency_placeholder |
| 23280 | Ranged Attack | MonsterRangeAttack | morbol | ranged_guess | potency_placeholder |
| 23281 | Sour Breath | MonsterAttackWeaponSkill | morbol | slot_rule | potency_placeholder |
| 23282 | Vine Probe | MonsterAttackWeaponSkill | morbol | slot_rule | potency_placeholder |
| 23283 | Sweeping Lash | MonsterAttackWeaponSkill | morbol | slot_rule | potency_placeholder |
| 23284 | Tendril Tremor | MonsterAttackWeaponSkill | morbol | slot_rule | potency_placeholder |
| 23285 | Bad Breath | MonsterAttackWeaponSkill | morbol | slot_rule | potency_placeholder |
| 23286 | Sweet Breath | MonsterAttackWeaponSkill | morbol | slot_rule | potency_placeholder |
| 23287 | Ranged Attack | MonsterRangeAttack | sahagin | ranged_guess | potency_placeholder |
| 23288 | Caustic Blow | MonsterAttackWeaponSkill | sahagin | slot_rule_boss_unverified | potency_placeholder |
| 23289 | Deadly Thrust | MonsterAttackWeaponSkill | sahagin | slot_rule_boss_unverified | potency_placeholder |
| 23290 | Realm Shaker | MonsterAttackWeaponSkill | sahagin | slot_rule_boss_unverified | potency_placeholder |
| 23291 | Deadly Thrust | MonsterAttackWeaponSkill | sahagin | slot_rule_boss_unverified | potency_placeholder |
| 23294 | Sticky Web | MonsterAttackWeaponSkill | diremite | slot_rule | potency_placeholder |
| 23295 | Ranged Attack | MonsterRangeAttack | golem | ranged_guess | potency_placeholder |
| 23296 | Pulverizing Pound | MonsterAttackWeaponSkill | golem | slot_rule_boss_unverified | potency_placeholder |
| 23297 | Onrush | MonsterAttackWeaponSkill | golem | slot_rule_boss_unverified | potency_placeholder |
| 23298 | Seismic Rift | MonsterAttackWeaponSkill | golem | slot_rule_boss_unverified | potency_placeholder |
| 23299 | Sonorous Blast | MonsterAttackWeaponSkill | golem | slot_rule_boss_unverified | potency_placeholder |
| 23300 | Terrene Blast | MonsterAttackWeaponSkill | golem | slot_rule_boss_unverified | potency_placeholder,aoe_circle_on_target |
| 23301 | Remembrance | MonsterAttackWeaponSkill | golem | slot_rule_boss_unverified | potency_placeholder,aoe_circle_on_target |
| 23302 | Chthonic Call | MonsterAttackWeaponSkill | golem | slot_rule_boss_unverified | potency_placeholder |
| 23305 | Ranged Attack | MonsterRangeAttack | flan | ranged_guess | potency_placeholder |
| 23306 | Glossolalia | MonsterAbility | flan | slot_rule | target_self_guess |
| 23307 | Amorphic Spear | MonsterAttackWeaponSkill | flan | slot_rule | potency_placeholder |
| 23308 | Custard Cuff | MonsterAttackWeaponSkill | flan | slot_rule | potency_placeholder |
| 23310 | Ranged Attack | MonsterRangeAttack | goblin | ranged_guess | potency_placeholder |
| 23311 | Bomb Toss | MonsterAttackWeaponSkill | goblin | slot_rule | potency_placeholder,aoe_circle_on_target |
| 23312 | Bomb Toss | MonsterAttackWeaponSkill | goblin | slot_rule | potency_placeholder |
| 23313 | Hail Mary | MonsterAttackWeaponSkill | goblin | slot_rule | potency_placeholder |
| 23314 | Hail Mary | MonsterAttackWeaponSkill | goblin | slot_rule | tp_default_1000,potency_placeholder,aoe_circle_on_target |
| 23315 | Firecracker Shower | MonsterAttackWeaponSkill | goblin | slot_rule | potency_placeholder |
| 23317 | Ranged Attack | MonsterRangeAttack | coeurl | ranged_guess | potency_placeholder |
| 23318 | Charged Whisker | MonsterAttackWeaponSkill | coeurl | slot_rule | potency_placeholder |
| 23319 | Charged Whisker | MonsterAttackWeaponSkill | coeurl | slot_rule | potency_placeholder |
| 23320 | Charged Whisker | MonsterAttackWeaponSkill | coeurl | slot_rule | potency_placeholder |
| 23321 | Blaster | MonsterAttackWeaponSkill | coeurl | slot_rule | potency_placeholder |
| 23322 | Chaotic Eye | MonsterAttackWeaponSkill | coeurl | slot_rule | potency_placeholder |
| 23323 | Whisker Charge | MonsterSubStatAbility | coeurl | slot_rule | target_self_guess |
| 23324 | Whisker Charge | MonsterSubStatAbility | coeurl | slot_rule | target_self_guess |
| 23340 | Gillbrations | MonsterSubStatWeaponSkill | nm_gillbrations | slot_rule_boss_unverified | status_only_no_status_mapped |
| 23341 | Good Gillbrations | MonsterSubStatWeaponSkill | nm_gillbrations | slot_rule_boss_unverified | status_only_no_status_mapped |
| 23343 | Poison Breath | MonsterAttackWeaponSkill | nm_mixed_23343 | slot_rule_boss_unverified | potency_placeholder |
| 23344 | Circle Attack | MonsterAttackWeaponSkill | nm_mixed_23343 | slot_rule_boss_unverified | status_only_no_status_mapped |
| 23345 | Stunner | MonsterAttackWeaponSkill | nm_mixed_23343 | slot_rule_boss_unverified | status_only_no_status_mapped |
| 23346 | Soul Eater | MonsterAbsorbWeaponSkill | nm_mixed_23343 | slot_rule_boss_unverified | absorb,potency_placeholder |
| 23347 | Mucous Discharge | MonsterAttackWeaponSkill | nm_mixed_23343 variant_of=23100 | slot_rule_variant | potency_placeholder |
| 23348 | Corrosive Spit | MonsterAttackWeaponSkill | nm_mixed_23343 variant_of=23139 | slot_rule_variant | potency_placeholder |
| 23349 | Ranged Attack | MonsterRangeAttack | nm_grim | ranged_guess | potency_placeholder |
| 23350 | Grim Cleaver | MonsterAttackWeaponSkill | nm_grim | slot_rule_boss_unverified | potency_placeholder |
| 23351 | Grim Halo | MonsterAttackWeaponSkill | nm_grim | slot_rule_boss_unverified | potency_placeholder |
| 23352 | Grim Fate | MonsterAttackWeaponSkill | nm_grim | slot_rule_boss_unverified | potency_placeholder |
| 23353 | Corrupted Tail | MonsterAttackWeaponSkill | nm_grim | slot_rule_boss_unverified | potency_placeholder |
| 23354 | Desolation | MonsterAttackWeaponSkill | nm_grim | slot_rule_boss_unverified | potency_placeholder |
| 23355 | Shadow Burst | MonsterAttackWeaponSkill | nm_grim | slot_rule_boss_unverified | potency_placeholder |
| 23356 | Ancient Wrath | MonsterSubStatWeaponSkill | nm_grim | slot_rule_boss_unverified | potency_placeholder |
| 23357 | Immortal Effigy | MonsterSubStatAbility | nm_grim | slot_rule_boss_unverified | target_self_guess |
| 23361 | Sear | MonsterAttackWeaponSkill | ifrit | capture | tp_default_1000,potency_placeholder,aoe_encounter |
| 23362 | Vulcan Burst | MonsterAttackWeaponSkill | ifrit | capture | potency_placeholder,aoe_encounter,tp_capture_500 |
| 23363 | Incinerate | MonsterAttackWeaponSkill | ifrit | capture | potency_placeholder,aoe_encounter,tp_capture_500 |
| 23365 | Crimson Cyclone | MonsterSubStatWeaponSkill | ifrit | capture | tp_default_1000,potency_placeholder,aoe_encounter |
| 23368 | Hellfire | MonsterAttackWeaponSkill | ifrit | slot_rule_boss_unverified | potency_placeholder,aoe_encounter,tp_capture_500 |
| 23374 | Eruption | MonsterSubStatWeaponSkill | ifrit | capture | tp_default_1000,potency_placeholder,aoe_encounter |
| 23376 | Radiant Plume | MonsterSubStatWeaponSkill | ifrit | capture | tp_default_1000,potency_placeholder,aoe_encounter |
| 23379 | Death March | MonsterAbility | - | default_guess | tp_default_1000,target_self_guess |
| 23380 | Death Throes | MonsterAbility | - | default_guess | tp_default_1000,target_self_guess |
| 23385 | Heavy Heel | MonsterAttackWeaponSkill | titan | slot_rule_boss_unverified | potency_placeholder |
| 23386 | Plaincracker | MonsterAttackWeaponSkill | titan | slot_rule_boss_unverified | potency_placeholder |
| 23387 | Boulder Clap | MonsterAttackWeaponSkill | titan | slot_rule_boss_unverified | potency_placeholder |
| 23388 | Landslide | MonsterAttackWeaponSkill | titan | slot_rule_boss_unverified | potency_placeholder |
| 23389 | Stone Skull | MonsterAttackWeaponSkill | titan | slot_rule_boss_unverified | potency_placeholder |
| 23390 | Molten Core | MonsterAttackWeaponSkill | titan | slot_rule_boss_unverified | potency_placeholder |
| 23391 | Scree Scatter | MonsterAttackWeaponSkill | titan | slot_rule_boss_unverified | potency_placeholder |
| 23392 | Scree Scatter | MonsterAttackWeaponSkill | titan | slot_rule_boss_unverified | potency_placeholder |
| 23393 | True Grit | MonsterAttackWeaponSkill | titan | slot_rule_boss_unverified | potency_placeholder |
| 23394 | Wing Clipper | MonsterAttackWeaponSkill | titan | slot_rule_boss_unverified | potency_placeholder |
| 23395 | Strong Shoulder | MonsterAttackWeaponSkill | titan | slot_rule_boss_unverified | potency_placeholder |
| 23396 | Firedamp | MonsterAttackWeaponSkill | titan | slot_rule_boss_unverified | status_only_no_status_mapped |
| 23397 | Titan's Heart | MonsterAttackWeaponSkill | titan | slot_rule_boss_unverified | potency_placeholder |
| 23398 | Titan's Boon | MonsterAbility | titan variant_of=23187 | slot_rule_variant | target_self_guess |
| 23401 | Attrition | MonsterAttackWeaponSkill | nm_attrition | slot_rule_boss_unverified | potency_placeholder |
| 23402 | Mindwipe | MonsterAbility | nm_attrition | slot_rule_boss_unverified | target_self_guess |
| 23403 | Sound of the Sea | MonsterAttackWeaponSkill | nm_attrition | slot_rule_boss_unverified | potency_placeholder |
| 23408 | Hellfire | MonsterAttackWeaponSkill | ifrit variant_of=23368 | slot_rule_variant | potency_placeholder,aoe_encounter,tp_capture_500 |
| 23409 | Hellfire | MonsterAttackWeaponSkill | ifrit variant_of=23368 | capture | potency_placeholder,aoe_encounter,tp_capture_500 |
| 23410 | Whisker Charge | MonsterSubStatAbility | coeurl variant_of=23323 | slot_rule_variant | target_self_guess |
| 23411 | Whisker Charge | MonsterSubStatAbility | coeurl variant_of=23323 | slot_rule_variant | target_self_guess |
| 23412 | Whisker Charge | MonsterSubStatAbility | coeurl variant_of=23323 | slot_rule_variant | target_self_guess |
| 23413 | 100 Needles | MonsterAttackWeaponSkill | - | default_guess | potency_placeholder |
| 23414 | Mogdive | MonsterAttackWeaponSkill | moogle | slot_rule_boss_unverified | potency_placeholder |
| 23415 | Whisker Bash | MonsterAttackWeaponSkill | moogle | slot_rule_boss_unverified | potency_placeholder |
| 23417 | Moogle-Go-Round | MonsterAttackWeaponSkill | moogle | slot_rule_boss_unverified | potency_placeholder |
| 23419 | Ranged Attack | MonsterAttackWeaponSkill | moogle | slot_rule_boss_unverified | tp_default_1000,potency_placeholder |
| 23420 | Moogle Eye Shot | MonsterAttackWeaponSkill | moogle | slot_rule_boss_unverified | tp_default_1000,potency_placeholder |
| 23421 | Pom Flare | MonsterAttackWeaponSkill | moogle | slot_rule_boss_unverified | tp_default_1000,potency_placeholder |
| 23422 | Maximoogle | MonsterAbility | moogle | slot_rule_boss_unverified | tp_default_1000,target_self_guess |
| 23423 | Mognesia | MonsterAttackWeaponSkill | moogle | slot_rule_boss_unverified | potency_placeholder |
| 23424 | Memento Moogle | MonsterAttackWeaponSkill | moogle | slot_rule_boss_unverified | tp_default_1000,potency_placeholder |
| 23439 | Bough Down | MonsterAttackWeaponSkill | treant | slot_rule_boss_unverified | potency_placeholder |
| 23440 | Switch Swipe | MonsterAttackWeaponSkill | treant | slot_rule_boss_unverified | potency_placeholder |
| 23441 | Switch Swipe | MonsterAttackWeaponSkill | treant | slot_rule_boss_unverified | potency_placeholder |
| 23442 | Canopy | MonsterAttackWeaponSkill | treant | slot_rule_boss_unverified | potency_placeholder |
| 23443 | Arboreal Storm | MonsterAttackWeaponSkill | treant | slot_rule_boss_unverified | potency_placeholder |
| 23444 | Rise and Fall | MonsterAttackWeaponSkill | treant | slot_rule_boss_unverified | potency_placeholder |
| 23445 | Backhand Blow | MonsterAttackWeaponSkill | treant | slot_rule_boss_unverified | potency_placeholder |
| 23446 | Entangle | MonsterAbility | treant | slot_rule_boss_unverified | target_self_guess |
| 23447 | Photosynthesis | MonsterAbility | treant | slot_rule_boss_unverified | target_self_guess |
| 23450 | Pinecone Bomb | MonsterAttackWeaponSkill | treant | slot_rule_boss_unverified | tp_default_1000,potency_placeholder |
| 23451 | Memento Moogle | MonsterAttackWeaponSkill | moogle variant_of=23424 | slot_rule_variant | tp_default_1000,potency_placeholder |
| 23452 | Memento Moogle | MonsterAttackWeaponSkill | moogle variant_of=23424 | slot_rule_variant | tp_default_1000,potency_placeholder |
| 23453 | Memento Moogle | MonsterAttackWeaponSkill | moogle variant_of=23424 | slot_rule_variant | tp_default_1000,potency_placeholder |
| 23476 | 10-tonze Swipe | MonsterAttackWeaponSkill | cyclops | slot_rule_boss_unverified | potency_placeholder |
| 23477 | 10-tonze Swing | MonsterAttackWeaponSkill | cyclops | slot_rule_boss_unverified | potency_placeholder |
| 23478 | Eye of the Beholder | MonsterAttackWeaponSkill | cyclops | slot_rule_boss_unverified | potency_placeholder |
| 23479 | Glower | MonsterAttackWeaponSkill | cyclops | slot_rule_boss_unverified | potency_placeholder |
| 23480 | 100-tonze Swipe | MonsterAttackWeaponSkill | cyclops | slot_rule_boss_unverified | potency_placeholder |
| 23481 | 100-tonze Swing | MonsterAttackWeaponSkill | cyclops | slot_rule_boss_unverified | potency_placeholder |
| 23482 | 100-tonze Swing | MonsterSubStatWeaponSkill | cyclops | slot_rule_boss_unverified | status_only_no_status_mapped |
| 23485 | Steel Cyclone | MonsterAttackWeaponSkill | job_mimic | slot_rule_boss_unverified | potency_placeholder,renamed_collides_with_player_command |
| 23486 | Dragon Kick | MonsterAttackWeaponSkill | job_mimic | slot_rule_boss_unverified | potency_placeholder,renamed_collides_with_player_command |
| 23487 | Second Wind | MonsterAbility | job_mimic | slot_rule_boss_unverified | tp_default_1000,target_self_guess,renamed_collides_with_player_command |
| 23488 | Fists of Wind | MonsterAbility | job_mimic | slot_rule_boss_unverified | tp_default_1000,target_self_guess,renamed_collides_with_player_command |
| 23489 | Whirlwind | MonsterAttackWeaponSkill | job_mimic | slot_rule_boss_unverified | potency_placeholder,renamed_collides_with_player_command |
| 23490 | Godsbane | MonsterAttackWeaponSkill | job_mimic | slot_rule_boss_unverified | potency_placeholder,renamed_collides_with_player_command |
| 23491 | Bloodbath | MonsterAbility | job_mimic | slot_rule_boss_unverified | tp_default_1000,target_self_guess,renamed_collides_with_player_command |
| 23492 | Invigorate | MonsterAbility | job_mimic | slot_rule_boss_unverified | tp_default_1000,target_self_guess,renamed_collides_with_player_command |
| 23493 | Jump | MonsterAttackWeaponSkill | job_mimic | slot_rule_boss_unverified | potency_placeholder,renamed_collides_with_player_command |
| 23494 | Wyvern Dive | MonsterAttackWeaponSkill | job_mimic | slot_rule_boss_unverified | potency_from_magnitude,aoe_circle_on_target |
| 23495 | Dragon's Grasp | MonsterAttackWeaponSkill | job_mimic | slot_rule_boss_unverified | potency_placeholder |
| 23496 | Ring of Thorns | MonsterAttackWeaponSkill | job_mimic | slot_rule_boss_unverified | potency_placeholder |
| 23500 | Sandtrap | MonsterAttackWeaponSkill | sand_boss | slot_rule_boss_unverified | tp_default_1000,potency_placeholder |
| 23501 | Sand Pillar | MonsterAttackWeaponSkill | sand_boss | slot_rule_boss_unverified | tp_default_1000,potency_placeholder |
| 23506 | Sand Pillar | MonsterSubStatWeaponSkill | sand_boss | slot_rule_boss_unverified | tp_default_1000,potency_from_magnitude |
| 23507 | Sand Spire | MonsterSubStatWeaponSkill | sand_boss | slot_rule_boss_unverified | tp_default_1000,potency_from_magnitude |
| 23508 | Fire II | CmnAttackMagic | - | player_spell_design | spell,anim_from_player_spell,magnitude_is_potency |
| 23511 | Blizzard II | CmnAttackMagic | - | player_spell_design | spell,anim_from_player_spell,magnitude_is_potency |
| 23514 | Aero II | CmnAttackMagic | - | player_spell_design | spell,anim_from_player_spell,magnitude_is_potency |
| 23517 | Stone II | CmnAttackMagic | - | player_spell_design | spell,anim_from_player_spell,magnitude_is_potency |
| 23520 | Thunder II | CmnAttackMagic | - | player_spell_design | spell,anim_from_player_spell,magnitude_is_potency |
| 23535 | Ranged Attack | MonsterRangeAttack | - | ranged_guess | potency_placeholder |
| 23537 | Downburst | GarudaAttackWeaponSkill | garuda | slot_rule_boss_unverified | potency_placeholder |
| 23538 | Wicked Wheel | GarudaAttackWeaponSkill | garuda | slot_rule_boss_unverified | potency_placeholder |
| 23539 | Slipstream | GarudaAttackWeaponSkill | garuda | slot_rule_boss_unverified | potency_placeholder |
| 23540 | Mistral Song | GarudaAttackWeaponSkill | garuda | slot_rule_boss_unverified | tp_default_1000,potency_placeholder |
| 23541 | Mistral Shriek | GarudaAttackWeaponSkill | garuda | slot_rule_boss_unverified | tp_default_1000,potency_from_magnitude |
| 23546 | Aerial Blast | GarudaAttackWeaponSkill | garuda | slot_rule_boss_unverified | tp_default_1000,potency_placeholder |
| 23550 | Featherlance | GarudaAttackWeaponSkill | garuda | slot_rule_boss_unverified | tp_default_1000,potency_placeholder |
| 23552 | Thermal Tumult | GarudaAttackWeaponSkill | garuda | slot_rule_boss_unverified | tp_default_1000,status_only_no_status_mapped |
| 23556 | Great Whirlwind | GarudaAttackWeaponSkill | garuda | slot_rule_boss_unverified | tp_default_1000,potency_placeholder |
| 23559 | Eye of the Storm | GarudaAttackWeaponSkill | garuda | slot_rule_boss_unverified | tp_default_1000,potency_placeholder |
| 23560 | Formic Pheromones | MonsterAbility | antling variant_of=23229 | slot_rule_variant | target_self_guess |
| 23565 | Cermet Drill | MonsterAttackWeaponSkill | magitek | slot_rule_boss_unverified | potency_placeholder |
| 23566 | Drill Cannon | MonsterAttackWeaponSkill | magitek | slot_rule_boss_unverified | potency_placeholder |
| 23567 | Overcharge | MonsterAttackWeaponSkill | magitek | slot_rule_boss_unverified | potency_placeholder |
| 23568 | Mistral Song | GarudaAttackWeaponSkill | garuda variant_of=23540 | slot_rule_variant | tp_default_1000,potency_placeholder |
| 23569 | Mistral Shriek | GarudaAttackWeaponSkill | garuda variant_of=23541 | slot_rule_variant | tp_default_1000,potency_placeholder |
| 23570 | Aerial Blast | GarudaAttackWeaponSkill | garuda variant_of=23546 | slot_rule_variant | tp_default_1000,potency_placeholder |
| 23571 | Aerial Blast | GarudaAttackWeaponSkill | garuda variant_of=23546 | slot_rule_variant | tp_default_1000,potency_placeholder |
| 23572 | Aerial Blast | GarudaAttackWeaponSkill | garuda variant_of=23546 | slot_rule_variant | tp_default_1000,potency_placeholder |
| 23573 | Featherlance | GarudaAttackWeaponSkill | garuda variant_of=23550 | slot_rule_variant | tp_default_1000,potency_placeholder |
| 23577 | Sear | MonsterAttackWeaponSkill | ifrit variant_of=23361 | slot_rule_variant | tp_default_1000,potency_placeholder |
| 23578 | Vulcan Burst | MonsterAttackWeaponSkill | ifrit variant_of=23362 | slot_rule_variant | tp_default_1000,potency_placeholder |
| 23579 | Incinerate | IfritAttackWeaponSkill | ifrit variant_of=23363 | slot_rule_variant | tp_default_1000,potency_placeholder |
| 23580 | Crimson Cyclone | IfritSubStatWeaponSkill | ifrit variant_of=23365 | slot_rule_variant | tp_default_1000,potency_placeholder |
| 23581 | Hellfire | IfritAttackWeaponSkill | ifrit variant_of=23368 | slot_rule_variant | tp_default_1000,potency_placeholder |
| 23582 | Eruption | MonsterSubStatWeaponSkill | ifrit variant_of=23364 | slot_rule_variant | tp_default_1000,potency_placeholder |
| 23583 | Radiant Plume | MonsterSubStatWeaponSkill | ifrit variant_of=23367 | slot_rule_variant | tp_default_1000,potency_placeholder |
| 23586 | Sunset Plumes | MonsterAttackWeaponSkill | ixal variant_of=23194 | slot_rule_variant | potency_from_magnitude |
| 23587 | Infuriate | MonsterAbility | amaljaa variant_of=23202 | slot_rule_variant | target_self_guess |
| 23588 | Grim Fate | MonsterAttackWeaponSkill | nm_grim variant_of=23352 | slot_rule_variant | tp_default_1000,potency_placeholder |
| 23589 | Ranged Attack | MonsterRangeAttack | - | ranged_guess | potency_from_magnitude |
| 23590 | Desolation | MonsterAttackWeaponSkill | nm_grim variant_of=23354 | slot_rule_variant | tp_default_1000,potency_placeholder |
| 23591 | Scrutinize | MonsterAbility | amaljaa variant_of=23201 | slot_rule_variant | target_self_guess |
| 23594 | Eruption | MonsterSubStatWeaponSkill | ifrit variant_of=23364 | slot_rule_variant | tp_default_1000,potency_placeholder |
| 23595 | Radiant Plume | MonsterSubStatWeaponSkill | ifrit variant_of=23367 | slot_rule_variant | tp_default_1000,potency_placeholder |
| 23596 | Megaflare | WhiteGeneralAttackWeaponSkill | bahamut | slot_rule_boss_unverified | tp_default_1000,potency_placeholder |
| 23603 | Thermionic Beam | WhiteGeneralAttackWeaponSkill | bahamut | slot_rule_boss_unverified | potency_placeholder |
| 23604 | Thermionic Burst | MonsterAttackWeaponSkill | bahamut | slot_rule_boss_unverified | tp_default_1000,potency_placeholder |
| 23605 | Plasma Acoustics | MonsterAttackWeaponSkill | bahamut | slot_rule_boss_unverified | status_only_no_status_mapped |
| 23608 | Dalamud Dive | WhiteGeneralAttackWeaponSkill | bahamut | slot_rule_boss_unverified | tp_default_1000,potency_placeholder |
| 23610 | Dalamud Dive | MonsterAttackWeaponSkill | bahamut | slot_rule_boss_unverified | tp_default_1000,potency_placeholder |
| 23611 | Iron Chariot | MonsterAttackWeaponSkill | bahamut | slot_rule_boss_unverified | status_only_no_status_mapped |
| 23612 | Lunar Dynamo | MonsterAttackWeaponSkill | bahamut | slot_rule_boss_unverified | potency_placeholder |
| 23613 | Ravensbeak | MonsterAttackWeaponSkill | bahamut | slot_rule_boss_unverified | status_only_no_status_mapped |
| 23614 | Chaos Thrust | MonsterAttackWeaponSkill | bahamut | slot_rule_boss_unverified | status_only_no_status_mapped,renamed_collides_with_player_command |
| 23615 | Twisting Vice | MonsterAttackWeaponSkill | bahamut | slot_rule_boss_unverified | status_only_no_status_mapped |
| 23616 | explosion | WhiteGeneralAttackWeaponSkill | bahamut | slot_rule_boss_unverified | tp_default_1000,potency_placeholder |
| 23617 | Aetherial Emission | MonsterAttackWeaponSkill | bahamut | slot_rule_boss_unverified | tp_default_1000,potency_placeholder,aoe_circle_on_target |
| 23618 | Cavernous Maw | MonsterAttackWeaponSkill | bahamut | slot_rule_boss_unverified | tp_default_1000,potency_placeholder |
| 23619 | Voidbrume | MonsterAttackWeaponSkill | bahamut | slot_rule_boss_unverified | tp_default_1000,potency_from_magnitude |
| 23620 | Aetherial Eruption | MonsterAttackWeaponSkill | bahamut | slot_rule_boss_unverified | tp_default_1000,potency_from_magnitude |
| 23621 | Aetherial Eruption | MonsterAttackWeaponSkill | bahamut | slot_rule_boss_unverified | tp_default_1000,potency_from_magnitude |
| 23622 | Aetherial Eruption | MonsterAttackWeaponSkill | bahamut | slot_rule_boss_unverified | tp_default_1000,potency_from_magnitude |
| 23623 | Cataclysm | MonsterAttackWeaponSkill | bahamut | slot_rule_boss_unverified | tp_default_1000,potency_placeholder |
| 23624 | Megaflare | WhiteGeneralAttackWeaponSkill | bahamut | slot_rule_boss_unverified | tp_default_1000,potency_placeholder |
| 23625 | Megaflare | WhiteGeneralAttackWeaponSkill | bahamut | slot_rule_boss_unverified | tp_default_1000,potency_from_magnitude |
| 23626 | Megaflare | WhiteGeneralAttackWeaponSkill | bahamut | slot_rule_boss_unverified | tp_default_1000,potency_placeholder |
| 23627 | Lunar Dynamo | MonsterAttackWeaponSkill | bahamut | slot_rule_boss_unverified | potency_placeholder |
| 23628 | Self-destruct | MonsterAttackWeaponSkill | bahamut variant_of=23033 | slot_rule_variant | tp_default_1000,potency_placeholder |
| 23629 | 100-tonze Swipe | MonsterAttackWeaponSkill | bahamut variant_of=23480 | slot_rule_variant | potency_placeholder |
| 23630 | 100-tonze Swing | MonsterAttackWeaponSkill | bahamut variant_of=23481 | slot_rule_variant | potency_placeholder |
| 23631 | Fierce Ravensbeak | MonsterAttackWeaponSkill | bahamut | slot_rule_boss_unverified | tp_default_1000,potency_placeholder |
| 23638 | Heavy Heel | MonsterAttackWeaponSkill | titan variant_of=23385 | slot_rule_variant | potency_placeholder |
| 23639 | Plaincracker | MonsterAttackWeaponSkill | titan variant_of=23386 | slot_rule_variant | potency_placeholder |
| 23640 | Boulder Clap | MonsterAttackWeaponSkill | titan variant_of=23387 | slot_rule_variant | potency_placeholder |
| 23641 | Landslide | MonsterAttackWeaponSkill | titan variant_of=23388 | slot_rule_variant | potency_placeholder |
| 23642 | Switch Swipe | MonsterAttackWeaponSkill | treant variant_of=23440 | slot_rule_variant | potency_placeholder |
| 23643 | Switch Swipe | MonsterAttackWeaponSkill | treant variant_of=23440 | slot_rule_variant | potency_placeholder |
| 23645 | explosion | WhiteGeneralAttackWeaponSkill | bahamut variant_of=23616 | slot_rule_variant | tp_default_1000,potency_placeholder |
