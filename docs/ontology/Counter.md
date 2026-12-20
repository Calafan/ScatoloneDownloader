# Counter

The rulings for `CardEffect.Counter` as they stand today. The one-line tooltip shown in the tagger
is in [`EffectGlossary.cs`](../../ScatoloneDownloader/Mtg/EffectGlossary.cs). Each rule carries the
date of the decision that holds it; how it got there is in the git history of this file.

## Definition

Somebody else's SPELL OR ABILITY taken off the stack before it resolves, by an answer YOU time: a
target, or a moment (flash, entering, turned face up, an instant that ends the turn) (2026-11-08).
Counterspell is the card. Off the stack means countered, exiled, returned to its owner's hand, put
into its owner's library or airbent. Out, each with its why below: a trigger that counters by itself
whatever is cast; one of your own spells; a counter that protects only the card itself; the
counterspell a created token carries in its quotes; a turn ended by a sorcery or only on your own
turn.

## What leaves the stack

- An ABILITY countered is the same answer as a spell, activated or triggered (Tishana's Tidebinder,
  Brown Ouphe, Rust, Interdict, Emerald Dragon), with "unless that ability's controller pays" among
  them (Adric, Ayesha Tanaka) (2026-10-13). A LOYALTY ability is an activated one, "counter target
  loyalty ability of a planeswalker" (Verdant Command; 2026-11-12).
- A spell CHOSEN first and countered further on (Aether Spike, Swallowed by Leviathan, Invert
  Polarity), EXILED (Smirking Spelljacker, Ertai's Meddling), RETURNED to its owner's hand
  (Reprieve, Spellscorn Coven, Obscura Interceptor), put into its owner's LIBRARY (Sudden Setback)
  or AIRBENT (Aang, Swift Savior) (2026-10-13).
- The spell may be chosen by naming its controller: Mages' Contest's "You and target spell's
  controller bid life … If you win the bidding, counter that spell" (2026-12-20).
- A target that can be a spell OR a permanent keeps Bounce beside this tag (Sudden Setback, Press
  the Enemy, Sink into Stupor; 2026-10-13), and so does Aether Gust. A spell put back in the
  library, chosen as "up to one target creature spell or planeswalker spell", aims only at spells
  and is this tag alone (Subtlety; 2026-11-24).

## How many

- Any count: "up to one" (Repulsive Mutation), a list across its commas, "artifact, creature, or
  planeswalker spell" (Strix Serenade) (2026-10-13), "up to four" or "up to two" targets (Katara's
  Reversal, Double Negative), "exile any number of target spells" (Mindbreak Trap) (2026-11-08).
- All at once, at the moment you choose: "counter all other spells" (Reverse the Polarity;
  2026-10-13), "counter all abilities your opponents control" as the card is turned face up
  (Kadena's Silencer, Summary Dismissal), an instant's "for each spell and ability your opponents
  control, counter it" (Whirlwind Denial) (2026-11-08).

## Who times it

- A TRIGGER that counters by itself whatever is cast is a rule of the table, like ward, and not this
  tag, a tax to pay included (2026-12-20). Out: Jin-Gitaxias, Progress Tyrant, Invoke Prejudice,
  Swindler's Scheme, Boromir (opponents only), and the symmetric Nether Void, Cephalid Shrine, Void
  Mirror, Vexing Bauble, Presence of the Master, In the Eye of Chaos, Bazaar of Wonders, Chalice of
  the Void, Counterbalance, Lavinia, Erayo and Lunar Force.
- A trigger that lets ANOTHER player pay to counter the spell is that player's answer, chosen and
  paid, and keeps the tag (Ice Cave; 2026-12-13). A spell that offers its own counter to whoever
  pays is your own spell (Dash Hopes).
- The ward-like "becomes the target of …, counter that spell or ability" is the same rule of the
  table (Frost Titan, Kira, Great Glass-Spinner; Parnesse, the Subtle Brush is Protection)
  (2026-11-08).
- A counter on entering or on being turned face up is timed by you, as flash is (Kadena's Silencer;
  2026-11-08).
- "End the turn" exiles every spell and ability on the stack, and is this tag on an INSTANT only,
  cast with their spell on the stack (Hurkyl's Final Meditation, Time Stop, Discontinuity, Glorious
  End). A sorcery never has their spell on the stack (Ultima, Day's Undoing), and an ability that
  ends only your own turn is a combo piece (Obeka, Brute Chronologist; Sundial of the Infinite)
  (2026-11-08).

## Whose spell

- Not one of YOUR OWN spells, which is nobody's answer (Goblin Artisans, Krark, the Thumbless;
  2026-10-13).
- Not a counter that protects ONLY the card itself, which is neither Counter nor Protection, the
  self rule every tag keeps: Mistfolk's "counter target spell that targets this creature". A counter
  for what targets you or anything of yours keeps the tag: Cerulean Drake's "targets you", Avoid
  Fate's and Ring of Immortals' "a permanent you control", Vigilant Martyr's "an enchantment"
  (2026-11-08).

## Other borders

- The counterspell a created TOKEN carries in its quotes is the token's, as its damage is for Burn
  (Mage's Attendant; 2026-10-13).
