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
        public delegate void VolumePercentChange(SimplSharpString cName, ushort value);
        public delegate void MuteChange(SimplSharpString cName, ushort value);
        public delegate void GainStringChange(SimplSharpString cName, SimplSharpString value);
        public delegate void FormattedGainStringChange(SimplSharpString cName, SimplSharpString value);
        public VolumeChange newVolumeChange { get; set; }
        public VolumePercentChange newVolumePercentChange { get; set; }
        public MuteChange newMuteChange { get; set; }
        public GainStringChange newGainStringChange { get; set; }
        public FormattedGainStringChange newFormattedGainStringChange { get; set; }

        private bool _currentMute;
        private string _currentGainString;
        private string _currentFormattedGainString;
        private double _currentGainDb;
        private int _currentLvl;
        private ushort _gainStringRoundingMode;
        private double _currentStepperHoldOffSeconds = 0.3d;
        private double _currentStepperTimeSeconds = 0.1d;
        private int _stepperFeedbackDirection;
        private readonly object _stepperFeedbackLock = new object();
        private CTimer _stepperHoldOffTimer;
        private CTimer _stepperDisplayTimer;
        private double _emulatedPosition;
        private double _lastRealPosition;
        private double _measuredStepPosition;
        private int _emulationTicksSinceLastReal;
        private double _velocityPerSecond;

        private NamedComponentControl _gainControl;
        private NamedComponentControl _muteControl;
        private NamedComponentControl _stepperIncreaseControl;
        private NamedComponentControl _stepperDecreaseControl;
        private NamedComponentControl _stepperHoldOffControl;
        private NamedComponentControl _stepperTimeControl;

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

        public NamedComponentControl StepperIncreaseControl
        {
            get { return _stepperIncreaseControl; }
            private set
            {
                if (_stepperIncreaseControl == value)
                    return;

                _stepperIncreaseControl = value;
            }
        }

        public NamedComponentControl StepperDecreaseControl
        {
            get { return _stepperDecreaseControl; }
            private set
            {
                if (_stepperDecreaseControl == value)
                    return;

                _stepperDecreaseControl = value;
            }
        }

        public NamedComponentControl StepperHoldOffControl
        {
            get { return _stepperHoldOffControl; }
            private set
            {
                if (_stepperHoldOffControl == value)
                    return;

                UnsubscribeStepperTimingControl(_stepperHoldOffControl);
                _stepperHoldOffControl = value;
                SubscribeStepperTimingControl(_stepperHoldOffControl);
            }
        }

        public NamedComponentControl StepperTimeControl
        {
            get { return _stepperTimeControl; }
            private set
            {
                if (_stepperTimeControl == value)
                    return;

                UnsubscribeStepperTimingControl(_stepperTimeControl);
                _stepperTimeControl = value;
                SubscribeStepperTimingControl(_stepperTimeControl);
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
                StopStepperFeedback();
                GainControl = null;
                MuteControl = null;
                StepperIncreaseControl = null;
                StepperDecreaseControl = null;
                StepperHoldOffControl = null;
                StepperTimeControl = null;
                return;
            }

            GainControl = component.LazyLoadComponentControl(ControlNameUtils.GetGainControlName());
            MuteControl = component.LazyLoadComponentControl(ControlNameUtils.GetMuteControlName());
            StepperIncreaseControl = component.LazyLoadComponentControl(ControlNameUtils.GetStepperIncreaseControlName());
            StepperDecreaseControl = component.LazyLoadComponentControl(ControlNameUtils.GetStepperDecreaseControlName());
            StepperHoldOffControl = component.LazyLoadComponentControl(ControlNameUtils.GetStepperHoldOffControlName());
            StepperTimeControl = component.LazyLoadComponentControl(ControlNameUtils.GetStepperTimeControlName());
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

            gainControl.OnStateChanged -= GainControlOnStateChanged;
        }

        private void GainControlOnStateChanged(object sender, QsysInternalEventsArgs args)
        {
            if (args.Type == "position" || args.Type == "change")
            {
                var realPosition = args.Position;

                lock (_stepperFeedbackLock)
                {
                    if (_stepperFeedbackDirection != 0)
                    {
                        var delta = Math.Abs(realPosition - _lastRealPosition);
                        if (_emulationTicksSinceLastReal > 0 && delta > 0d)
                        {
                            var elapsedSeconds = _emulationTicksSinceLastReal * (DisplayIntervalMs / 1000.0d);
                            if (elapsedSeconds > 0d)
                                _velocityPerSecond = delta / elapsedSeconds;
                        }

                        _emulatedPosition = realPosition;
                        _emulationTicksSinceLastReal = 0;
                    }

                    _lastRealPosition = realPosition;
                    _currentLvl = SimplUtils.ScaleToUshort(realPosition);
                }

                var callback = newVolumeChange;
                if (callback != null)
                    callback(ComponentName, (ushort)_currentLvl);

                var percentCallback = newVolumePercentChange;
                if (percentCallback != null)
                    percentCallback(ComponentName, SimplUtils.ScaleToPercent(realPosition));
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

        #region Stepper Timing Callbacks

        private void SubscribeStepperTimingControl(NamedComponentControl control)
        {
            if (control == null)
                return;

            control.OnStateChanged += StepperTimingControlOnStateChanged;
        }

        private void UnsubscribeStepperTimingControl(NamedComponentControl control)
        {
            if (control == null)
                return;

            control.OnStateChanged -= StepperTimingControlOnStateChanged;
        }

        private void StepperTimingControlOnStateChanged(object sender, QsysInternalEventsArgs args)
        {
            if (args.Type != "value" && args.Type != "change")
                return;

            if (args.Name == ControlNameUtils.GetStepperHoldOffControlName())
                _currentStepperHoldOffSeconds = Math.Max(args.Value, 0d);
            else if (args.Name == ControlNameUtils.GetStepperTimeControlName())
                _currentStepperTimeSeconds = Math.Max(args.Value, 0d);
        }

        private void EnsureStepperFeedbackTimers()
        {
            if (_stepperHoldOffTimer == null)
                _stepperHoldOffTimer = new CTimer(StepperHoldOffElapsed, Timeout.Infinite);

            if (_stepperDisplayTimer == null)
                _stepperDisplayTimer = new CTimer(StepperDisplayElapsed, Timeout.Infinite);
        }

        private const int DisplayIntervalMs = 20;

        private double GetStepperTimeSeconds()
        {
            return _currentStepperTimeSeconds > 0d ? _currentStepperTimeSeconds : 0.1d;
        }

        private int GetStepperHoldOffMs()
        {
            return Math.Max((int)Math.Round((_currentStepperHoldOffSeconds >= 0d ? _currentStepperHoldOffSeconds : 0.3d) * 1000d), 0);
        }

        private void StartStepperFeedback(int direction)
        {
            lock (_stepperFeedbackLock)
            {
                EnsureStepperFeedbackTimers();
                StopStepperFeedbackInternal();
                _stepperFeedbackDirection = direction;
                _emulatedPosition = _lastRealPosition;
                _emulationTicksSinceLastReal = 0;

                if (_measuredStepPosition <= 0d)
                    _measuredStepPosition = 1.0d / 120.0d;

                _velocityPerSecond = _measuredStepPosition / GetStepperTimeSeconds();

                var holdOffMs = GetStepperHoldOffMs();
                if (holdOffMs > 0)
                    _stepperHoldOffTimer.Reset(holdOffMs);
                else
                    _stepperDisplayTimer.Reset(DisplayIntervalMs);
            }
        }

        private void StopStepperFeedback()
        {
            lock (_stepperFeedbackLock)
            {
                StopStepperFeedbackInternal();
            }
        }

        private void StopStepperFeedbackInternal()
        {
            _stepperFeedbackDirection = 0;

            if (_stepperHoldOffTimer != null)
                _stepperHoldOffTimer.Stop();

            if (_stepperDisplayTimer != null)
                _stepperDisplayTimer.Stop();
        }

        private void StepperHoldOffElapsed(object state)
        {
            lock (_stepperFeedbackLock)
            {
                if (_stepperFeedbackDirection == 0 || _stepperDisplayTimer == null)
                    return;

                _stepperDisplayTimer.Reset(DisplayIntervalMs);
            }
        }

        private void StepperDisplayElapsed(object state)
        {
            lock (_stepperFeedbackLock)
            {
                if (_stepperFeedbackDirection == 0 || _stepperDisplayTimer == null)
                    return;

                var delta = _velocityPerSecond * (DisplayIntervalMs / 1000.0d);

                if (_stepperFeedbackDirection == 1)
                    _emulatedPosition = Math.Min(1.0d, _emulatedPosition + delta);
                else if (_stepperFeedbackDirection == 2)
                    _emulatedPosition = Math.Max(0.0d, _emulatedPosition - delta);

                _emulationTicksSinceLastReal++;
                _currentLvl = SimplUtils.ScaleToUshort(Math.Min(1.0d, Math.Max(0.0d, _emulatedPosition)));

                var callback = newVolumeChange;
                if (callback != null)
                    callback(ComponentName, (ushort)_currentLvl);

                var percentCallback = newVolumePercentChange;
                if (percentCallback != null)
                    percentCallback(ComponentName, SimplUtils.ScaleToPercent(Math.Min(1.0d, Math.Max(0.0d, _emulatedPosition))));

                _stepperDisplayTimer.Reset(DisplayIntervalMs);
            }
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

            muteControl.OnStateChanged -= MuteControlOnStateChanged;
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

        /// <summary>
        /// Sets the current volume value in percent (0-100).
        /// </summary>
        /// <param name="value">Percent value to set the fader to.</param>
        public void VolumePercent(ushort value)
        {
            if (GainControl != null)
                GainControl.SendChangePosition(SimplUtils.PercentToDouble(value));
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

        public void StepperIncrease(bool value)
        {
            if (value)
                StartStepperFeedback(1);
            else
                StopStepperFeedback();

            if (StepperIncreaseControl != null)
                StepperIncreaseControl.SendChangeBoolValue(value);
        }

        public void StepperIncrease(ushort value)
        {
            StepperIncrease(value.BoolFromSplus());
        }

        public void StepperDecrease(bool value)
        {
            if (value)
                StartStepperFeedback(2);
            else
                StopStepperFeedback();

            if (StepperDecreaseControl != null)
                StepperDecreaseControl.SendChangeBoolValue(value);
        }

        public void StepperDecrease(ushort value)
        {
            StepperDecrease(value.BoolFromSplus());
        }

        public void StepperHoldOff(double value)
        {
            if (StepperHoldOffControl != null)
                StepperHoldOffControl.SendChangeDoubleValue(value);
        }

        public void StepperHoldOff(short value)
        {
            StepperHoldOff((double)value);
        }

        public void StepperTime(double value)
        {
            if (StepperTimeControl != null)
                StepperTimeControl.SendChangeDoubleValue(value);
        }

        public void StepperTime(short value)
        {
            StepperTime((double)value);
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
                StopStepperFeedback();

                if (_stepperHoldOffTimer != null)
                {
                    _stepperHoldOffTimer.Dispose();
                    _stepperHoldOffTimer = null;
                }

                if (_stepperDisplayTimer != null)
                {
                    _stepperDisplayTimer.Dispose();
                    _stepperDisplayTimer = null;
                }

                GainControl = null;
                MuteControl = null;
                StepperIncreaseControl = null;
                StepperDecreaseControl = null;
                StepperHoldOffControl = null;
                StepperTimeControl = null;
            }
        }
    }
}