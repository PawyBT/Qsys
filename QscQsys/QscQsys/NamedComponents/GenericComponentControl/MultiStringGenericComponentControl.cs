using System.Collections.Generic;
using Crestron.SimplSharp;
using JetBrains.Annotations;
using QscQsys.Intermediaries;

namespace QscQsys.NamedComponents.GenericComponentControl
{
    public sealed class MultiStringGenericComponentControl : AbstractQsysComponent
    {
        public delegate void IndexedStringChange(SimplSharpString cName, ushort index, SimplSharpString stringData);

        [PublicAPI("S+")]
        public IndexedStringChange newIndexedStringChange { get; set; }

        private readonly Dictionary<NamedComponentControl, int> _controls;
        private readonly List<NamedComponentControl> _controlsByIndex;

        public int ControlCount { get; private set; }
        public string BaseControlName { get; private set; }
        public string Separator { get; private set; }
        public int StartIndex { get; private set; }

        public MultiStringGenericComponentControl()
        {
            _controls = new Dictionary<NamedComponentControl, int>();
            _controlsByIndex = new List<NamedComponentControl>();
        }

        [PublicAPI("S+")]
        public void Initialize(string coreId, string componentName, string baseControlName, string separator, ushort controlCount, ushort startIndex)
        {
            BaseControlName = baseControlName;
            Separator = string.IsNullOrEmpty(separator) ? " " : separator;
            ControlCount = controlCount;
            StartIndex = startIndex == 0 ? 0 : 1;
            InternalInitialize(coreId, componentName);
        }

        protected override void HandleComponentUpdated(NamedComponent component)
        {
            base.HandleComponentUpdated(component);

            lock (_controls)
            {
                foreach (var control in _controls.Keys)
                    UnsubscribeControl(control);
                _controls.Clear();
                _controlsByIndex.Clear();

                if (component == null)
                    return;

                // Pad index 0 so index 1 maps to _controlsByIndex[1]
                _controlsByIndex.Add(null);

                for (int i = 0; i < ControlCount; i++)
                {
                    int nameIndex = StartIndex + i;
                    int slotIndex = i + 1; // 1-based slot in _controlsByIndex
                    string controlName = BaseControlName + Separator + nameIndex;
                    var control = component.LazyLoadComponentControl(controlName);
                    _controls.Add(control, slotIndex);
                    _controlsByIndex.Add(control);
                    SubscribeControl(control);
                }
            }
        }

        [PublicAPI("S+")]
        public void SetString(ushort index, string value)
        {
            lock (_controls)
            {
                if (index < 1 || index > ControlCount || index >= _controlsByIndex.Count)
                    return;

                var control = _controlsByIndex[index];
                if (control != null)
                    control.SendChangeStringValue(value);
            }
        }

        private void SubscribeControl(NamedComponentControl control)
        {
            if (control == null)
                return;

            control.OnStateChanged += ControlOnStateChanged;
        }

        private void UnsubscribeControl(NamedComponentControl control)
        {
            if (control == null)
                return;

            control.OnStateChanged -= ControlOnStateChanged;
        }

        private void ControlOnStateChanged(object sender, QsysInternalEventsArgs args)
        {
            var control = sender as NamedComponentControl;
            if (control == null)
                return;

            int index;
            lock (_controls)
            {
                if (!_controls.TryGetValue(control, out index))
                    return;
            }

            var callback = newIndexedStringChange;
            if (callback != null)
                callback(ComponentName, (ushort)index, args.Data != null ? args.Data.StringValue : string.Empty);
        }
    }
}
