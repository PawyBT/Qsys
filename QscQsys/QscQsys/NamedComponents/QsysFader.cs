using System;
using System.Globalization;
using Crestron.SimplSharp;
using QscQsys.Intermediaries;
using QscQsys.Utils;

namespace QscQsys.NamedComponents
{
    public class QsysFader : AbstractQsysComponent
    {
        public const ushort GainStringRoundingRaw = 0;
        public const ushort GainStringRoundingWhole = 1;
        public const ushort GainStringRoundingHalf = 2;

        public delegate void VolumeChange(SimplSharpString cName, ushort value);
        public delegate void MuteChange(SimplSharpString cName, ushort value);
        public delegate void GainStringChange(SimplSharpString cName, SimplSharpString value);
        public delegate void FormattedGainStringChange(SimplSharpString cName, SimplSharpString value);
        public VolumeChange newVolumeChange { get; set; }
        public MuteChange newMuteChange { get; set; }
        public GainStringChange newGainStringChange { get; set; }
        public FormattedGainStringChange newFormattedGainStringChange { get; set; }

        private bool _currentMute;
        private string _currentGainString;
        private string _currentFormattedGainString;
        private double _currentGainDb;
        private int _currentLvl;
        private ushort _gainStringRoundingMode;

        private NamedComponentControl _gainControl;
        private NamedComponentControl _muteControl;

        public NamedComponentControl GainControl
        {
            get { return _gainControl; }
            private set
            {
                if (_gainControl == value)
                    return;

                UnsubscribeGainControl(_gainControl);
                _gainControl = value;
                SubscribeGainControl(_gainControl);

            }
        }

        public NamedComponentControl MuteControl
        {
            get { return _muteControl; }
            private set
            {
                if (_muteControl == value)
                    return;

                UnsubscribeMuteControl(_muteControl);
                _muteControl = value;
                SubscribeMuteControl(_muteControl);

            }
        }

        public bool MuteValue { get { return _currentMute; } }
        public int VolumeValue { get { return _currentLvl; } }
        public string GainValue { get { return _currentGainString; } }
        public string FormattedGainValue { get { return _currentFormattedGainString; } }

        public void Initialize(string coreId, string componentName)
        {
            InternalInitialize(coreId, componentName);
        }

        public void SetGainStringRoundingMode(ushort value)
        {
            _gainStringRoundingMode = value;
            _currentFormattedGainString = FormatGainString(_currentGainDb, _currentGainString);
        }

        protected override void HandleComponentUpdated(NamedComponent component)
        {
            base.HandleComponentUpdated(component);

            if (component == null)
            {
                GainControl = null;
                MuteControl = null;
                return;
            }

            GainControl = component.LazyLoadComponentControl(ControlNameUtils.GetGainControlName());
            MuteControl = component.LazyLoadComponentControl(ControlNameUtils.GetMuteControlName());
        }

        #region Gain Control Callbacks

        private void SubscribeGainControl(NamedComponentControl gainControl)
        {
            if (gainControl == null)
                return;

            gainControl.OnStateChanged += GainControlOnStateChanged;
        }

        private void UnsubscribeGainControl(NamedComponentControl gainControl)
        {
            if (gainControl == null)
                return;

            gainControl.OnStateChanged += GainControlOnStateChanged;
        }

        private void GainControlOnStateChanged(object sender, QsysInternalEventsArgs args)
        {
            if (args.Type == "position" || args.Type == "change")
            {
                _currentLvl = SimplUtils.ScaleToUshort(args.Position);

                var callback = newVolumeChange;
                if (callback != null)
                    callback(ComponentName, (ushort)_currentLvl);
            }

            if (args.Type == "value" || args.Type == "change")
            {
                _currentGainDb = args.Value;
                _currentGainString = args.StringValue;
                _currentFormattedGainString = FormatGainString(_currentGainDb, _currentGainString);

                var callback = newGainStringChange;
                if (callback != null && !string.IsNullOrEmpty(_currentGainString))
                    callback(ComponentName, _currentGainString);

                var formattedCallback = newFormattedGainStringChange;
                if (formattedCallback != null && !string.IsNullOrEmpty(_currentFormattedGainString))
                    formattedCallback(ComponentName, _currentFormattedGainString);
            }
        }

        private string FormatGainString(double gainValue, string rawGainString)
        {
            if (string.IsNullOrEmpty(rawGainString))
                return string.Empty;

            if (_gainStringRoundingMode == GainStringRoundingRaw)
                return rawGainString;

            double roundedValue;

            switch (_gainStringRoundingMode)
            {
                case GainStringRoundingWhole:
                    roundedValue = Math.Round(gainValue, 0, MidpointRounding.AwayFromZero);
                    break;

                case GainStringRoundingHalf:
                    roundedValue = Math.Round(gainValue * 2d, 0, MidpointRounding.AwayFromZero) / 2d;
                    break;

                default:
                    return rawGainString;
            }

            if (Math.Abs(roundedValue) < QsysCore.TOLERANCE)
                return "0dB";

            var hasFraction = Math.Abs(roundedValue % 1d) > QsysCore.TOLERANCE;
            var sourceHasFraction = rawGainString.IndexOf('.') >= 0 || rawGainString.IndexOf(',') >= 0;
            var numberFormat = hasFraction || (_gainStringRoundingMode == GainStringRoundingHalf && sourceHasFraction)
                ? "0.0"
                : "0";
            var prefix = roundedValue > 0 ? "+" : string.Empty;

            return prefix + roundedValue.ToString(numberFormat, CultureInfo.InvariantCulture) + "dB";
        }

        #endregion

        #region Mute Control Callbacks

        private void SubscribeMuteControl(NamedComponentControl muteControl)
        {
            if (muteControl == null)
                return;

            muteControl.OnStateChanged += MuteControlOnStateChanged;
        }

        private void UnsubscribeMuteControl(NamedComponentControl muteControl)
        {
            if (muteControl == null)
                return;

            muteControl.OnStateChanged += MuteControlOnStateChanged;
        }

        private void MuteControlOnStateChanged(object sender, QsysInternalEventsArgs args)
        {
            _currentMute = args.BoolValue;

            var callback = newMuteChange;
            if (callback != null)
                callback(ComponentName, _currentMute.BoolToSplus());
        }

        #endregion

        /// <summary>
        /// Sets the current volume value.
        /// </summary>
        /// <param name="value">Volume value to set the fader to.</param>
        public void Volume(ushort value)
        {
            if (GainControl != null)
                GainControl.SendChangePosition(SimplUtils.ScaleToDouble(value));
        }

        public void Decibels(double value)
        {
            if (GainControl != null)
                GainControl.SendChangeDoubleValue(value);
        }

        public void Decibels(short value)
        {
            Decibels((double)value);
        }

        /// <summary>
        /// Sets the current mute state.
        /// </summary>
        /// <param name="value">The state to set the mute.</param>
        public void Mute(bool value)
        {
            if (MuteControl != null)
                MuteControl.SendChangeBoolValue(value);
        }

        /// <summary>
        /// Sets the current mute state.
        /// </summary>
        /// <param name="value">The state to set the mute.</param>
        public void Mute(ushort value)
        {
            Mute(value.BoolFromSplus());
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);

            if (disposing)
            {
                GainControl = null;
                MuteControl = null;
            }
        }
    }
}