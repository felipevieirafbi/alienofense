using System;
using System.Collections.Generic;

namespace ChronoCoalition.Core.Combat
{
    public sealed class DraftSystem
    {
        private readonly CombatModifiers _modifiers = new CombatModifiers();
        private readonly List<string> _pickedPowerIds = new List<string>();
        private readonly List<DraftPowerDefinition> _currentOffer = new List<DraftPowerDefinition>(3);
        private readonly Dictionary<string, int> _stacks = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        private readonly IReadOnlyList<string> _pickedPowerIdsView;
        private readonly IReadOnlyList<DraftPowerDefinition> _currentOfferView;
        private readonly Random _defaultRng = new Random();

        public CombatModifiers Modifiers
        {
            get { return _modifiers; }
        }

        public IReadOnlyList<string> PickedPowerIds
        {
            get { return _pickedPowerIdsView; }
        }

        public IReadOnlyList<DraftPowerDefinition> CurrentOffer
        {
            get { return _currentOfferView; }
        }

        public int DraftsCompleted { get; private set; }
        public bool IsOfferOpen { get; private set; }

        public DraftSystem()
        {
            _pickedPowerIdsView = _pickedPowerIds.AsReadOnly();
            _currentOfferView = _currentOffer.AsReadOnly();
        }

        public DraftPowerDefinition[] OfferThree(int? seed = null)
        {
            List<DraftPowerDefinition> eligible = new List<DraftPowerDefinition>(DraftPowerCatalog.AllPowers.Length);
            for (int i = 0; i < DraftPowerCatalog.AllPowers.Length; i++)
            {
                DraftPowerDefinition candidate = DraftPowerCatalog.AllPowers[i];
                if (GetStackCount(candidate.Id) < candidate.MaxStacks)
                {
                    eligible.Add(candidate);
                }
            }

            Random rng = seed.HasValue ? new Random(seed.Value) : _defaultRng;
            for (int i = eligible.Count - 1; i > 0; i--)
            {
                int swapIdx = rng.Next(i + 1);
                DraftPowerDefinition temp = eligible[i];
                eligible[i] = eligible[swapIdx];
                eligible[swapIdx] = temp;
            }

            int offerCount = Math.Min(3, eligible.Count);
            _currentOffer.Clear();
            DraftPowerDefinition[] result = new DraftPowerDefinition[offerCount];
            for (int i = 0; i < offerCount; i++)
            {
                _currentOffer.Add(eligible[i]);
                result[i] = eligible[i];
            }

            IsOfferOpen = offerCount > 0;
            return result;
        }

        public bool TryPick(
            int slotIndex,
            out DraftPowerDefinition picked,
            out float immediateHeroHeal,
            out float immediateMaxHpDelta,
            out float immediateAnchorHeal)
        {
            picked = default(DraftPowerDefinition);
            immediateHeroHeal = 0f;
            immediateMaxHpDelta = 0f;
            immediateAnchorHeal = 0f;

            if (!IsOfferOpen || slotIndex < 0 || slotIndex >= _currentOffer.Count)
            {
                return false;
            }

            DraftPowerDefinition selected = _currentOffer[slotIndex];
            int currentStacks = GetStackCount(selected.Id);
            if (currentStacks >= selected.MaxStacks)
            {
                return false;
            }

            _stacks[selected.Id] = currentStacks + 1;
            _pickedPowerIds.Add(selected.Id);
            DraftPowerCatalog.ApplyPowerEffect(
                selected.Id,
                _modifiers,
                out immediateHeroHeal,
                out immediateMaxHpDelta,
                out immediateAnchorHeal);

            DraftsCompleted += 1;
            _currentOffer.Clear();
            IsOfferOpen = false;
            picked = selected;
            return true;
        }

        public int GetStackCount(string powerId)
        {
            if (string.IsNullOrWhiteSpace(powerId))
            {
                return 0;
            }

            int count;
            return _stacks.TryGetValue(powerId.Trim(), out count) ? count : 0;
        }

        public void ResetRunPowers()
        {
            _modifiers.ResetToDefaults();
            _pickedPowerIds.Clear();
            _currentOffer.Clear();
            _stacks.Clear();
            DraftsCompleted = 0;
            IsOfferOpen = false;
        }
    }
}
