namespace QscQsys;
        // class declarations
         class StringExtensionMethods;
         class XSig;
         class EnumerableExtensionMethods;
         class GetComponents;
         class ComponentResults;
         class ComponentProperties;
         class CreateChangeGroup;
         class CreateChangeGroupParams;
         class AddComponentToChangeGroup;
         class AddControlToChangeGroup;
         class AddControlToChangeGroupParams;
         class AddComponentToChangeGroupParams;
         class Component;
         class Control;
         class ControlName;
         class Heartbeat;
         class HeartbeatParams;
         class ChangeResult;
         class ComponentChange;
         class ControlIntegerChange;
         class ControlStringChange;
         class ComponentChangeParams;
         class ControlIntegerParams;
         class ControlStringParams;
         class ComponentSetValue;
         class SetCrossPointMute;
         class SetCrossPointMuteParams;
         class ComponentChangeString;
         class ComponentChangeParamsString;
         class ComponentSetValueString;
         class ListBoxChoice;
         class Logon;
         class LogonParams;
         class CustomResponseId;
         class QsysCoreManager;
         class QsysMatrixMixerApi;
         class QsysCore;
         class QsysStateData;
         class QsysInternalEventsArgs;
         class DataBoolEventArgs;
         class CoreEventArgs;
         class ComponentControlEventArgs;
         class ComponentControlSubscribeEventArgs;
           class NamedComponentControl;
    static class StringExtensionMethods 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
    };

    static class XSig 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
    };

    static class EnumerableExtensionMethods 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
    };

     class GetComponents 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
    };

     class ComponentResults 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        STRING Name[];
        STRING Type[];
    };

     class ComponentProperties 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        STRING Name[];
        STRING Value[];
    };

     class CreateChangeGroup 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
    };

     class CreateChangeGroupParams 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
    };

     class AddComponentToChangeGroup 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        STRING method[];
        AddComponentToChangeGroupParams ComponentParams;
    };

     class AddControlToChangeGroup 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        STRING method[];
        AddControlToChangeGroupParams ControlParams;
    };

     class AddControlToChangeGroupParams 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
    };

     class AddComponentToChangeGroupParams 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        Component Component;
    };

     class ControlName 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        STRING Name[];
    };

     class Heartbeat 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        static STRING jsonrpc[];
        static STRING method[];

        // class properties
    };

     class HeartbeatParams 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
    };

     class ChangeResult 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        STRING Component[];
        STRING Name[];
        STRING String[];
    };

     class ComponentChange 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        STRING ID[];

        // class properties
        ComponentChangeParams Params;
    };

     class ControlIntegerChange 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        STRING ID[];

        // class properties
        ControlIntegerParams Params;
    };

     class ControlStringChange 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        STRING ID[];

        // class properties
        ControlStringParams Params;
    };

     class ComponentChangeParams 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        STRING Name[];
    };

     class ControlIntegerParams 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        STRING Name[];
    };

     class ControlStringParams 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        STRING Name[];
        STRING Value[];
    };

     class ComponentSetValue 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        STRING Name[];
    };

     class SetCrossPointMute 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        STRING ID[];

        // class properties
        SetCrossPointMuteParams Params;
    };

     class SetCrossPointMuteParams 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        STRING Name[];
        STRING Inputs[];
        STRING Outputs[];
    };

     class ComponentChangeString 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        STRING ID[];

        // class properties
        ComponentChangeParamsString Params;
    };

     class ComponentChangeParamsString 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        STRING Name[];
    };

     class ComponentSetValueString 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        STRING Name[];
        STRING Value[];
    };

     class ListBoxChoice 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        STRING Text[];
        STRING Color[];
        STRING Icon[];
    };

     class Logon 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        LogonParams Params;
    };

     class LogonParams 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        STRING User[];
        STRING Password[];
    };

     class CustomResponseId 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        STRING App[];
        STRING Caller[];
        STRING ValueType[];
        STRING Method[];
        STRING StringValue[];
    };

    static class QsysCoreManager 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
    };

     class QsysMatrixMixerApi 
    {
        // class delegates

        // class events

        // class functions
        FUNCTION Initialize ( STRING coreId , STRING name );
        FUNCTION SetCrossPointMute ( STRING inputs , STRING outputs , INTEGER value );
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        STRING CoreId[];
        QsysCore Core;
        STRING ComponentName[];
    };

     class QsysCore 
    {
        // class delegates
        delegate FUNCTION IsLoggedIn ( SIMPLSHARPSTRING id , INTEGER value );
        delegate FUNCTION IsRegistered ( SIMPLSHARPSTRING id , INTEGER value );
        delegate FUNCTION PrimaryIsConnectedStatus ( SIMPLSHARPSTRING id , INTEGER value );
        delegate FUNCTION BackupIsConnectedStatus ( SIMPLSHARPSTRING id , INTEGER value );
        delegate FUNCTION CoreStatus ( SIMPLSHARPSTRING id , SIMPLSHARPSTRING designName , INTEGER isRedundant , INTEGER isEmulator );
        delegate FUNCTION PrimaryIsActive ( );
        delegate FUNCTION BackupIsActive ( );
        delegate FUNCTION SendingCommand ( SIMPLSHARPSTRING id , SIMPLSHARPSTRING command );

        // class events

        // class functions
        FUNCTION Debug ( INTEGER value );
        FUNCTION Initialize ( STRING id , STRING primaryHost , STRING backupHost , INTEGER port , STRING username , STRING password , INTEGER useExternalConnection );
        FUNCTION NewExternalResponse ( STRING response );
        FUNCTION Dispose ();
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        DelegateProperty IsLoggedIn OnIsLoggedIn;
        DelegateProperty IsRegistered OnIsRegistered;
        DelegateProperty PrimaryIsConnectedStatus OnPrimaryIsConnected;
        DelegateProperty BackupIsConnectedStatus OnBackupIsConnected;
        DelegateProperty CoreStatus OnNewCoreStatus;
        DelegateProperty PrimaryIsActive OnPrimaryIsActive;
        DelegateProperty BackupIsActive OnBackupIsActive;
        DelegateProperty SendingCommand OnSendingCommand;
        INTEGER IsDebugMode;
        INTEGER MaxLogonAttemps;
        STRING DesignName[];
        STRING CoreId[];
        INTEGER Port;
        STRING PrimaryHost[];
        STRING BackupHost[];
        STRING Username[];
        STRING Password[];
    };

namespace QscQsys.Utils;
        // class declarations
         class ControlNameUtils;
         class SimplUtils;
           class PtzTypes;
    static class ControlNameUtils 
    {
        // class delegates

        // class events

        // class functions
        static STRING_FUNCTION GetMatrixCrosspointMuteName ( SIGNED_LONG_INTEGER input , SIGNED_LONG_INTEGER output );
        static STRING_FUNCTION GetMatrixCrosspointGainName ( SIGNED_LONG_INTEGER input , SIGNED_LONG_INTEGER output );
        static STRING_FUNCTION GetMatrixInputMuteName ( SIGNED_LONG_INTEGER input );
        static STRING_FUNCTION GetMatrixInputGainName ( SIGNED_LONG_INTEGER input );
        static STRING_FUNCTION GetMatrixOutputMuteName ( SIGNED_LONG_INTEGER output );
        static STRING_FUNCTION GetMatrixOutputGainName ( SIGNED_LONG_INTEGER output );
        static STRING_FUNCTION GetMeterName ( SIGNED_LONG_INTEGER index );
        static STRING_FUNCTION GetRouterSelectName ( SIGNED_LONG_INTEGER output );
        static STRING_FUNCTION GetRouterMuteName ( SIGNED_LONG_INTEGER output );
        static STRING_FUNCTION GetSignalPresenceMeterName ( SIGNED_LONG_INTEGER index , SIGNED_LONG_INTEGER totalCount );
        static STRING_FUNCTION GetSnapshotLoadControlName ( SIGNED_LONG_INTEGER index );
        static STRING_FUNCTION GetSnapshotSaveControlName ( SIGNED_LONG_INTEGER index );
        static STRING_FUNCTION GetRoomCombinerWallOpenName ( SIGNED_LONG_INTEGER index );
        static STRING_FUNCTION GetRoomCombinerOutputCombinedName ( SIGNED_LONG_INTEGER index );
        static STRING_FUNCTION GetMuteControlName ();
        static STRING_FUNCTION GetGainControlName ();
        static STRING_FUNCTION GetThresholdControlName ();
        static STRING_FUNCTION GetHoldTimeControlName ();
        static STRING_FUNCTION GetInfiniteHoldControlName ();
        static STRING_FUNCTION GetControlNameForPtzType ( PtzTypes type );
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
    };

    static class SimplUtils 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
    };

namespace QscQsys.NamedControls;
        // class declarations
         class QsysNamedControl;
           class NamedControl;
     class QsysNamedControl 
    {
        // class delegates
        delegate FUNCTION NamedControlUIntChange ( SIMPLSHARPSTRING cName , INTEGER uIntData );
        delegate FUNCTION NamedControlIntChange ( SIMPLSHARPSTRING cName , SIGNED_INTEGER intData );
        delegate FUNCTION NamedControlStringChange ( SIMPLSHARPSTRING cNmae , SIMPLSHARPSTRING stringData );
        delegate FUNCTION NamdControlListChange ( SIMPLSHARPSTRING cName , INTEGER itemsCount , SIMPLSHARPSTRING xsig );
        delegate FUNCTION NamedControlListSelectedItem ( INTEGER index , SIMPLSHARPSTRING name );

        // class events

        // class functions
        FUNCTION Initialize ( STRING coreId , STRING name , INTEGER type );
        FUNCTION SetUnsignedInteger ( INTEGER value , INTEGER scaled );
        FUNCTION SetSignedInteger ( SIGNED_LONG_INTEGER value , INTEGER scaled );
        FUNCTION SetBoolean ( INTEGER value );
        FUNCTION SetString ( STRING value );
        FUNCTION SelectListItem ( SIGNED_LONG_INTEGER index );
        FUNCTION Dispose ();
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        DelegateProperty NamedControlUIntChange newNamedControlUIntChange;
        DelegateProperty NamedControlIntChange newNamedControlIntChange;
        DelegateProperty NamedControlStringChange newNamedControlStringChange;
        DelegateProperty NamdControlListChange newNamedControlListChange;
        DelegateProperty NamedControlListSelectedItem newNameControlListSelectedItemChange;
        STRING ControlName[];
        NamedControl Control;
    };

namespace QscQsys.NamedComponents;
        // class declarations
         class QsysMatrixMixerOutputFader;
         class QsysMatrixMixerInputFader;
         class QsysMediacastRouter;
         class QsysCamera;
         class AbstractQsysComponent;
         class QsysMatrixMixerCrosspoint;
         class QsysMatrixMixerOutputAllCrosspoints;
         class QsysMeter;
         class QsysNv32hDecoder;
         class QsysPotsController;
         class QsysFader;
         class QsysRoomCombiner;
         class QsysRouter;
         class QsysSignalPresence;
         class QsysSnapshot;
         class QsysSoftphoneController;
         class PtzTypes;
           class NamedComponent;
     class QsysMatrixMixerOutputFader 
    {
        // class delegates
        delegate FUNCTION MuteChange ( SIMPLSHARPSTRING cName , INTEGER value );
        delegate FUNCTION VolumeChange ( SIMPLSHARPSTRING cName , INTEGER value );

        // class events

        // class functions
        FUNCTION Initialize ( STRING coreId , STRING componentName , INTEGER output );
        FUNCTION SetMute ( INTEGER value );
        FUNCTION SetGain ( INTEGER value );
        FUNCTION Dispose ();
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        DelegateProperty MuteChange newMuteChange;
        DelegateProperty VolumeChange newVolumeChange;
        NamedComponentControl MuteControl;
        NamedComponentControl GainControl;
        STRING ComponentName[];
        STRING CoreId[];
        NamedComponent Component;
    };

     class QsysMatrixMixerInputFader 
    {
        // class delegates
        delegate FUNCTION MuteChange ( SIMPLSHARPSTRING cName , INTEGER value );
        delegate FUNCTION VolumeChange ( SIMPLSHARPSTRING cName , INTEGER value );

        // class events

        // class functions
        FUNCTION Initialize ( STRING coreId , STRING componentName , INTEGER input );
        FUNCTION SetMute ( INTEGER value );
        FUNCTION SetGain ( INTEGER value );
        FUNCTION Dispose ();
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        DelegateProperty MuteChange newMuteChange;
        DelegateProperty VolumeChange newVolumeChange;
        NamedComponentControl MuteControl;
        NamedComponentControl GainControl;
        STRING ComponentName[];
        STRING CoreId[];
        NamedComponent Component;
    };

     class QsysMediacastRouter 
    {
        // class delegates
        delegate FUNCTION RouterInputChangeDelegate ( SIMPLSHARPSTRING cName , INTEGER input );

        // class events

        // class functions
        FUNCTION Initialize ( STRING coreId , STRING componentName , SIGNED_LONG_INTEGER output );
        FUNCTION InputSelect ( SIGNED_LONG_INTEGER input );
        FUNCTION Dispose ();
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        DelegateProperty RouterInputChangeDelegate RouterInputChange;
        SIGNED_LONG_INTEGER CurrentSelectedInput;
        SIGNED_LONG_INTEGER Output;
        NamedComponentControl InputControl;
        STRING ComponentName[];
        STRING CoreId[];
        NamedComponent Component;
    };

     class QsysCamera 
    {
        // class delegates
        delegate FUNCTION PrivacyChange ( SIMPLSHARPSTRING componentName , INTEGER privacyValue );
        delegate FUNCTION BrightnessChange ( SIMPLSHARPSTRING componentName , INTEGER brightnessValue );
        delegate FUNCTION SaturationChange ( SIMPLSHARPSTRING componentName , INTEGER saturationValue );
        delegate FUNCTION SharpnessChange ( SIMPLSHARPSTRING componentName , INTEGER sharpnessValue );
        delegate FUNCTION ContrastChange ( SIMPLSHARPSTRING componentName , INTEGER contrastValue );
        delegate FUNCTION ExposureModeChange ( SIMPLSHARPSTRING componentName , SIMPLSHARPSTRING mode );
        delegate FUNCTION IrisChange ( SIMPLSHARPSTRING componentName , SIMPLSHARPSTRING irisValue );
        delegate FUNCTION ShutterChange ( SIMPLSHARPSTRING componentName , SIMPLSHARPSTRING apertureValue );
        delegate FUNCTION GainChange ( SIMPLSHARPSTRING componentName , INTEGER gainValue );
        delegate FUNCTION AutoWhiteBalanceSensitivityChange ( SIMPLSHARPSTRING componentName , SIMPLSHARPSTRING awbSens );
        delegate FUNCTION AutoWhiteBalanceModeChange ( SIMPLSHARPSTRING componentName , SIMPLSHARPSTRING awbMode );
        delegate FUNCTION WhiteBalanceHueChange ( SIMPLSHARPSTRING componentName , INTEGER hueValue );
        delegate FUNCTION WhiteBalanceRedGainChange ( SIMPLSHARPSTRING componentName , INTEGER redGainValue );
        delegate FUNCTION WhiteBalanceBlueGainChange ( SIMPLSHARPSTRING componentName , INTEGER blueGainValue );
        delegate FUNCTION AutoFocusChange ( SIMPLSHARPSTRING componentName , INTEGER value );
        delegate FUNCTION AutoFrameChange ( SIMPLSHARPSTRING componentName , INTEGER autoFrameEnableValue );

        // class events

        // class functions
        FUNCTION StopPanLeftTiltUp ();
        FUNCTION PanLeftTiltDown ();
        FUNCTION StopPanLeftTiltDown ();
        FUNCTION PanRightTiltUp ();
        FUNCTION StopPanRightTiltUp ();
        FUNCTION PanRightTiltDown ();
        FUNCTION StopPanRightTiltDown ();
        FUNCTION ZoomIn ();
        FUNCTION StopZoomIn ();
        FUNCTION ZoomOut ();
        FUNCTION StopZoomOut ();
        FUNCTION Initialize ( STRING coreId , STRING componentName );
        FUNCTION StartPTZ ( PtzTypes type );
        FUNCTION StopPTZ ( PtzTypes type );
        FUNCTION AutoFocus ();
        FUNCTION FocusNear ();
        FUNCTION FocusNearStop ();
        FUNCTION FocusFar ();
        FUNCTION FocusFarStop ();
        FUNCTION RecallHome ();
        FUNCTION SaveHome ();
        FUNCTION PrivacyToggle ( INTEGER value );
        FUNCTION Brightness ( INTEGER value );
        FUNCTION Saturation ( INTEGER value );
        FUNCTION Sharpness ( INTEGER value );
        FUNCTION Contrast ( INTEGER value );
        FUNCTION ExposureMode ( STRING value );
        FUNCTION Iris ( STRING value );
        FUNCTION Shutter ( STRING value );
        FUNCTION Gain ( INTEGER value );
        FUNCTION AutoWhiteBalanceMode ( STRING value );
        FUNCTION AutoWhiteBalanceSensitivity ( STRING value );
        FUNCTION Hue ( INTEGER value );
        FUNCTION RedGain ( INTEGER value );
        FUNCTION BlueGain ( INTEGER value );
        FUNCTION AutoFrameToggle ( INTEGER value );
        FUNCTION TiltUp ();
        FUNCTION StopTiltUp ();
        FUNCTION TiltDown ();
        FUNCTION StopTiltDown ();
        FUNCTION PanLeft ();
        FUNCTION StopPanLeft ();
        FUNCTION PanRight ();
        FUNCTION StopPanRight ();
        FUNCTION PanLeftTiltUp ();
        FUNCTION Dispose ();
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        DelegateProperty PrivacyChange onPrivacyChange;
        DelegateProperty BrightnessChange onBrightnessChange;
        DelegateProperty SaturationChange onSaturationChange;
        DelegateProperty SharpnessChange onSharpnessChange;
        DelegateProperty ContrastChange onContrastChange;
        DelegateProperty ExposureModeChange onExposureModeChange;
        DelegateProperty IrisChange onIrisChange;
        DelegateProperty ShutterChange onShutterChange;
        DelegateProperty GainChange onGainChange;
        DelegateProperty AutoWhiteBalanceSensitivityChange onAutoWhiteBalanceSensitivityChange;
        DelegateProperty AutoWhiteBalanceModeChange onAutoWhiteBalanceModeChange;
        DelegateProperty WhiteBalanceHueChange onWhiteBalanceHueChange;
        DelegateProperty WhiteBalanceRedGainChange onWhiteBalanceRedGainChange;
        DelegateProperty WhiteBalanceBlueGainChange onWhiteBalanceBlueGainChange;
        DelegateProperty AutoFocusChange onAutoFocusChange;
        DelegateProperty AutoFrameChange onAutoFrameChange;
        INTEGER BrightnessValue;
        INTEGER SaturationValue;
        INTEGER SharpnessValue;
        INTEGER ContrastValue;
        STRING ExposureModeValue[];
        STRING IrisValue[];
        STRING ShutterValue[];
        INTEGER GainValue;
        STRING AutoWhiteBalanceSensitivityValue[];
        STRING AutoWhiteBalanceModeValue[];
        INTEGER HueValue;
        INTEGER RedGainValue;
        INTEGER BlueGainValue;
        INTEGER AutoFocusValue;
        STRING ComponentName[];
        STRING CoreId[];
        NamedComponent Component;
    };

     class AbstractQsysComponent 
    {
        // class delegates

        // class events

        // class functions
        FUNCTION Dispose ();
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        STRING ComponentName[];
        STRING CoreId[];
        NamedComponent Component;
    };

     class QsysMatrixMixerCrosspoint 
    {
        // class delegates
        delegate FUNCTION CrossPointMuteChange ( SIMPLSHARPSTRING cName , INTEGER value );
        delegate FUNCTION CrossPointGainChange ( SIMPLSHARPSTRING cName , INTEGER value );

        // class events

        // class functions
        FUNCTION Initialize ( STRING coreId , STRING componentName , INTEGER input , INTEGER output );
        FUNCTION SetCrossPointMute ( INTEGER value );
        FUNCTION SetCrossPointGain ( INTEGER value );
        FUNCTION Dispose ();
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        DelegateProperty CrossPointMuteChange newCrossPointMuteChange;
        DelegateProperty CrossPointGainChange newCrossPointGainChange;
        NamedComponentControl MuteControl;
        NamedComponentControl GainControl;
        STRING ComponentName[];
        STRING CoreId[];
        NamedComponent Component;
    };

     class QsysMatrixMixerOutputAllCrosspoints 
    {
        // class delegates
        delegate FUNCTION CrossPointMuteChange ( SIMPLSHARPSTRING cName , INTEGER input , INTEGER value );

        // class events

        // class functions
        FUNCTION Initialize ( STRING coreId , STRING componentName , INTEGER inputCount , INTEGER output );
        FUNCTION SetCrossPointMute ( INTEGER input , INTEGER value );
        FUNCTION Dispose ();
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        DelegateProperty CrossPointMuteChange newCrossPointMuteChange;
        STRING ComponentName[];
        STRING CoreId[];
        NamedComponent Component;
    };

     class QsysMeter 
    {
        // class delegates
        delegate FUNCTION MeterChange ( SIMPLSHARPSTRING cName , INTEGER meterValue );

        // class events

        // class functions
        FUNCTION Initialize ( STRING coreId , STRING componentName , SIGNED_LONG_INTEGER meterIndex );
        FUNCTION Dispose ();
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        DelegateProperty MeterChange onMeterChange;
        NamedComponentControl Meter;
        STRING ComponentName[];
        STRING CoreId[];
        NamedComponent Component;
    };

     class QsysNv32hDecoder 
    {
        // class delegates
        delegate FUNCTION Nv32hDecoderInputChange ( SIMPLSHARPSTRING cName , INTEGER input );

        // class events

        // class functions
        FUNCTION Initialize ( STRING coreId , STRING componentName );
        FUNCTION ChangeInput ( SIGNED_LONG_INTEGER source );
        FUNCTION Dispose ();
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        DelegateProperty Nv32hDecoderInputChange newNv32hDecoderInputChange;
        NamedComponentControl InputControl;
        SIGNED_LONG_INTEGER CurrentSource;
        STRING ComponentName[];
        STRING CoreId[];
        NamedComponent Component;
    };

     class QsysPotsController 
    {
        // class delegates
        delegate FUNCTION OffHookEvent ( SIMPLSHARPSTRING cName , INTEGER value );
        delegate FUNCTION RingingEvent ( SIMPLSHARPSTRING cName , INTEGER value );
        delegate FUNCTION DialingEvent ( SIMPLSHARPSTRING cName , INTEGER value );
        delegate FUNCTION IncomingCallEvent ( SIMPLSHARPSTRING cName , INTEGER value );
        delegate FUNCTION AutoAnswerEvent ( SIMPLSHARPSTRING cName , INTEGER value );
        delegate FUNCTION DndEvent ( SIMPLSHARPSTRING cName , INTEGER value );
        delegate FUNCTION DialStringEvent ( SIMPLSHARPSTRING cName , SIMPLSHARPSTRING dialString );
        delegate FUNCTION CurrentlyCallingEvent ( SIMPLSHARPSTRING cName , SIMPLSHARPSTRING currentlyCalling );
        delegate FUNCTION CurrentCallStatus ( SIMPLSHARPSTRING cName , SIMPLSHARPSTRING callStatus );
        delegate FUNCTION RecentCallsEvent ( SIMPLSHARPSTRING cName , SIMPLSHARPSTRING item1 , SIMPLSHARPSTRING item2 , SIMPLSHARPSTRING item3 , SIMPLSHARPSTRING item4 , SIMPLSHARPSTRING item5 );
        delegate FUNCTION RecentCallListEvent ( SIMPLSHARPSTRING cName , SIMPLSHARPSTRING xsig );

        // class events

        // class functions
        FUNCTION Initialize ( STRING coreId , STRING componentName );
        FUNCTION NumPad ( STRING number );
        FUNCTION NumString ( STRING number );
        FUNCTION NumPadDelete ();
        FUNCTION NumPadClear ();
        FUNCTION Dial ();
        FUNCTION Connect ();
        FUNCTION Disconnect ();
        FUNCTION Redial ();
        FUNCTION AutoAnswerToggle ();
        FUNCTION DndToggle ();
        FUNCTION SelectRecentCall ( SIGNED_LONG_INTEGER index );
        FUNCTION Dispose ();
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        DelegateProperty OffHookEvent onOffHookEvent;
        DelegateProperty RingingEvent onRingingEvent;
        DelegateProperty DialingEvent onDialingEvent;
        DelegateProperty IncomingCallEvent onIncomingCallEvent;
        DelegateProperty AutoAnswerEvent onAutoAnswerEvent;
        DelegateProperty DndEvent onDndEvent;
        DelegateProperty DialStringEvent onDialStringEvent;
        DelegateProperty CurrentlyCallingEvent onCurrentlyCallingEvent;
        DelegateProperty CurrentCallStatus onCurrentCallStatusChange;
        DelegateProperty RecentCallsEvent onRecentCallsEvent;
        DelegateProperty RecentCallListEvent onRecentCallListEvent;
        STRING DialString[];
        STRING CurrentlyCalling[];
        STRING LastNumberCalled[];
        STRING CallStatus[];
        STRING ComponentName[];
        STRING CoreId[];
        NamedComponent Component;
    };

     class QsysFader 
    {
        // class delegates
        delegate FUNCTION VolumeChange ( SIMPLSHARPSTRING cName , INTEGER value );
        delegate FUNCTION MuteChange ( SIMPLSHARPSTRING cName , INTEGER value );
        delegate FUNCTION GainStringChange ( SIMPLSHARPSTRING cName , SIMPLSHARPSTRING value );
        delegate FUNCTION FormattedGainStringChange ( SIMPLSHARPSTRING cName , SIMPLSHARPSTRING value );

        // class events

        // class functions
        FUNCTION Initialize ( STRING coreId , STRING componentName );
        FUNCTION SetGainStringRoundingMode ( INTEGER value );
        FUNCTION Volume ( INTEGER value );
        FUNCTION Decibels ( SIGNED_INTEGER value );
        FUNCTION Mute ( INTEGER value );
        FUNCTION Dispose ();
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        static INTEGER GainStringRoundingRaw;
        static INTEGER GainStringRoundingWhole;
        static INTEGER GainStringRoundingHalf;

        // class properties
        DelegateProperty VolumeChange newVolumeChange;
        DelegateProperty MuteChange newMuteChange;
        DelegateProperty GainStringChange newGainStringChange;
        DelegateProperty FormattedGainStringChange newFormattedGainStringChange;
        NamedComponentControl GainControl;
        NamedComponentControl MuteControl;
        SIGNED_LONG_INTEGER VolumeValue;
        STRING GainValue[];
        STRING FormattedGainValue[];
        STRING ComponentName[];
        STRING CoreId[];
        NamedComponent Component;
    };

     class QsysRoomCombiner 
    {
        // class delegates
        delegate FUNCTION WallStateChange ( SIMPLSHARPSTRING cName , INTEGER wall , INTEGER value );
        delegate FUNCTION RoomCombinedChange ( SIMPLSHARPSTRING cName , INTEGER room , INTEGER value );

        // class events

        // class functions
        FUNCTION Initialize ( STRING coreId , STRING componentName , SIGNED_LONG_INTEGER rooms , SIGNED_LONG_INTEGER walls );
        FUNCTION SetWall ( INTEGER wall , INTEGER value );
        FUNCTION Dispose ();
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        DelegateProperty WallStateChange onWallStateChange;
        DelegateProperty RoomCombinedChange onRoomCombinedChange;
        SIGNED_LONG_INTEGER WallCount;
        SIGNED_LONG_INTEGER RoomCount;
        STRING ComponentName[];
        STRING CoreId[];
        NamedComponent Component;
    };

     class QsysRouter 
    {
        // class delegates
        delegate FUNCTION RouterInputChange ( SIMPLSHARPSTRING cName , INTEGER input );
        delegate FUNCTION MuteChange ( SIMPLSHARPSTRING cName , INTEGER value );

        // class events

        // class functions
        FUNCTION Initialize ( STRING coreId , STRING componentName , SIGNED_LONG_INTEGER output );
        FUNCTION InputSelect ( SIGNED_LONG_INTEGER input );
        FUNCTION OutputMute ( INTEGER value );
        FUNCTION Dispose ();
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        DelegateProperty RouterInputChange newRouterInputChange;
        DelegateProperty MuteChange newOutputMuteChange;
        SIGNED_LONG_INTEGER CurrentSelectedInput;
        SIGNED_LONG_INTEGER Output;
        INTEGER CurrentMuteSPlus;
        NamedComponentControl InputControl;
        NamedComponentControl MuteControl;
        STRING ComponentName[];
        STRING CoreId[];
        NamedComponent Component;
    };

     class QsysSignalPresence 
    {
        // class delegates
        delegate FUNCTION SignalPresenceChange ( SIMPLSHARPSTRING cName , INTEGER index , INTEGER value );
        delegate FUNCTION PeakThresholdChange ( SIMPLSHARPSTRING cName , SIMPLSHARPSTRING value );
        delegate FUNCTION HoldTimeChange ( SIMPLSHARPSTRING cName , SIMPLSHARPSTRING value );
        delegate FUNCTION InfiniteHoldChange ( SIMPLSHARPSTRING cName , INTEGER value );

        // class events

        // class functions
        FUNCTION Initialize ( STRING coreId , STRING componentName , INTEGER count );
        FUNCTION ThresholdIncrement ();
        FUNCTION ThresholdDecrement ();
        FUNCTION HoldTimeIncrement ();
        FUNCTION HoldTimeDecrement ();
        FUNCTION InfiniteHold ( INTEGER value );
        FUNCTION Dispose ();
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        DelegateProperty SignalPresenceChange newSignalPresenceChange;
        DelegateProperty PeakThresholdChange newPeakThresholdChange;
        DelegateProperty HoldTimeChange newHoldTimeChange;
        DelegateProperty InfiniteHoldChange newInfiniteHoldChange;
        INTEGER Threshold;
        INTEGER HoldTime;
        NamedComponentControl ThresholdControl;
        NamedComponentControl HoldTimeControl;
        NamedComponentControl InfiniteHoldControl;
        STRING ComponentName[];
        STRING CoreId[];
        NamedComponent Component;
    };

     class QsysSnapshot 
    {
        // class delegates
        delegate FUNCTION SnapshotUpdate ( SIMPLSHARPSTRING cName , INTEGER snapshot );

        // class events

        // class functions
        FUNCTION Initialize ( STRING coreId , STRING componentName , INTEGER snapshotCount );
        FUNCTION LoadSnapshot ( INTEGER number );
        FUNCTION SaveSnapshot ( INTEGER number );
        FUNCTION Dispose ();
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        DelegateProperty SnapshotUpdate onRecalledSnapshot;
        DelegateProperty SnapshotUpdate onUnrecalledSnapshot;
        SIGNED_LONG_INTEGER SnapshotCount;
        STRING ComponentName[];
        STRING CoreId[];
        NamedComponent Component;
    };

     class QsysSoftphoneController 
    {
        // class delegates
        delegate FUNCTION OffHookEvent ( SIMPLSHARPSTRING cName , INTEGER value );
        delegate FUNCTION RingingEvent ( SIMPLSHARPSTRING cName , INTEGER value );
        delegate FUNCTION DialingEvent ( SIMPLSHARPSTRING cName , INTEGER value );
        delegate FUNCTION IncomingCallEvent ( SIMPLSHARPSTRING cName , INTEGER value );
        delegate FUNCTION AutoAnswerEvent ( SIMPLSHARPSTRING cName , INTEGER value );
        delegate FUNCTION DndEvent ( SIMPLSHARPSTRING cName , INTEGER value );
        delegate FUNCTION DialStringEvent ( SIMPLSHARPSTRING cName , SIMPLSHARPSTRING dialString );
        delegate FUNCTION CurrentlyCallingEvent ( SIMPLSHARPSTRING cName , SIMPLSHARPSTRING currentlyCalling );
        delegate FUNCTION CurrentCallStatus ( SIMPLSHARPSTRING cName , SIMPLSHARPSTRING callStatus );
        delegate FUNCTION RecentCallsEvent ( SIMPLSHARPSTRING cName , SIMPLSHARPSTRING item1 , SIMPLSHARPSTRING item2 , SIMPLSHARPSTRING item3 , SIMPLSHARPSTRING item4 , SIMPLSHARPSTRING item5 );
        delegate FUNCTION RecentCallListEvent ( SIMPLSHARPSTRING cName , SIMPLSHARPSTRING xsig );

        // class events

        // class functions
        FUNCTION Initialize ( STRING coreId , STRING componentName );
        FUNCTION NumPad ( STRING number );
        FUNCTION NumString ( STRING number );
        FUNCTION NumPadDelete ();
        FUNCTION NumPadClear ();
        FUNCTION Dial ();
        FUNCTION Connect ();
        FUNCTION Disconnect ();
        FUNCTION Redial ();
        FUNCTION AutoAnswerToggle ();
        FUNCTION DndToggle ();
        FUNCTION SelectRecentCall ( SIGNED_LONG_INTEGER index );
        FUNCTION Dispose ();
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        DelegateProperty OffHookEvent onOffHookEvent;
        DelegateProperty RingingEvent onRingingEvent;
        DelegateProperty DialingEvent onDialingEvent;
        DelegateProperty IncomingCallEvent onIncomingCallEvent;
        DelegateProperty AutoAnswerEvent onAutoAnswerEvent;
        DelegateProperty DndEvent onDndEvent;
        DelegateProperty DialStringEvent onDialStringEvent;
        DelegateProperty CurrentlyCallingEvent onCurrentlyCallingEvent;
        DelegateProperty CurrentCallStatus onCurrentCallStatusChange;
        DelegateProperty RecentCallsEvent onRecentCallsEvent;
        DelegateProperty RecentCallListEvent onRecentCallListEvent;
        STRING DialString[];
        STRING CurrentlyCalling[];
        STRING LastNumberCalled[];
        STRING CallStatus[];
        STRING ComponentName[];
        STRING CoreId[];
        NamedComponent Component;
    };

    static class PtzTypes // enum
    {
        static SIGNED_LONG_INTEGER Up;
        static SIGNED_LONG_INTEGER Down;
        static SIGNED_LONG_INTEGER Left;
        static SIGNED_LONG_INTEGER Right;
        static SIGNED_LONG_INTEGER ZoomIn;
        static SIGNED_LONG_INTEGER ZoomOut;
        static SIGNED_LONG_INTEGER LeftUp;
        static SIGNED_LONG_INTEGER LeftDown;
        static SIGNED_LONG_INTEGER RightUp;
        static SIGNED_LONG_INTEGER RightDown;
    };

namespace QscQsys.NamedComponents.GenericComponentControl;
        // class declarations
         class AbstractGenericComponentControl;
         class BoolGenericComponentControl;
         class IntegerGenericComponentControl;
         class ListGenericComponentControl;
         class StringGenericComponentControl;
         class TriggerGenericComponentControl;
     class AbstractGenericComponentControl 
    {
        // class delegates

        // class events

        // class functions
        FUNCTION Initialize ( STRING coreId , STRING componentName , STRING controlName );
        FUNCTION Dispose ();
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        NamedComponentControl Control;
        STRING ControlName[];
        STRING ComponentName[];
        STRING CoreId[];
        NamedComponent Component;
    };

     class BoolGenericComponentControl 
    {
        // class delegates
        delegate FUNCTION ControlBoolChangedDelegate ( SIMPLSHARPSTRING componentName , SIMPLSHARPSTRING controlName , INTEGER data );

        // class events

        // class functions
        FUNCTION SetBoolean ( INTEGER value );
        FUNCTION Initialize ( STRING coreId , STRING componentName , STRING controlName );
        FUNCTION Dispose ();
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        DelegateProperty ControlBoolChangedDelegate DataChangedCallback;
        NamedComponentControl Control;
        STRING ControlName[];
        STRING ComponentName[];
        STRING CoreId[];
        NamedComponent Component;
    };

     class IntegerGenericComponentControl 
    {
        // class delegates
        delegate FUNCTION ControlIntegerChangedDelegate ( SIMPLSHARPSTRING componentName , SIMPLSHARPSTRING controlName , INTEGER data );
        delegate FUNCTION ControlSignedIntegerChangedDelegate ( SIMPLSHARPSTRING componentName , SIMPLSHARPSTRING controlName , SIGNED_INTEGER data );

        // class events

        // class functions
        FUNCTION SetUnsignedInteger ( INTEGER value , INTEGER scaled );
        FUNCTION SetSignedInteger ( SIGNED_LONG_INTEGER value , INTEGER scaled );
        FUNCTION Initialize ( STRING coreId , STRING componentName , STRING controlName );
        FUNCTION Dispose ();
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        DelegateProperty ControlIntegerChangedDelegate UnsignedDataChangedCallback;
        DelegateProperty ControlSignedIntegerChangedDelegate SignedDataChangedCallback;
        NamedComponentControl Control;
        STRING ControlName[];
        STRING ComponentName[];
        STRING CoreId[];
        NamedComponent Component;
    };

     class ListGenericComponentControl 
    {
        // class delegates
        delegate FUNCTION NamdControlListChange ( SIMPLSHARPSTRING cName , INTEGER itemsCount , SIMPLSHARPSTRING xsig );
        delegate FUNCTION NamedControlListSelectedItem ( INTEGER index , SIMPLSHARPSTRING name );

        // class events

        // class functions
        FUNCTION SelectListItem ( SIGNED_LONG_INTEGER index );
        FUNCTION Initialize ( STRING coreId , STRING componentName , STRING controlName );
        FUNCTION Dispose ();
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        DelegateProperty NamdControlListChange newNamedControlListChange;
        DelegateProperty NamedControlListSelectedItem newNameControlListSelectedItemChange;
        NamedComponentControl Control;
        STRING ControlName[];
        STRING ComponentName[];
        STRING CoreId[];
        NamedComponent Component;
    };

     class StringGenericComponentControl 
    {
        // class delegates
        delegate FUNCTION NamedControlStringChange ( SIMPLSHARPSTRING cNmae , SIMPLSHARPSTRING stringData );

        // class events

        // class functions
        FUNCTION SetString ( STRING value );
        FUNCTION Initialize ( STRING coreId , STRING componentName , STRING controlName );
        FUNCTION Dispose ();
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        DelegateProperty NamedControlStringChange newNamedControlStringChange;
        NamedComponentControl Control;
        STRING ControlName[];
        STRING ComponentName[];
        STRING CoreId[];
        NamedComponent Component;
    };

     class TriggerGenericComponentControl 
    {
        // class delegates

        // class events

        // class functions
        FUNCTION Initialize ( STRING coreId , STRING componentName , STRING controlName );
        FUNCTION Trigger ();
        FUNCTION Dispose ();
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        STRING ControlName[];
        STRING ComponentName[];
        STRING CoreId[];
        NamedComponent Component;
    };

namespace QscQsys.ModuleFramework.Logging;
        // class declarations
         class DebugLevels;
         class Logger;
    static class DebugLevels // enum
    {
        static SIGNED_LONG_INTEGER Disabled;
        static SIGNED_LONG_INTEGER LoggingEnabled;
        static SIGNED_LONG_INTEGER DebugEnabled;
        static SIGNED_LONG_INTEGER AllEnabled;
    };

namespace QscQsys.ModuleFramework.Events;
        // class declarations
         class BoolEventArgs;
         class StringEventArgs;
         class UShortEventArgs;
     class BoolEventArgs 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        INTEGER Payload;
    };

     class StringEventArgs 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        STRING Payload[];
    };

     class UShortEventArgs 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        INTEGER Payload;
    };

namespace QscQsys.Intermediaries;
        // class declarations
         class AbstractIntermediaryControl;
         class NamedComponent;
         class NamedComponentControl;
         class NamedControl;
     class AbstractIntermediaryControl 
    {
        // class delegates

        // class events
        EventHandler OnStateChanged ( AbstractIntermediaryControl sender, QsysInternalEventsArgs e );
        EventHandler OnSubscribeChanged ( AbstractIntermediaryControl sender, DataBoolEventArgs e );

        // class functions
        FUNCTION SendChangeStringValue ( STRING value );
        FUNCTION SetSubscribe ();
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        QsysCore Core;
        STRING Name[];
        QsysStateData State;
    };

     class NamedComponent 
    {
        // class delegates

        // class events
        EventHandler OnFeedbackReceived ( NamedComponent sender, QsysInternalEventsArgs e );
        EventHandler OnComponentControlAdded ( NamedComponent sender, ComponentControlEventArgs e );
        EventHandler OnComponentSubscribeChanged ( NamedComponent sender, ComponentControlSubscribeEventArgs e );

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        STRING Name[];
        QsysCore Core;
    };

     class NamedComponentControl 
    {
        // class delegates

        // class events
        EventHandler OnStateChanged ( NamedComponentControl sender, QsysInternalEventsArgs e );
        EventHandler OnSubscribeChanged ( NamedComponentControl sender, DataBoolEventArgs e );

        // class functions
        FUNCTION SendChangeStringValue ( STRING value );
        FUNCTION SetSubscribe ();
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        NamedComponent Component;
        QsysCore Core;
        STRING Name[];
        QsysStateData State;
    };

     class NamedControl 
    {
        // class delegates

        // class events
        EventHandler OnStateChanged ( NamedControl sender, QsysInternalEventsArgs e );
        EventHandler OnSubscribeChanged ( NamedControl sender, DataBoolEventArgs e );

        // class functions
        FUNCTION SendChangeStringValue ( STRING value );
        FUNCTION SetSubscribe ();
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        QsysCore Core;
        STRING Name[];
        QsysStateData State;
    };

namespace QscQsys.Communications;
        // class declarations
         class AbstractCommunicator;
         class StringExtensions;
     class AbstractCommunicator 
    {
        // class delegates

        // class events

        // class functions
        FUNCTION Dispose ();
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        STRING ID[];
        INTEGER DebugLevel;
    };

    static class StringExtensions 
    {
        // class delegates

        // class events

        // class functions
        static STRING_FUNCTION ReplaceHex ( STRING source );
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
    };

namespace QscQsys.Communications.Sockets;
        // class declarations
         class AbstractSocketCommunicator;
         class ConnectionStatusChangeEventArgs;
         class ConnectionStatusChangePayload;
         class TcpClient;
     class AbstractSocketCommunicator 
    {
        // class delegates

        // class events
        EventHandler ConnectedChange ( AbstractSocketCommunicator sender, BoolEventArgs args );
        EventHandler ConnectionStatusChange ( AbstractSocketCommunicator sender, ConnectionStatusChangeEventArgs args );
        EventHandler ResponseReceived ( AbstractSocketCommunicator sender, StringEventArgs args );

        // class functions
        FUNCTION Connect ();
        FUNCTION Disconnect ();
        FUNCTION SendCommand ( STRING command );
        FUNCTION Dispose ();
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        INTEGER ConnectionStatus;
        STRING IpAddress[];
        INTEGER Port;
        STRING ID[];
        INTEGER DebugLevel;
    };

     class ConnectionStatusChangeEventArgs 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        ConnectionStatusChangePayload Payload;
    };

     class ConnectionStatusChangePayload 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        INTEGER Index;
        STRING Status[];
    };

     class TcpClient 
    {
        // class delegates

        // class events
        EventHandler ConnectedChange ( TcpClient sender, BoolEventArgs args );
        EventHandler ConnectionStatusChange ( TcpClient sender, ConnectionStatusChangeEventArgs args );
        EventHandler ResponseReceived ( TcpClient sender, StringEventArgs args );

        // class functions
        FUNCTION Connect ();
        FUNCTION Disconnect ();
        FUNCTION SendCommand ( STRING command );
        FUNCTION Dispose ();
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        INTEGER ConnectionStatus;
        STRING IpAddress[];
        INTEGER Port;
        STRING ID[];
        INTEGER DebugLevel;
    };

namespace JetBrains.Annotations;
        // class declarations
         class CanBeNullAttribute;
         class NotNullAttribute;
         class StringFormatMethodAttribute;
         class InvokerParameterNameAttribute;
         class NotifyPropertyChangedInvocatorAttribute;
         class ContractAnnotationAttribute;
         class LocalizationRequiredAttribute;
         class CannotApplyEqualityOperatorAttribute;
         class BaseTypeRequiredAttribute;
         class UsedImplicitlyAttribute;
         class MeansImplicitUseAttribute;
         class ImplicitUseKindFlags;
         class ImplicitUseTargetFlags;
         class PublicAPIAttribute;
         class InstantHandleAttribute;
         class PureAttribute;
         class PathReferenceAttribute;
         class AspMvcAreaMasterLocationFormatAttribute;
         class AspMvcAreaPartialViewLocationFormatAttribute;
         class AspMvcAreaViewLocationFormatAttribute;
         class AspMvcMasterLocationFormatAttribute;
         class AspMvcPartialViewLocationFormatAttribute;
         class AspMvcViewLocationFormatAttribute;
         class AspMvcActionAttribute;
         class AspMvcAreaAttribute;
         class AspMvcControllerAttribute;
         class AspMvcMasterAttribute;
         class AspMvcModelTypeAttribute;
         class AspMvcPartialViewAttribute;
         class AspMvcSupressViewErrorAttribute;
         class AspMvcDisplayTemplateAttribute;
         class AspMvcEditorTemplateAttribute;
         class AspMvcTemplateAttribute;
         class AspMvcViewAttribute;
         class AspMvcActionSelectorAttribute;
         class HtmlElementAttributesAttribute;
         class HtmlAttributeValueAttribute;
         class RazorSectionAttribute;
     class CanBeNullAttribute 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
    };

     class NotNullAttribute 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
    };

     class InvokerParameterNameAttribute 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
    };

     class NotifyPropertyChangedInvocatorAttribute 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        STRING ParameterName[];
    };

     class LocalizationRequiredAttribute 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
    };

     class CannotApplyEqualityOperatorAttribute 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
    };

     class UsedImplicitlyAttribute 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        ImplicitUseKindFlags UseKindFlags;
        ImplicitUseTargetFlags TargetFlags;
    };

     class MeansImplicitUseAttribute 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        ImplicitUseKindFlags UseKindFlags;
        ImplicitUseTargetFlags TargetFlags;
    };

    static class ImplicitUseKindFlags // enum
    {
        static SIGNED_LONG_INTEGER Access;
        static SIGNED_LONG_INTEGER Assign;
        static SIGNED_LONG_INTEGER InstantiatedWithFixedConstructorSignature;
        static SIGNED_LONG_INTEGER Default;
        static SIGNED_LONG_INTEGER InstantiatedNoFixedConstructorSignature;
    };

    static class ImplicitUseTargetFlags // enum
    {
        static SIGNED_LONG_INTEGER Itself;
        static SIGNED_LONG_INTEGER Members;
        static SIGNED_LONG_INTEGER WithMembers;
    };

     class PublicAPIAttribute 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        STRING Comment[];
    };

     class InstantHandleAttribute 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
    };

     class PureAttribute 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
    };

     class PathReferenceAttribute 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        STRING BasePath[];
    };

     class AspMvcActionAttribute 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        STRING AnonymousProperty[];
    };

     class AspMvcAreaAttribute 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        STRING AnonymousProperty[];
        STRING BasePath[];
    };

     class AspMvcControllerAttribute 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        STRING AnonymousProperty[];
    };

     class AspMvcMasterAttribute 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
    };

     class AspMvcModelTypeAttribute 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
    };

     class AspMvcPartialViewAttribute 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        STRING BasePath[];
    };

     class AspMvcSupressViewErrorAttribute 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
    };

     class AspMvcDisplayTemplateAttribute 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
    };

     class AspMvcEditorTemplateAttribute 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
    };

     class AspMvcTemplateAttribute 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
    };

     class AspMvcViewAttribute 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        STRING BasePath[];
    };

     class AspMvcActionSelectorAttribute 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
    };

     class HtmlElementAttributesAttribute 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
        STRING Name[];
    };

     class RazorSectionAttribute 
    {
        // class delegates

        // class events

        // class functions
        SIGNED_LONG_INTEGER_FUNCTION GetHashCode ();
        STRING_FUNCTION ToString ();

        // class variables
        INTEGER __class_id__;

        // class properties
    };

