using SinTachiePlugin.PartAnimation;
using System.Collections.Immutable;
using System.ComponentModel;
using YukkuriMovieMaker.Commons;

namespace SinTachiePlugin.Control.PartAnimationValueList
{
    class PartAnimationValueListViewModel : Bindable, IPropertyEditorControl, IDisposable
    {
        private readonly INotifyPropertyChanged _item;
        private readonly ItemProperty[] _properties;

        public event EventHandler? BeginEdit;
        public event EventHandler? EndEdit;

        public List<PartAnimationValueExtra> Values { get => _values; set => Set(ref _values, value); }
        private List<PartAnimationValueExtra> _values = [];

        public int SelectedIndex { get => _selectedIndex; set => Set(ref _selectedIndex, value); }
        int _selectedIndex = -1;

        public PartAnimationValueListViewModel(ItemProperty[] properties)
        {
            _properties = properties;

            _item = (INotifyPropertyChanged)properties[0].PropertyOwner;
            _item.PropertyChanged += Item_PropertyChanged;

            UpdateValues();
        }

        private void Item_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == _properties[0].PropertyInfo.Name)
                UpdateValues();
        }

        public void CopyToOtherItems()
        {
            var otherProperties = _properties.Skip(1);
            foreach (var property in otherProperties)
                property.SetValue(Values.Select(x => new PartAnimationValueExtra(x)).ToImmutableList());
        }

        private void UpdateValues()
        {
            ImmutableList<PartAnimationValueExtra> list = _properties[0].GetValue<ImmutableList<PartAnimationValueExtra>>() ?? [];

            if (!Values.SequenceEqual(list))
                Values = [.. list];
        }

        public void SetProperties(List<PartAnimationValueExtra> list)
        {
            foreach (var property in _properties)
                property.SetValue(list.ToImmutableList());
        }

        public void InsertItems(List<PartAnimationValueExtra> items)
        {
            if (items.Count == 0 || SelectedIndex < -1 || SelectedIndex >= Values.Count)
                return;

            int index = SelectedIndex;
            BeginEdit?.Invoke(this, EventArgs.Empty);
            List<PartAnimationValueExtra> values = [.. Values];
            values.InsertRange(index + 1, items);
            SetProperties(values);
            EndEdit?.Invoke(this, EventArgs.Empty);
            SelectedIndex = index + 1;
        }

        public void RemoveItems(List<PartAnimationValueExtra> items)
        {
            if (items.Count == 0)
                return;

            int index = SelectedIndex;
            BeginEdit?.Invoke(this, EventArgs.Empty);
            List<PartAnimationValueExtra> values = [.. Values];

            foreach (PartAnimationValueExtra value in items)
                values.Remove(value);

            SetProperties(values);
            EndEdit?.Invoke(this, EventArgs.Empty);
            SelectedIndex = Math.Min(index, Values.Count - 1);
        }

        public bool CanMoveUpItem()
        {
            return SelectedIndex > 0;
        }

        public void MoveUpItem()
        {
            if (SelectedIndex < 1 || SelectedIndex >= Values.Count)
                return;

            int index = SelectedIndex;
            BeginEdit?.Invoke(this, EventArgs.Empty);
            List<PartAnimationValueExtra> values = [.. Values];
            PartAnimationValueExtra value = values[index];
            values.RemoveAt(index);
            values.Insert(index - 1, value);
            SetProperties(values);
            EndEdit?.Invoke(this, EventArgs.Empty);
            SelectedIndex = index - 1;
        }

        public bool CanMoveDownItem()
        {
            return SelectedIndex >= 0 && SelectedIndex < Values.Count - 1;
        }

        public void MoveDownItem()
        {
            if (SelectedIndex < 0 || SelectedIndex >= Values.Count - 1)
                return;

            int index = SelectedIndex;
            BeginEdit?.Invoke(this, EventArgs.Empty);
            List<PartAnimationValueExtra> values = [.. Values];
            PartAnimationValueExtra value = values[index];
            values.RemoveAt(index);
            values.Insert(index + 1, value);
            SetProperties(values);
            EndEdit?.Invoke(this, EventArgs.Empty);
            SelectedIndex = index + 1;
        }

        public void Dispose()
        {
            _item.PropertyChanged -= Item_PropertyChanged;
        }
    }
}
