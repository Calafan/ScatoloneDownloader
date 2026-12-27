# DeathAffinity

The rulings for `CardEffect.DeathAffinity` as they stand today. The one-line tooltip shown in the
tagger is in [`EffectGlossary.cs`](../../ScatoloneDownloader/Mtg/EffectGlossary.cs). Each rule
carries the date of the decision that holds it; how it got there is in the git history of this file.

## Definition

The card PAYS YOU WHEN OTHER PERMANENTS DIE or are sacrificed: every death and every sacrifice, not
only of your own creatures (2026-12-26). Blood Artist is the card. Making somebody sacrifice is
Sacrifice.

## In

- OTHERS DYING, yours or theirs, also beside the card's own death (Blood Artist, Massacre Wurm,
  Grave Pact), and any permanent put into a graveyard from the battlefield (Disciple of the Vault,
  Titania, Protector of Argoth; 2026-12-26).
- The EQUIPPED creature dying (Skullclamp): the Equipment moves to the next one (2026-12-26).
- EACH SACRIFICE, by you or by anybody, of a permanent, a creature, an artifact or a token of any
  type (Mayhem Devil, Tergrid, God of Fright, Biotech Specialist, Mirkwood Bats; 2026-12-27).
- THE DEAD OF THIS TURN: morbid, a count of them, what was sacrificed, their return (Tragic Slip,
  Season of Loss, Brought Back; 2026-12-26).
- A payoff for dying GIVEN TO ALL your creatures (Mikaeus, the Unhallowed; 2026-12-26).

## Out

- The card's OWN death or sacrifice (Solemn Simulacrum, Hatching Plans; 2026-12-26).
- The ENCHANTED creature's death (Demonic Vigor): the Aura goes with it (2026-12-26).
- A creature this card KILLED or damaged (Sengir Vampire; 2026-12-26).
- The death of a TRIBE's members (Rotlung Reanimator), asked of the dead creature (Avacyn's Collar)
  or as a condition (Relic Vial) too, unless the card makes them itself (Slimefoot, the Stowaway,
  Jenova, Ancient Calamity). Its tokens do not count when the dead must be nontoken (Siege Veteran;
  2026-12-26).
- The sacrifice of ONE TYPE: a resource token (Tireless Tracker's Clue, Captain Lannery Storm's
  Treasure, Trail of Crumbs' Food), a Desert (Desert Warfare), or a creature type even when the card
  makes it itself (Writhing Chrysalis); also your Clue put into a graveyard (Teysa, Opulent
  Oligarch). Ygra, Eater of All stays in: every creature is a Food there (2026-12-27).
- A permanent that LEAVES THE BATTLEFIELD in any way, each time (Genku, Future Shaper) or once this
  turn (Fatal Push; 2026-12-26).
- The dead only EXILED (Cry of the Carnarium), and a sacrifice paid once (Village Rites;
  2026-12-26).
