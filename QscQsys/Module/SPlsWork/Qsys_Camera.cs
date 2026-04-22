using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Linq;
using Crestron;
using Crestron.Logos.SplusLibrary;
using Crestron.Logos.SplusObjects;
using Crestron.SimplSharp;
using QscQsys;
using QscQsys.Utils;
using QscQsys.NamedControls;
using QscQsys.NamedComponents;
using QscQsys.NamedComponents.GenericComponentControl;
using QscQsys.ModuleFramework.Logging;
using QscQsys.ModuleFramework.Events;
using QscQsys.Intermediaries;
using QscQsys.Communications;
using QscQsys.Communications.Sockets;
using JetBrains.Annotations;

namespace UserModule_QSYS_CAMERA
{
    public class UserModuleClass_QSYS_CAMERA : SplusObject
    {
        static CCriticalSection g_criticalSection = new CCriticalSection();
        
        
        
        Crestron.Logos.SplusObjects.DigitalInput TILTUP;
        Crestron.Logos.SplusObjects.DigitalInput TILTDOWN;
        Crestron.Logos.SplusObjects.DigitalInput PANLEFT;
        Crestron.Logos.SplusObjects.DigitalInput PANRIGHT;
        Crestron.Logos.SplusObjects.DigitalInput ZOOMIN;
        Crestron.Logos.SplusObjects.DigitalInput ZOOMOUT;
        Crestron.Logos.SplusObjects.DigitalInput AUTOFOCUS;
        Crestron.Logos.SplusObjects.DigitalInput FOCUSNEAR;
        Crestron.Logos.SplusObjects.DigitalInput FOCUSFAR;
        Crestron.Logos.SplusObjects.DigitalInput RECALLHOME;
        Crestron.Logos.SplusObjects.DigitalInput SAVEHOME;
        Crestron.Logos.SplusObjects.DigitalInput PRIVACYON;
        Crestron.Logos.SplusObjects.DigitalInput PRIVACYOFF;
        Crestron.Logos.SplusObjects.DigitalInput PRIVACYTOGGLE;
        Crestron.Logos.SplusObjects.DigitalInput AUTOFRAMEON;
        Crestron.Logos.SplusObjects.DigitalInput AUTOFRAMEOFF;
        Crestron.Logos.SplusObjects.DigitalInput AUTOFRAMETOGGLE;
        Crestron.Logos.SplusObjects.AnalogInput BRIGHTNESS;
        Crestron.Logos.SplusObjects.AnalogInput SATURATION;
        Crestron.Logos.SplusObjects.AnalogInput SHARPNESS;
        Crestron.Logos.SplusObjects.AnalogInput CONTRAST;
        Crestron.Logos.SplusObjects.AnalogInput EXPOSUREMODE;
        Crestron.Logos.SplusObjects.AnalogInput IRIS;
        Crestron.Logos.SplusObjects.AnalogInput SHUTTER;
        Crestron.Logos.SplusObjects.AnalogInput GAIN;
        Crestron.Logos.SplusObjects.AnalogInput AUTOWHITEBALANCEMODE;
        Crestron.Logos.SplusObjects.AnalogInput AUTOWHITEBALANCESENSITIVITY;
        Crestron.Logos.SplusObjects.AnalogInput WHITEBALANCEHUE;
        Crestron.Logos.SplusObjects.AnalogInput WHITEBALANCEREDGAIN;
        Crestron.Logos.SplusObjects.AnalogInput WHITEBALANCEBLUEGAIN;
        Crestron.Logos.SplusObjects.DigitalOutput AUTOFOCUSISON;
        Crestron.Logos.SplusObjects.DigitalOutput PRIVACYISON;
        Crestron.Logos.SplusObjects.DigitalOutput AUTOFRAMEISON;
        Crestron.Logos.SplusObjects.AnalogOutput BRIGHTNESSVALUE;
        Crestron.Logos.SplusObjects.AnalogOutput SATURATIONVALUE;
        Crestron.Logos.SplusObjects.AnalogOutput SHARPNESSVALUE;
        Crestron.Logos.SplusObjects.AnalogOutput CONTRASTVALUE;
        Crestron.Logos.SplusObjects.StringOutput EXPOSUREMODEVALUE;
        Crestron.Logos.SplusObjects.StringOutput IRISVALUE;
        Crestron.Logos.SplusObjects.StringOutput SHUTTERVALUE;
        Crestron.Logos.SplusObjects.AnalogOutput GAINVALUE;
        Crestron.Logos.SplusObjects.StringOutput AUTOWHITEBALNCEMODEVALUE;
        Crestron.Logos.SplusObjects.StringOutput AUTOWHITEBALANCESENSITIVITYVALUE;
        Crestron.Logos.SplusObjects.AnalogOutput WHITEBALANCEHUEVALUE;
        Crestron.Logos.SplusObjects.AnalogOutput WHITEBALANCEREDGAINVALUE;
        Crestron.Logos.SplusObjects.AnalogOutput WHITEBALANCEBLUEGAINVALUE;
        StringParameter COREID;
        StringParameter COMPONENTNAME;
        QscQsys.NamedComponents.QsysCamera CAMERA;
        object TILTUP_OnPush_0 ( Object __EventInfo__ )
        
            { 
            Crestron.Logos.SplusObjects.SignalEventArgs __SignalEventArg__ = (Crestron.Logos.SplusObjects.SignalEventArgs)__EventInfo__;
            try
            {
                SplusExecutionContext __context__ = SplusThreadStartCode(__SignalEventArg__);
                
                __context__.SourceCodeLine = 76;
                CAMERA . TiltUp ( ) ; 
                
                
            }
            catch(Exception e) { ObjectCatchHandler(e); }
            finally { ObjectFinallyHandler( __SignalEventArg__ ); }
            return this;
            
        }
        
    object TILTUP_OnRelease_1 ( Object __EventInfo__ )
    
        { 
        Crestron.Logos.SplusObjects.SignalEventArgs __SignalEventArg__ = (Crestron.Logos.SplusObjects.SignalEventArgs)__EventInfo__;
        try
        {
            SplusExecutionContext __context__ = SplusThreadStartCode(__SignalEventArg__);
            
            __context__.SourceCodeLine = 80;
            CAMERA . StopTiltUp ( ) ; 
            
            
        }
        catch(Exception e) { ObjectCatchHandler(e); }
        finally { ObjectFinallyHandler( __SignalEventArg__ ); }
        return this;
        
    }
    
object TILTDOWN_OnPush_2 ( Object __EventInfo__ )

    { 
    Crestron.Logos.SplusObjects.SignalEventArgs __SignalEventArg__ = (Crestron.Logos.SplusObjects.SignalEventArgs)__EventInfo__;
    try
    {
        SplusExecutionContext __context__ = SplusThreadStartCode(__SignalEventArg__);
        
        __context__.SourceCodeLine = 85;
        CAMERA . TiltDown ( ) ; 
        
        
    }
    catch(Exception e) { ObjectCatchHandler(e); }
    finally { ObjectFinallyHandler( __SignalEventArg__ ); }
    return this;
    
}

object TILTDOWN_OnRelease_3 ( Object __EventInfo__ )

    { 
    Crestron.Logos.SplusObjects.SignalEventArgs __SignalEventArg__ = (Crestron.Logos.SplusObjects.SignalEventArgs)__EventInfo__;
    try
    {
        SplusExecutionContext __context__ = SplusThreadStartCode(__SignalEventArg__);
        
        __context__.SourceCodeLine = 89;
        CAMERA . StopTiltDown ( ) ; 
        
        
    }
    catch(Exception e) { ObjectCatchHandler(e); }
    finally { ObjectFinallyHandler( __SignalEventArg__ ); }
    return this;
    
}

object PANLEFT_OnPush_4 ( Object __EventInfo__ )

    { 
    Crestron.Logos.SplusObjects.SignalEventArgs __SignalEventArg__ = (Crestron.Logos.SplusObjects.SignalEventArgs)__EventInfo__;
    try
    {
        SplusExecutionContext __context__ = SplusThreadStartCode(__SignalEventArg__);
        
        __context__.SourceCodeLine = 94;
        CAMERA . PanLeft ( ) ; 
        
        
    }
    catch(Exception e) { ObjectCatchHandler(e); }
    finally { ObjectFinallyHandler( __SignalEventArg__ ); }
    return this;
    
}

object PANLEFT_OnRelease_5 ( Object __EventInfo__ )

    { 
    Crestron.Logos.SplusObjects.SignalEventArgs __SignalEventArg__ = (Crestron.Logos.SplusObjects.SignalEventArgs)__EventInfo__;
    try
    {
        SplusExecutionContext __context__ = SplusThreadStartCode(__SignalEventArg__);
        
        __context__.SourceCodeLine = 98;
        CAMERA . StopPanLeft ( ) ; 
        
        
    }
    catch(Exception e) { ObjectCatchHandler(e); }
    finally { ObjectFinallyHandler( __SignalEventArg__ ); }
    return this;
    
}

object PANRIGHT_OnPush_6 ( Object __EventInfo__ )

    { 
    Crestron.Logos.SplusObjects.SignalEventArgs __SignalEventArg__ = (Crestron.Logos.SplusObjects.SignalEventArgs)__EventInfo__;
    try
    {
        SplusExecutionContext __context__ = SplusThreadStartCode(__SignalEventArg__);
        
        __context__.SourceCodeLine = 103;
        CAMERA . PanRight ( ) ; 
        
        
    }
    catch(Exception e) { ObjectCatchHandler(e); }
    finally { ObjectFinallyHandler( __SignalEventArg__ ); }
    return this;
    
}

object PANRIGHT_OnRelease_7 ( Object __EventInfo__ )

    { 
    Crestron.Logos.SplusObjects.SignalEventArgs __SignalEventArg__ = (Crestron.Logos.SplusObjects.SignalEventArgs)__EventInfo__;
    try
    {
        SplusExecutionContext __context__ = SplusThreadStartCode(__SignalEventArg__);
        
        __context__.SourceCodeLine = 107;
        CAMERA . StopPanRight ( ) ; 
        
        
    }
    catch(Exception e) { ObjectCatchHandler(e); }
    finally { ObjectFinallyHandler( __SignalEventArg__ ); }
    return this;
    
}

object ZOOMIN_OnPush_8 ( Object __EventInfo__ )

    { 
    Crestron.Logos.SplusObjects.SignalEventArgs __SignalEventArg__ = (Crestron.Logos.SplusObjects.SignalEventArgs)__EventInfo__;
    try
    {
        SplusExecutionContext __context__ = SplusThreadStartCode(__SignalEventArg__);
        
        __context__.SourceCodeLine = 112;
        CAMERA . ZoomIn ( ) ; 
        
        
    }
    catch(Exception e) { ObjectCatchHandler(e); }
    finally { ObjectFinallyHandler( __SignalEventArg__ ); }
    return this;
    
}

object ZOOMIN_OnRelease_9 ( Object __EventInfo__ )

    { 
    Crestron.Logos.SplusObjects.SignalEventArgs __SignalEventArg__ = (Crestron.Logos.SplusObjects.SignalEventArgs)__EventInfo__;
    try
    {
        SplusExecutionContext __context__ = SplusThreadStartCode(__SignalEventArg__);
        
        __context__.SourceCodeLine = 117;
        CAMERA . StopZoomIn ( ) ; 
        
        
    }
    catch(Exception e) { ObjectCatchHandler(e); }
    finally { ObjectFinallyHandler( __SignalEventArg__ ); }
    return this;
    
}

object ZOOMOUT_OnPush_10 ( Object __EventInfo__ )

    { 
    Crestron.Logos.SplusObjects.SignalEventArgs __SignalEventArg__ = (Crestron.Logos.SplusObjects.SignalEventArgs)__EventInfo__;
    try
    {
        SplusExecutionContext __context__ = SplusThreadStartCode(__SignalEventArg__);
        
        __context__.SourceCodeLine = 122;
        CAMERA . ZoomOut ( ) ; 
        
        
    }
    catch(Exception e) { ObjectCatchHandler(e); }
    finally { ObjectFinallyHandler( __SignalEventArg__ ); }
    return this;
    
}

object AUTOFOCUS_OnPush_11 ( Object __EventInfo__ )

    { 
    Crestron.Logos.SplusObjects.SignalEventArgs __SignalEventArg__ = (Crestron.Logos.SplusObjects.SignalEventArgs)__EventInfo__;
    try
    {
        SplusExecutionContext __context__ = SplusThreadStartCode(__SignalEventArg__);
        
        __context__.SourceCodeLine = 127;
        CAMERA . AutoFocus ( ) ; 
        
        
    }
    catch(Exception e) { ObjectCatchHandler(e); }
    finally { ObjectFinallyHandler( __SignalEventArg__ ); }
    return this;
    
}

object FOCUSNEAR_OnPush_12 ( Object __EventInfo__ )

    { 
    Crestron.Logos.SplusObjects.SignalEventArgs __SignalEventArg__ = (Crestron.Logos.SplusObjects.SignalEventArgs)__EventInfo__;
    try
    {
        SplusExecutionContext __context__ = SplusThreadStartCode(__SignalEventArg__);
        
        __context__.SourceCodeLine = 132;
        CAMERA . FocusNear ( ) ; 
        
        
    }
    catch(Exception e) { ObjectCatchHandler(e); }
    finally { ObjectFinallyHandler( __SignalEventArg__ ); }
    return this;
    
}

object FOCUSNEAR_OnRelease_13 ( Object __EventInfo__ )

    { 
    Crestron.Logos.SplusObjects.SignalEventArgs __SignalEventArg__ = (Crestron.Logos.SplusObjects.SignalEventArgs)__EventInfo__;
    try
    {
        SplusExecutionContext __context__ = SplusThreadStartCode(__SignalEventArg__);
        
        __context__.SourceCodeLine = 137;
        CAMERA . FocusNearStop ( ) ; 
        
        
    }
    catch(Exception e) { ObjectCatchHandler(e); }
    finally { ObjectFinallyHandler( __SignalEventArg__ ); }
    return this;
    
}

object FOCUSFAR_OnPush_14 ( Object __EventInfo__ )

    { 
    Crestron.Logos.SplusObjects.SignalEventArgs __SignalEventArg__ = (Crestron.Logos.SplusObjects.SignalEventArgs)__EventInfo__;
    try
    {
        SplusExecutionContext __context__ = SplusThreadStartCode(__SignalEventArg__);
        
        __context__.SourceCodeLine = 142;
        CAMERA . FocusFar ( ) ; 
        
        
    }
    catch(Exception e) { ObjectCatchHandler(e); }
    finally { ObjectFinallyHandler( __SignalEventArg__ ); }
    return this;
    
}

object FOCUSFAR_OnRelease_15 ( Object __EventInfo__ )

    { 
    Crestron.Logos.SplusObjects.SignalEventArgs __SignalEventArg__ = (Crestron.Logos.SplusObjects.SignalEventArgs)__EventInfo__;
    try
    {
        SplusExecutionContext __context__ = SplusThreadStartCode(__SignalEventArg__);
        
        __context__.SourceCodeLine = 147;
        CAMERA . FocusFarStop ( ) ; 
        
        
    }
    catch(Exception e) { ObjectCatchHandler(e); }
    finally { ObjectFinallyHandler( __SignalEventArg__ ); }
    return this;
    
}

object ZOOMOUT_OnRelease_16 ( Object __EventInfo__ )

    { 
    Crestron.Logos.SplusObjects.SignalEventArgs __SignalEventArg__ = (Crestron.Logos.SplusObjects.SignalEventArgs)__EventInfo__;
    try
    {
        SplusExecutionContext __context__ = SplusThreadStartCode(__SignalEventArg__);
        
        __context__.SourceCodeLine = 152;
        CAMERA . StopZoomOut ( ) ; 
        
        
    }
    catch(Exception e) { ObjectCatchHandler(e); }
    finally { ObjectFinallyHandler( __SignalEventArg__ ); }
    return this;
    
}

object RECALLHOME_OnPush_17 ( Object __EventInfo__ )

    { 
    Crestron.Logos.SplusObjects.SignalEventArgs __SignalEventArg__ = (Crestron.Logos.SplusObjects.SignalEventArgs)__EventInfo__;
    try
    {
        SplusExecutionContext __context__ = SplusThreadStartCode(__SignalEventArg__);
        
        __context__.SourceCodeLine = 157;
        CAMERA . RecallHome ( ) ; 
        
        
    }
    catch(Exception e) { ObjectCatchHandler(e); }
    finally { ObjectFinallyHandler( __SignalEventArg__ ); }
    return this;
    
}

object SAVEHOME_OnPush_18 ( Object __EventInfo__ )

    { 
    Crestron.Logos.SplusObjects.SignalEventArgs __SignalEventArg__ = (Crestron.Logos.SplusObjects.SignalEventArgs)__EventInfo__;
    try
    {
        SplusExecutionContext __context__ = SplusThreadStartCode(__SignalEventArg__);
        
        __context__.SourceCodeLine = 162;
        CAMERA . SaveHome ( ) ; 
        
        
    }
    catch(Exception e) { ObjectCatchHandler(e); }
    finally { ObjectFinallyHandler( __SignalEventArg__ ); }
    return this;
    
}

object PRIVACYON_OnPush_19 ( Object __EventInfo__ )

    { 
    Crestron.Logos.SplusObjects.SignalEventArgs __SignalEventArg__ = (Crestron.Logos.SplusObjects.SignalEventArgs)__EventInfo__;
    try
    {
        SplusExecutionContext __context__ = SplusThreadStartCode(__SignalEventArg__);
        
        __context__.SourceCodeLine = 167;
        CAMERA . PrivacyToggle ( (ushort)( 1 )) ; 
        
        
    }
    catch(Exception e) { ObjectCatchHandler(e); }
    finally { ObjectFinallyHandler( __SignalEventArg__ ); }
    return this;
    
}

object PRIVACYOFF_OnPush_20 ( Object __EventInfo__ )

    { 
    Crestron.Logos.SplusObjects.SignalEventArgs __SignalEventArg__ = (Crestron.Logos.SplusObjects.SignalEventArgs)__EventInfo__;
    try
    {
        SplusExecutionContext __context__ = SplusThreadStartCode(__SignalEventArg__);
        
        __context__.SourceCodeLine = 172;
        CAMERA . PrivacyToggle ( (ushort)( 0 )) ; 
        
        
    }
    catch(Exception e) { ObjectCatchHandler(e); }
    finally { ObjectFinallyHandler( __SignalEventArg__ ); }
    return this;
    
}

object PRIVACYTOGGLE_OnPush_21 ( Object __EventInfo__ )

    { 
    Crestron.Logos.SplusObjects.SignalEventArgs __SignalEventArg__ = (Crestron.Logos.SplusObjects.SignalEventArgs)__EventInfo__;
    try
    {
        SplusExecutionContext __context__ = SplusThreadStartCode(__SignalEventArg__);
        
        __context__.SourceCodeLine = 177;
        CAMERA . PrivacyToggle ( (ushort)( Functions.Not( PRIVACYISON  .Value ) )) ; 
        
        
    }
    catch(Exception e) { ObjectCatchHandler(e); }
    finally { ObjectFinallyHandler( __SignalEventArg__ ); }
    return this;
    
}

object AUTOFRAMEON_OnPush_22 ( Object __EventInfo__ )

    { 
    Crestron.Logos.SplusObjects.SignalEventArgs __SignalEventArg__ = (Crestron.Logos.SplusObjects.SignalEventArgs)__EventInfo__;
    try
    {
        SplusExecutionContext __context__ = SplusThreadStartCode(__SignalEventArg__);
        
        __context__.SourceCodeLine = 182;
        CAMERA . AutoFrameToggle ( (ushort)( 1 )) ; 
        
        
    }
    catch(Exception e) { ObjectCatchHandler(e); }
    finally { ObjectFinallyHandler( __SignalEventArg__ ); }
    return this;
    
}

object AUTOFRAMEOFF_OnPush_23 ( Object __EventInfo__ )

    { 
    Crestron.Logos.SplusObjects.SignalEventArgs __SignalEventArg__ = (Crestron.Logos.SplusObjects.SignalEventArgs)__EventInfo__;
    try
    {
        SplusExecutionContext __context__ = SplusThreadStartCode(__SignalEventArg__);
        
        __context__.SourceCodeLine = 187;
        CAMERA . AutoFrameToggle ( (ushort)( 0 )) ; 
        
        
    }
    catch(Exception e) { ObjectCatchHandler(e); }
    finally { ObjectFinallyHandler( __SignalEventArg__ ); }
    return this;
    
}

object AUTOFRAMETOGGLE_OnPush_24 ( Object __EventInfo__ )

    { 
    Crestron.Logos.SplusObjects.SignalEventArgs __SignalEventArg__ = (Crestron.Logos.SplusObjects.SignalEventArgs)__EventInfo__;
    try
    {
        SplusExecutionContext __context__ = SplusThreadStartCode(__SignalEventArg__);
        
        __context__.SourceCodeLine = 192;
        CAMERA . AutoFrameToggle ( (ushort)( Functions.Not( AUTOFRAMEISON  .Value ) )) ; 
        
        
    }
    catch(Exception e) { ObjectCatchHandler(e); }
    finally { ObjectFinallyHandler( __SignalEventArg__ ); }
    return this;
    
}

object BRIGHTNESS_OnChange_25 ( Object __EventInfo__ )

    { 
    Crestron.Logos.SplusObjects.SignalEventArgs __SignalEventArg__ = (Crestron.Logos.SplusObjects.SignalEventArgs)__EventInfo__;
    try
    {
        SplusExecutionContext __context__ = SplusThreadStartCode(__SignalEventArg__);
        ushort X = 0;
        
        
        __context__.SourceCodeLine = 200;
        if ( Functions.TestForTrue  ( ( Functions.BoolToInt (BRIGHTNESS  .UshortValue == 0))  ) ) 
            { 
            __context__.SourceCodeLine = 202;
            CAMERA . Brightness ( (ushort)( 0 )) ; 
            } 
        
        else 
            { 
            __context__.SourceCodeLine = 206;
            while ( Functions.TestForTrue  ( ( Functions.BoolToInt (X != BRIGHTNESS  .UshortValue))  ) ) 
                { 
                __context__.SourceCodeLine = 208;
                X = (ushort) ( BRIGHTNESS  .UshortValue ) ; 
                __context__.SourceCodeLine = 209;
                CAMERA . Brightness ( (ushort)( X )) ; 
                __context__.SourceCodeLine = 206;
                } 
            
            } 
        
        
        
    }
    catch(Exception e) { ObjectCatchHandler(e); }
    finally { ObjectFinallyHandler( __SignalEventArg__ ); }
    return this;
    
}

object SATURATION_OnChange_26 ( Object __EventInfo__ )

    { 
    Crestron.Logos.SplusObjects.SignalEventArgs __SignalEventArg__ = (Crestron.Logos.SplusObjects.SignalEventArgs)__EventInfo__;
    try
    {
        SplusExecutionContext __context__ = SplusThreadStartCode(__SignalEventArg__);
        ushort X = 0;
        
        
        __context__.SourceCodeLine = 218;
        if ( Functions.TestForTrue  ( ( Functions.BoolToInt (SATURATION  .UshortValue == 0))  ) ) 
            { 
            __context__.SourceCodeLine = 220;
            CAMERA . Saturation ( (ushort)( 0 )) ; 
            } 
        
        else 
            { 
            __context__.SourceCodeLine = 224;
            while ( Functions.TestForTrue  ( ( Functions.BoolToInt (X != SATURATION  .UshortValue))  ) ) 
                { 
                __context__.SourceCodeLine = 226;
                X = (ushort) ( SATURATION  .UshortValue ) ; 
                __context__.SourceCodeLine = 227;
                CAMERA . Saturation ( (ushort)( X )) ; 
                __context__.SourceCodeLine = 224;
                } 
            
            } 
        
        
        
    }
    catch(Exception e) { ObjectCatchHandler(e); }
    finally { ObjectFinallyHandler( __SignalEventArg__ ); }
    return this;
    
}

object SHARPNESS_OnChange_27 ( Object __EventInfo__ )

    { 
    Crestron.Logos.SplusObjects.SignalEventArgs __SignalEventArg__ = (Crestron.Logos.SplusObjects.SignalEventArgs)__EventInfo__;
    try
    {
        SplusExecutionContext __context__ = SplusThreadStartCode(__SignalEventArg__);
        ushort X = 0;
        
        
        __context__.SourceCodeLine = 236;
        if ( Functions.TestForTrue  ( ( Functions.BoolToInt (SHARPNESS  .UshortValue == 0))  ) ) 
            { 
            __context__.SourceCodeLine = 238;
            CAMERA . Sharpness ( (ushort)( 0 )) ; 
            } 
        
        else 
            { 
            __context__.SourceCodeLine = 242;
            while ( Functions.TestForTrue  ( ( Functions.BoolToInt (X != SHARPNESS  .UshortValue))  ) ) 
                { 
                __context__.SourceCodeLine = 244;
                X = (ushort) ( SHARPNESS  .UshortValue ) ; 
                __context__.SourceCodeLine = 245;
                CAMERA . Sharpness ( (ushort)( X )) ; 
                __context__.SourceCodeLine = 242;
                } 
            
            } 
        
        
        
    }
    catch(Exception e) { ObjectCatchHandler(e); }
    finally { ObjectFinallyHandler( __SignalEventArg__ ); }
    return this;
    
}

object CONTRAST_OnChange_28 ( Object __EventInfo__ )

    { 
    Crestron.Logos.SplusObjects.SignalEventArgs __SignalEventArg__ = (Crestron.Logos.SplusObjects.SignalEventArgs)__EventInfo__;
    try
    {
        SplusExecutionContext __context__ = SplusThreadStartCode(__SignalEventArg__);
        ushort X = 0;
        
        
        __context__.SourceCodeLine = 254;
        if ( Functions.TestForTrue  ( ( Functions.BoolToInt (CONTRAST  .UshortValue == 0))  ) ) 
            { 
            __context__.SourceCodeLine = 256;
            CAMERA . Contrast ( (ushort)( 0 )) ; 
            } 
        
        else 
            { 
            __context__.SourceCodeLine = 260;
            while ( Functions.TestForTrue  ( ( Functions.BoolToInt (X != CONTRAST  .UshortValue))  ) ) 
                { 
                __context__.SourceCodeLine = 262;
                X = (ushort) ( CONTRAST  .UshortValue ) ; 
                __context__.SourceCodeLine = 263;
                CAMERA . Contrast ( (ushort)( X )) ; 
                __context__.SourceCodeLine = 260;
                } 
            
            } 
        
        
        
    }
    catch(Exception e) { ObjectCatchHandler(e); }
    finally { ObjectFinallyHandler( __SignalEventArg__ ); }
    return this;
    
}

object EXPOSUREMODE_OnChange_29 ( Object __EventInfo__ )

    { 
    Crestron.Logos.SplusObjects.SignalEventArgs __SignalEventArg__ = (Crestron.Logos.SplusObjects.SignalEventArgs)__EventInfo__;
    try
    {
        SplusExecutionContext __context__ = SplusThreadStartCode(__SignalEventArg__);
        
        __context__.SourceCodeLine = 270;
        if ( Functions.TestForTrue  ( ( Functions.BoolToInt (EXPOSUREMODE  .UshortValue == 0))  ) ) 
            { 
            __context__.SourceCodeLine = 272;
            CAMERA . ExposureMode ( "Auto") ; 
            } 
        
        else 
            {
            __context__.SourceCodeLine = 274;
            if ( Functions.TestForTrue  ( ( Functions.BoolToInt (EXPOSUREMODE  .UshortValue == 1))  ) ) 
                { 
                __context__.SourceCodeLine = 276;
                CAMERA . ExposureMode ( "Manual") ; 
                } 
            
            }
        
        
        
    }
    catch(Exception e) { ObjectCatchHandler(e); }
    finally { ObjectFinallyHandler( __SignalEventArg__ ); }
    return this;
    
}

object IRIS_OnChange_30 ( Object __EventInfo__ )

    { 
    Crestron.Logos.SplusObjects.SignalEventArgs __SignalEventArg__ = (Crestron.Logos.SplusObjects.SignalEventArgs)__EventInfo__;
    try
    {
        SplusExecutionContext __context__ = SplusThreadStartCode(__SignalEventArg__);
        CrestronString STATE;
        STATE  = new CrestronString( Crestron.Logos.SplusObjects.CrestronStringEncoding.eEncodingASCII, 255, this );
        
        
        __context__.SourceCodeLine = 284;
        
            {
            int __SPLS_TMPVAR__SWTCH_1__ = ((int)IRIS  .UshortValue);
            
                { 
                if  ( Functions.TestForTrue  (  ( __SPLS_TMPVAR__SWTCH_1__ == ( 0) ) ) ) 
                    { 
                    __context__.SourceCodeLine = 288;
                    STATE  .UpdateValue ( "Close"  ) ; 
                    } 
                
                else if  ( Functions.TestForTrue  (  ( __SPLS_TMPVAR__SWTCH_1__ == ( 1) ) ) ) 
                    { 
                    __context__.SourceCodeLine = 292;
                    STATE  .UpdateValue ( "f/1.8"  ) ; 
                    } 
                
                else if  ( Functions.TestForTrue  (  ( __SPLS_TMPVAR__SWTCH_1__ == ( 2) ) ) ) 
                    { 
                    __context__.SourceCodeLine = 296;
                    STATE  .UpdateValue ( "f/2.0"  ) ; 
                    } 
                
                else if  ( Functions.TestForTrue  (  ( __SPLS_TMPVAR__SWTCH_1__ == ( 3) ) ) ) 
                    { 
                    __context__.SourceCodeLine = 300;
                    STATE  .UpdateValue ( "f/2.4"  ) ; 
                    } 
                
                else if  ( Functions.TestForTrue  (  ( __SPLS_TMPVAR__SWTCH_1__ == ( 4) ) ) ) 
                    { 
                    __context__.SourceCodeLine = 304;
                    STATE  .UpdateValue ( "f/2.8"  ) ; 
                    } 
                
                else if  ( Functions.TestForTrue  (  ( __SPLS_TMPVAR__SWTCH_1__ == ( 5) ) ) ) 
                    { 
                    __context__.SourceCodeLine = 308;
                    STATE  .UpdateValue ( "f/3.4"  ) ; 
                    } 
                
                else if  ( Functions.TestForTrue  (  ( __SPLS_TMPVAR__SWTCH_1__ == ( 6) ) ) ) 
                    { 
                    __context__.SourceCodeLine = 312;
                    STATE  .UpdateValue ( "f/4.0"  ) ; 
                    } 
                
                else if  ( Functions.TestForTrue  (  ( __SPLS_TMPVAR__SWTCH_1__ == ( 7) ) ) ) 
                    { 
                    __context__.SourceCodeLine = 316;
                    STATE  .UpdateValue ( "f/4.8"  ) ; 
                    } 
                
                else if  ( Functions.TestForTrue  (  ( __SPLS_TMPVAR__SWTCH_1__ == ( 8) ) ) ) 
                    { 
                    __context__.SourceCodeLine = 320;
                    STATE  .UpdateValue ( "f/5.6"  ) ; 
                    } 
                
                else if  ( Functions.TestForTrue  (  ( __SPLS_TMPVAR__SWTCH_1__ == ( 9) ) ) ) 
                    { 
                    __context__.SourceCodeLine = 324;
                    STATE  .UpdateValue ( "f/6.8"  ) ; 
                    } 
                
                else if  ( Functions.TestForTrue  (  ( __SPLS_TMPVAR__SWTCH_1__ == ( 10) ) ) ) 
                    { 
                    __context__.SourceCodeLine = 328;
                    STATE  .UpdateValue ( "f/8.0"  ) ; 
                    } 
                
                else if  ( Functions.TestForTrue  (  ( __SPLS_TMPVAR__SWTCH_1__ == ( 11) ) ) ) 
                    { 
                    __context__.SourceCodeLine = 332;
                    STATE  .UpdateValue ( "f/9.6"  ) ; 
                    } 
                
                else if  ( Functions.TestForTrue  (  ( __SPLS_TMPVAR__SWTCH_1__ == ( 12) ) ) ) 
                    { 
                    __context__.SourceCodeLine = 336;
                    STATE  .UpdateValue ( "f/11.0"  ) ; 
                    } 
                
                else 
                    { 
                    __context__.SourceCodeLine = 340;
                    STATE  .UpdateValue ( ""  ) ; 
                    } 
                
                } 
                
            }
            
        
        __context__.SourceCodeLine = 344;
        if ( Functions.TestForTrue  ( ( Functions.Length( STATE ))  ) ) 
            { 
            __context__.SourceCodeLine = 346;
            CAMERA . Iris ( STATE .ToString()) ; 
            } 
        
        
        
    }
    catch(Exception e) { ObjectCatchHandler(e); }
    finally { ObjectFinallyHandler( __SignalEventArg__ ); }
    return this;
    
}

object SHUTTER_OnChange_31 ( Object __EventInfo__ )

    { 
    Crestron.Logos.SplusObjects.SignalEventArgs __SignalEventArg__ = (Crestron.Logos.SplusObjects.SignalEventArgs)__EventInfo__;
    try
    {
        SplusExecutionContext __context__ = SplusThreadStartCode(__SignalEventArg__);
        CrestronString STATE;
        STATE  = new CrestronString( Crestron.Logos.SplusObjects.CrestronStringEncoding.eEncodingASCII, 255, this );
        
        
        __context__.SourceCodeLine = 354;
        
            {
            int __SPLS_TMPVAR__SWTCH_2__ = ((int)SHUTTER  .UshortValue);
            
                { 
                if  ( Functions.TestForTrue  (  ( __SPLS_TMPVAR__SWTCH_2__ == ( 0) ) ) ) 
                    { 
                    __context__.SourceCodeLine = 358;
                    STATE  .UpdateValue ( "1/30"  ) ; 
                    } 
                
                else if  ( Functions.TestForTrue  (  ( __SPLS_TMPVAR__SWTCH_2__ == ( 1) ) ) ) 
                    { 
                    __context__.SourceCodeLine = 362;
                    STATE  .UpdateValue ( "1/60"  ) ; 
                    } 
                
                else if  ( Functions.TestForTrue  (  ( __SPLS_TMPVAR__SWTCH_2__ == ( 2) ) ) ) 
                    { 
                    __context__.SourceCodeLine = 366;
                    STATE  .UpdateValue ( "1/90"  ) ; 
                    } 
                
                else if  ( Functions.TestForTrue  (  ( __SPLS_TMPVAR__SWTCH_2__ == ( 3) ) ) ) 
                    { 
                    __context__.SourceCodeLine = 370;
                    STATE  .UpdateValue ( "1/100"  ) ; 
                    } 
                
                else if  ( Functions.TestForTrue  (  ( __SPLS_TMPVAR__SWTCH_2__ == ( 4) ) ) ) 
                    { 
                    __context__.SourceCodeLine = 374;
                    STATE  .UpdateValue ( "1/125"  ) ; 
                    } 
                
                else if  ( Functions.TestForTrue  (  ( __SPLS_TMPVAR__SWTCH_2__ == ( 5) ) ) ) 
                    { 
                    __context__.SourceCodeLine = 378;
                    STATE  .UpdateValue ( "1/180"  ) ; 
                    } 
                
                else if  ( Functions.TestForTrue  (  ( __SPLS_TMPVAR__SWTCH_2__ == ( 6) ) ) ) 
                    { 
                    __context__.SourceCodeLine = 382;
                    STATE  .UpdateValue ( "1/250"  ) ; 
                    } 
                
                else if  ( Functions.TestForTrue  (  ( __SPLS_TMPVAR__SWTCH_2__ == ( 7) ) ) ) 
                    { 
                    __context__.SourceCodeLine = 386;
                    STATE  .UpdateValue ( "1/350"  ) ; 
                    } 
                
                else if  ( Functions.TestForTrue  (  ( __SPLS_TMPVAR__SWTCH_2__ == ( 8) ) ) ) 
                    { 
                    __context__.SourceCodeLine = 390;
                    STATE  .UpdateValue ( "1/500"  ) ; 
                    } 
                
                else if  ( Functions.TestForTrue  (  ( __SPLS_TMPVAR__SWTCH_2__ == ( 9) ) ) ) 
                    { 
                    __context__.SourceCodeLine = 394;
                    STATE  .UpdateValue ( "1/725"  ) ; 
                    } 
                
                else if  ( Functions.TestForTrue  (  ( __SPLS_TMPVAR__SWTCH_2__ == ( 10) ) ) ) 
                    { 
                    __context__.SourceCodeLine = 398;
                    STATE  .UpdateValue ( "1/1000"  ) ; 
                    } 
                
                else if  ( Functions.TestForTrue  (  ( __SPLS_TMPVAR__SWTCH_2__ == ( 11) ) ) ) 
                    { 
                    __context__.SourceCodeLine = 402;
                    STATE  .UpdateValue ( "1/1500"  ) ; 
                    } 
                
                else if  ( Functions.TestForTrue  (  ( __SPLS_TMPVAR__SWTCH_2__ == ( 12) ) ) ) 
                    { 
                    __context__.SourceCodeLine = 406;
                    STATE  .UpdateValue ( "1/2000"  ) ; 
                    } 
                
                else if  ( Functions.TestForTrue  (  ( __SPLS_TMPVAR__SWTCH_2__ == ( 13) ) ) ) 
                    { 
                    __context__.SourceCodeLine = 410;
                    STATE  .UpdateValue ( "1/3000"  ) ; 
                    } 
                
                else if  ( Functions.TestForTrue  (  ( __SPLS_TMPVAR__SWTCH_2__ == ( 14) ) ) ) 
                    { 
                    __context__.SourceCodeLine = 414;
                    STATE  .UpdateValue ( "1/4000"  ) ; 
                    } 
                
                else if  ( Functions.TestForTrue  (  ( __SPLS_TMPVAR__SWTCH_2__ == ( 15) ) ) ) 
                    { 
                    __context__.SourceCodeLine = 418;
                    STATE  .UpdateValue ( "1/6000"  ) ; 
                    } 
                
                else if  ( Functions.TestForTrue  (  ( __SPLS_TMPVAR__SWTCH_2__ == ( 16) ) ) ) 
                    { 
                    __context__.SourceCodeLine = 422;
                    STATE  .UpdateValue ( "1/10000"  ) ; 
                    } 
                
                else 
                    { 
                    __context__.SourceCodeLine = 426;
                    STATE  .UpdateValue ( ""  ) ; 
                    } 
                
                } 
                
            }
            
        
        __context__.SourceCodeLine = 430;
        if ( Functions.TestForTrue  ( ( Functions.Length( STATE ))  ) ) 
            { 
            __context__.SourceCodeLine = 432;
            CAMERA . Shutter ( STATE .ToString()) ; 
            } 
        
        
        
    }
    catch(Exception e) { ObjectCatchHandler(e); }
    finally { ObjectFinallyHandler( __SignalEventArg__ ); }
    return this;
    
}

object GAIN_OnChange_32 ( Object __EventInfo__ )

    { 
    Crestron.Logos.SplusObjects.SignalEventArgs __SignalEventArg__ = (Crestron.Logos.SplusObjects.SignalEventArgs)__EventInfo__;
    try
    {
        SplusExecutionContext __context__ = SplusThreadStartCode(__SignalEventArg__);
        ushort X = 0;
        
        
        __context__.SourceCodeLine = 440;
        if ( Functions.TestForTrue  ( ( Functions.BoolToInt (GAIN  .UshortValue == 0))  ) ) 
            { 
            __context__.SourceCodeLine = 442;
            CAMERA . Gain ( (ushort)( 0 )) ; 
            } 
        
        else 
            { 
            __context__.SourceCodeLine = 446;
            while ( Functions.TestForTrue  ( ( Functions.BoolToInt (X != GAIN  .UshortValue))  ) ) 
                { 
                __context__.SourceCodeLine = 448;
                X = (ushort) ( GAIN  .UshortValue ) ; 
                __context__.SourceCodeLine = 449;
                CAMERA . Gain ( (ushort)( X )) ; 
                __context__.SourceCodeLine = 446;
                } 
            
            } 
        
        
        
    }
    catch(Exception e) { ObjectCatchHandler(e); }
    finally { ObjectFinallyHandler( __SignalEventArg__ ); }
    return this;
    
}

object AUTOWHITEBALANCEMODE_OnChange_33 ( Object __EventInfo__ )

    { 
    Crestron.Logos.SplusObjects.SignalEventArgs __SignalEventArg__ = (Crestron.Logos.SplusObjects.SignalEventArgs)__EventInfo__;
    try
    {
        SplusExecutionContext __context__ = SplusThreadStartCode(__SignalEventArg__);
        CrestronString STATE;
        STATE  = new CrestronString( Crestron.Logos.SplusObjects.CrestronStringEncoding.eEncodingASCII, 255, this );
        
        
        __context__.SourceCodeLine = 458;
        
            {
            int __SPLS_TMPVAR__SWTCH_3__ = ((int)AUTOWHITEBALANCEMODE  .UshortValue);
            
                { 
                if  ( Functions.TestForTrue  (  ( __SPLS_TMPVAR__SWTCH_3__ == ( 0) ) ) ) 
                    { 
                    __context__.SourceCodeLine = 462;
                    STATE  .UpdateValue ( "Auto"  ) ; 
                    } 
                
                else if  ( Functions.TestForTrue  (  ( __SPLS_TMPVAR__SWTCH_3__ == ( 1) ) ) ) 
                    { 
                    __context__.SourceCodeLine = 466;
                    STATE  .UpdateValue ( "Indoor/3000K"  ) ; 
                    } 
                
                else if  ( Functions.TestForTrue  (  ( __SPLS_TMPVAR__SWTCH_3__ == ( 2) ) ) ) 
                    { 
                    __context__.SourceCodeLine = 470;
                    STATE  .UpdateValue ( "Outdoor/5000K"  ) ; 
                    } 
                
                else if  ( Functions.TestForTrue  (  ( __SPLS_TMPVAR__SWTCH_3__ == ( 3) ) ) ) 
                    { 
                    __context__.SourceCodeLine = 474;
                    STATE  .UpdateValue ( "Manual"  ) ; 
                    } 
                
                else if  ( Functions.TestForTrue  (  ( __SPLS_TMPVAR__SWTCH_3__ == ( 4) ) ) ) 
                    { 
                    __context__.SourceCodeLine = 478;
                    STATE  .UpdateValue ( "One Push"  ) ; 
                    } 
                
                else 
                    { 
                    __context__.SourceCodeLine = 482;
                    STATE  .UpdateValue ( ""  ) ; 
                    } 
                
                } 
                
            }
            
        
        __context__.SourceCodeLine = 486;
        if ( Functions.TestForTrue  ( ( Functions.Length( STATE ))  ) ) 
            { 
            __context__.SourceCodeLine = 488;
            CAMERA . AutoWhiteBalanceMode ( STATE .ToString()) ; 
            } 
        
        
        
    }
    catch(Exception e) { ObjectCatchHandler(e); }
    finally { ObjectFinallyHandler( __SignalEventArg__ ); }
    return this;
    
}

object AUTOWHITEBALANCESENSITIVITY_OnChange_34 ( Object __EventInfo__ )

    { 
    Crestron.Logos.SplusObjects.SignalEventArgs __SignalEventArg__ = (Crestron.Logos.SplusObjects.SignalEventArgs)__EventInfo__;
    try
    {
        SplusExecutionContext __context__ = SplusThreadStartCode(__SignalEventArg__);
        CrestronString STATE;
        STATE  = new CrestronString( Crestron.Logos.SplusObjects.CrestronStringEncoding.eEncodingASCII, 255, this );
        
        
        __context__.SourceCodeLine = 496;
        
            {
            int __SPLS_TMPVAR__SWTCH_4__ = ((int)AUTOWHITEBALANCESENSITIVITY  .UshortValue);
            
                { 
                if  ( Functions.TestForTrue  (  ( __SPLS_TMPVAR__SWTCH_4__ == ( 0) ) ) ) 
                    { 
                    __context__.SourceCodeLine = 500;
                    STATE  .UpdateValue ( "Low"  ) ; 
                    } 
                
                else if  ( Functions.TestForTrue  (  ( __SPLS_TMPVAR__SWTCH_4__ == ( 1) ) ) ) 
                    { 
                    __context__.SourceCodeLine = 504;
                    STATE  .UpdateValue ( "Mid"  ) ; 
                    } 
                
                else if  ( Functions.TestForTrue  (  ( __SPLS_TMPVAR__SWTCH_4__ == ( 2) ) ) ) 
                    { 
                    __context__.SourceCodeLine = 508;
                    STATE  .UpdateValue ( "High"  ) ; 
                    } 
                
                else 
                    { 
                    __context__.SourceCodeLine = 512;
                    STATE  .UpdateValue ( ""  ) ; 
                    } 
                
                } 
                
            }
            
        
        __context__.SourceCodeLine = 516;
        if ( Functions.TestForTrue  ( ( Functions.Length( STATE ))  ) ) 
            { 
            __context__.SourceCodeLine = 518;
            CAMERA . AutoWhiteBalanceSensitivity ( STATE .ToString()) ; 
            } 
        
        
        
    }
    catch(Exception e) { ObjectCatchHandler(e); }
    finally { ObjectFinallyHandler( __SignalEventArg__ ); }
    return this;
    
}

object WHITEBALANCEHUE_OnChange_35 ( Object __EventInfo__ )

    { 
    Crestron.Logos.SplusObjects.SignalEventArgs __SignalEventArg__ = (Crestron.Logos.SplusObjects.SignalEventArgs)__EventInfo__;
    try
    {
        SplusExecutionContext __context__ = SplusThreadStartCode(__SignalEventArg__);
        ushort X = 0;
        
        
        __context__.SourceCodeLine = 526;
        if ( Functions.TestForTrue  ( ( Functions.BoolToInt (WHITEBALANCEHUE  .UshortValue == 0))  ) ) 
            { 
            __context__.SourceCodeLine = 528;
            CAMERA . Hue ( (ushort)( 0 )) ; 
            } 
        
        else 
            { 
            __context__.SourceCodeLine = 532;
            while ( Functions.TestForTrue  ( ( Functions.BoolToInt (X != WHITEBALANCEHUE  .UshortValue))  ) ) 
                { 
                __context__.SourceCodeLine = 534;
                X = (ushort) ( WHITEBALANCEHUE  .UshortValue ) ; 
                __context__.SourceCodeLine = 535;
                CAMERA . Hue ( (ushort)( X )) ; 
                __context__.SourceCodeLine = 532;
                } 
            
            } 
        
        
        
    }
    catch(Exception e) { ObjectCatchHandler(e); }
    finally { ObjectFinallyHandler( __SignalEventArg__ ); }
    return this;
    
}

object WHITEBALANCEREDGAIN_OnChange_36 ( Object __EventInfo__ )

    { 
    Crestron.Logos.SplusObjects.SignalEventArgs __SignalEventArg__ = (Crestron.Logos.SplusObjects.SignalEventArgs)__EventInfo__;
    try
    {
        SplusExecutionContext __context__ = SplusThreadStartCode(__SignalEventArg__);
        ushort X = 0;
        
        
        __context__.SourceCodeLine = 544;
        if ( Functions.TestForTrue  ( ( Functions.BoolToInt (WHITEBALANCEREDGAIN  .UshortValue == 0))  ) ) 
            { 
            __context__.SourceCodeLine = 546;
            CAMERA . RedGain ( (ushort)( 0 )) ; 
            } 
        
        else 
            { 
            __context__.SourceCodeLine = 550;
            while ( Functions.TestForTrue  ( ( Functions.BoolToInt (X != WHITEBALANCEREDGAIN  .UshortValue))  ) ) 
                { 
                __context__.SourceCodeLine = 552;
                X = (ushort) ( WHITEBALANCEREDGAIN  .UshortValue ) ; 
                __context__.SourceCodeLine = 553;
                CAMERA . RedGain ( (ushort)( X )) ; 
                __context__.SourceCodeLine = 550;
                } 
            
            } 
        
        
        
    }
    catch(Exception e) { ObjectCatchHandler(e); }
    finally { ObjectFinallyHandler( __SignalEventArg__ ); }
    return this;
    
}

object WHITEBALANCEBLUEGAIN_OnChange_37 ( Object __EventInfo__ )

    { 
    Crestron.Logos.SplusObjects.SignalEventArgs __SignalEventArg__ = (Crestron.Logos.SplusObjects.SignalEventArgs)__EventInfo__;
    try
    {
        SplusExecutionContext __context__ = SplusThreadStartCode(__SignalEventArg__);
        ushort X = 0;
        
        
        __context__.SourceCodeLine = 562;
        if ( Functions.TestForTrue  ( ( Functions.BoolToInt (WHITEBALANCEBLUEGAIN  .UshortValue == 0))  ) ) 
            { 
            __context__.SourceCodeLine = 564;
            CAMERA . BlueGain ( (ushort)( 0 )) ; 
            } 
        
        else 
            { 
            __context__.SourceCodeLine = 568;
            while ( Functions.TestForTrue  ( ( Functions.BoolToInt (X != WHITEBALANCEBLUEGAIN  .UshortValue))  ) ) 
                { 
                __context__.SourceCodeLine = 570;
                X = (ushort) ( WHITEBALANCEBLUEGAIN  .UshortValue ) ; 
                __context__.SourceCodeLine = 571;
                CAMERA . BlueGain ( (ushort)( X )) ; 
                __context__.SourceCodeLine = 568;
                } 
            
            } 
        
        
        
    }
    catch(Exception e) { ObjectCatchHandler(e); }
    finally { ObjectFinallyHandler( __SignalEventArg__ ); }
    return this;
    
}

public void NEWPRIVACYCHANGE ( SimplSharpString CNAME , ushort VAL ) 
    { 
    try
    {
        SplusExecutionContext __context__ = SplusSimplSharpDelegateThreadStartCode();
        
        __context__.SourceCodeLine = 578;
        PRIVACYISON  .Value = (ushort) ( VAL ) ; 
        
        
    }
    finally { ObjectFinallyHandler(); }
    }
    
public void NEWBRIGHTNESSCHANGE ( SimplSharpString CNAME , ushort VAL ) 
    { 
    try
    {
        SplusExecutionContext __context__ = SplusSimplSharpDelegateThreadStartCode();
        
        __context__.SourceCodeLine = 583;
        BRIGHTNESSVALUE  .Value = (ushort) ( VAL ) ; 
        
        
    }
    finally { ObjectFinallyHandler(); }
    }
    
public void NEWSATURATIONCHANGE ( SimplSharpString CNAME , ushort VAL ) 
    { 
    try
    {
        SplusExecutionContext __context__ = SplusSimplSharpDelegateThreadStartCode();
        
        __context__.SourceCodeLine = 588;
        SATURATIONVALUE  .Value = (ushort) ( VAL ) ; 
        
        
    }
    finally { ObjectFinallyHandler(); }
    }
    
public void NEWSHARPNESSCHANGE ( SimplSharpString CNAME , ushort VAL ) 
    { 
    try
    {
        SplusExecutionContext __context__ = SplusSimplSharpDelegateThreadStartCode();
        
        __context__.SourceCodeLine = 593;
        SHARPNESSVALUE  .Value = (ushort) ( VAL ) ; 
        
        
    }
    finally { ObjectFinallyHandler(); }
    }
    
public void NEWCONTRASTCHANGE ( SimplSharpString CNAME , ushort VAL ) 
    { 
    try
    {
        SplusExecutionContext __context__ = SplusSimplSharpDelegateThreadStartCode();
        
        __context__.SourceCodeLine = 598;
        CONTRASTVALUE  .Value = (ushort) ( VAL ) ; 
        
        
    }
    finally { ObjectFinallyHandler(); }
    }
    
public void NEWEXPOSUREMODECHANGE ( SimplSharpString CNAME , SimplSharpString VAL ) 
    { 
    try
    {
        SplusExecutionContext __context__ = SplusSimplSharpDelegateThreadStartCode();
        
        __context__.SourceCodeLine = 603;
        EXPOSUREMODEVALUE  .UpdateValue ( VAL  .ToString()  ) ; 
        
        
    }
    finally { ObjectFinallyHandler(); }
    }
    
public void NEWIRISCHANGE ( SimplSharpString CNAME , SimplSharpString VAL ) 
    { 
    try
    {
        SplusExecutionContext __context__ = SplusSimplSharpDelegateThreadStartCode();
        
        __context__.SourceCodeLine = 608;
        IRISVALUE  .UpdateValue ( VAL  .ToString()  ) ; 
        
        
    }
    finally { ObjectFinallyHandler(); }
    }
    
public void NEWSHUTTERCHANGE ( SimplSharpString CNAME , SimplSharpString VAL ) 
    { 
    try
    {
        SplusExecutionContext __context__ = SplusSimplSharpDelegateThreadStartCode();
        
        __context__.SourceCodeLine = 613;
        SHUTTERVALUE  .UpdateValue ( VAL  .ToString()  ) ; 
        
        
    }
    finally { ObjectFinallyHandler(); }
    }
    
public void NEWGAINCHANGE ( SimplSharpString CNAME , ushort VAL ) 
    { 
    try
    {
        SplusExecutionContext __context__ = SplusSimplSharpDelegateThreadStartCode();
        
        __context__.SourceCodeLine = 618;
        GAINVALUE  .Value = (ushort) ( VAL ) ; 
        
        
    }
    finally { ObjectFinallyHandler(); }
    }
    
public void NEWAWBMODECHANGE ( SimplSharpString CNAME , SimplSharpString VAL ) 
    { 
    try
    {
        SplusExecutionContext __context__ = SplusSimplSharpDelegateThreadStartCode();
        
        __context__.SourceCodeLine = 623;
        AUTOWHITEBALNCEMODEVALUE  .UpdateValue ( VAL  .ToString()  ) ; 
        
        
    }
    finally { ObjectFinallyHandler(); }
    }
    
public void NEWAWBSENSITIVITYCHANGE ( SimplSharpString CNAME , SimplSharpString VAL ) 
    { 
    try
    {
        SplusExecutionContext __context__ = SplusSimplSharpDelegateThreadStartCode();
        
        __context__.SourceCodeLine = 628;
        AUTOWHITEBALANCESENSITIVITYVALUE  .UpdateValue ( VAL  .ToString()  ) ; 
        
        
    }
    finally { ObjectFinallyHandler(); }
    }
    
public void NEWWBHUECHANGE ( SimplSharpString CNAME , ushort VAL ) 
    { 
    try
    {
        SplusExecutionContext __context__ = SplusSimplSharpDelegateThreadStartCode();
        
        __context__.SourceCodeLine = 633;
        WHITEBALANCEHUEVALUE  .Value = (ushort) ( VAL ) ; 
        
        
    }
    finally { ObjectFinallyHandler(); }
    }
    
public void NEWWBREDGAINCHANGE ( SimplSharpString CNAME , ushort VAL ) 
    { 
    try
    {
        SplusExecutionContext __context__ = SplusSimplSharpDelegateThreadStartCode();
        
        __context__.SourceCodeLine = 638;
        WHITEBALANCEREDGAINVALUE  .Value = (ushort) ( VAL ) ; 
        
        
    }
    finally { ObjectFinallyHandler(); }
    }
    
public void NEWWBBLUEGAINCHANGE ( SimplSharpString CNAME , ushort VAL ) 
    { 
    try
    {
        SplusExecutionContext __context__ = SplusSimplSharpDelegateThreadStartCode();
        
        __context__.SourceCodeLine = 643;
        WHITEBALANCEBLUEGAINVALUE  .Value = (ushort) ( VAL ) ; 
        
        
    }
    finally { ObjectFinallyHandler(); }
    }
    
public void NEWAUTOFOCUSCHANGE ( SimplSharpString CNAME , ushort VAL ) 
    { 
    try
    {
        SplusExecutionContext __context__ = SplusSimplSharpDelegateThreadStartCode();
        
        __context__.SourceCodeLine = 648;
        AUTOFOCUSISON  .Value = (ushort) ( VAL ) ; 
        
        
    }
    finally { ObjectFinallyHandler(); }
    }
    
public void NEWAUTOFRAMECHANGE ( SimplSharpString CNAME , ushort VAL ) 
    { 
    try
    {
        SplusExecutionContext __context__ = SplusSimplSharpDelegateThreadStartCode();
        
        __context__.SourceCodeLine = 653;
        AUTOFRAMEISON  .Value = (ushort) ( VAL ) ; 
        
        
    }
    finally { ObjectFinallyHandler(); }
    }
    
public override object FunctionMain (  object __obj__ ) 
    { 
    try
    {
        SplusExecutionContext __context__ = SplusFunctionMainStartCode();
        
        __context__.SourceCodeLine = 659;
        // RegisterDelegate( CAMERA , ONPRIVACYCHANGE , NEWPRIVACYCHANGE ) 
        CAMERA .onPrivacyChange  = NEWPRIVACYCHANGE; ; 
        __context__.SourceCodeLine = 660;
        // RegisterDelegate( CAMERA , ONBRIGHTNESSCHANGE , NEWBRIGHTNESSCHANGE ) 
        CAMERA .onBrightnessChange  = NEWBRIGHTNESSCHANGE; ; 
        __context__.SourceCodeLine = 661;
        // RegisterDelegate( CAMERA , ONSATURATIONCHANGE , NEWSATURATIONCHANGE ) 
        CAMERA .onSaturationChange  = NEWSATURATIONCHANGE; ; 
        __context__.SourceCodeLine = 662;
        // RegisterDelegate( CAMERA , ONSHARPNESSCHANGE , NEWSHARPNESSCHANGE ) 
        CAMERA .onSharpnessChange  = NEWSHARPNESSCHANGE; ; 
        __context__.SourceCodeLine = 663;
        // RegisterDelegate( CAMERA , ONCONTRASTCHANGE , NEWCONTRASTCHANGE ) 
        CAMERA .onContrastChange  = NEWCONTRASTCHANGE; ; 
        __context__.SourceCodeLine = 664;
        // RegisterDelegate( CAMERA , ONEXPOSUREMODECHANGE , NEWEXPOSUREMODECHANGE ) 
        CAMERA .onExposureModeChange  = NEWEXPOSUREMODECHANGE; ; 
        __context__.SourceCodeLine = 665;
        // RegisterDelegate( CAMERA , ONIRISCHANGE , NEWIRISCHANGE ) 
        CAMERA .onIrisChange  = NEWIRISCHANGE; ; 
        __context__.SourceCodeLine = 666;
        // RegisterDelegate( CAMERA , ONSHUTTERCHANGE , NEWSHUTTERCHANGE ) 
        CAMERA .onShutterChange  = NEWSHUTTERCHANGE; ; 
        __context__.SourceCodeLine = 667;
        // RegisterDelegate( CAMERA , ONGAINCHANGE , NEWGAINCHANGE ) 
        CAMERA .onGainChange  = NEWGAINCHANGE; ; 
        __context__.SourceCodeLine = 668;
        // RegisterDelegate( CAMERA , ONAUTOWHITEBALANCESENSITIVITYCHANGE , NEWAWBSENSITIVITYCHANGE ) 
        CAMERA .onAutoWhiteBalanceSensitivityChange  = NEWAWBSENSITIVITYCHANGE; ; 
        __context__.SourceCodeLine = 669;
        // RegisterDelegate( CAMERA , ONAUTOWHITEBALANCEMODECHANGE , NEWAWBMODECHANGE ) 
        CAMERA .onAutoWhiteBalanceModeChange  = NEWAWBMODECHANGE; ; 
        __context__.SourceCodeLine = 670;
        // RegisterDelegate( CAMERA , ONWHITEBALANCEHUECHANGE , NEWWBHUECHANGE ) 
        CAMERA .onWhiteBalanceHueChange  = NEWWBHUECHANGE; ; 
        __context__.SourceCodeLine = 671;
        // RegisterDelegate( CAMERA , ONWHITEBALANCEREDGAINCHANGE , NEWWBREDGAINCHANGE ) 
        CAMERA .onWhiteBalanceRedGainChange  = NEWWBREDGAINCHANGE; ; 
        __context__.SourceCodeLine = 672;
        // RegisterDelegate( CAMERA , ONWHITEBALANCEBLUEGAINCHANGE , NEWWBBLUEGAINCHANGE ) 
        CAMERA .onWhiteBalanceBlueGainChange  = NEWWBBLUEGAINCHANGE; ; 
        __context__.SourceCodeLine = 673;
        // RegisterDelegate( CAMERA , ONAUTOFOCUSCHANGE , NEWAUTOFOCUSCHANGE ) 
        CAMERA .onAutoFocusChange  = NEWAUTOFOCUSCHANGE; ; 
        __context__.SourceCodeLine = 674;
        // RegisterDelegate( CAMERA , ONAUTOFRAMECHANGE , NEWAUTOFRAMECHANGE ) 
        CAMERA .onAutoFrameChange  = NEWAUTOFRAMECHANGE; ; 
        __context__.SourceCodeLine = 676;
        CAMERA . Initialize ( COREID  .ToString(), COMPONENTNAME  .ToString()) ; 
        
        
    }
    catch(Exception e) { ObjectCatchHandler(e); }
    finally { ObjectFinallyHandler(); }
    return __obj__;
    }
    

public override void LogosSplusInitialize()
{
    SocketInfo __socketinfo__ = new SocketInfo( 1, this );
    InitialParametersClass.ResolveHostName = __socketinfo__.ResolveHostName;
    _SplusNVRAM = new SplusNVRAM( this );
    
    TILTUP = new Crestron.Logos.SplusObjects.DigitalInput( TILTUP__DigitalInput__, this );
    m_DigitalInputList.Add( TILTUP__DigitalInput__, TILTUP );
    
    TILTDOWN = new Crestron.Logos.SplusObjects.DigitalInput( TILTDOWN__DigitalInput__, this );
    m_DigitalInputList.Add( TILTDOWN__DigitalInput__, TILTDOWN );
    
    PANLEFT = new Crestron.Logos.SplusObjects.DigitalInput( PANLEFT__DigitalInput__, this );
    m_DigitalInputList.Add( PANLEFT__DigitalInput__, PANLEFT );
    
    PANRIGHT = new Crestron.Logos.SplusObjects.DigitalInput( PANRIGHT__DigitalInput__, this );
    m_DigitalInputList.Add( PANRIGHT__DigitalInput__, PANRIGHT );
    
    ZOOMIN = new Crestron.Logos.SplusObjects.DigitalInput( ZOOMIN__DigitalInput__, this );
    m_DigitalInputList.Add( ZOOMIN__DigitalInput__, ZOOMIN );
    
    ZOOMOUT = new Crestron.Logos.SplusObjects.DigitalInput( ZOOMOUT__DigitalInput__, this );
    m_DigitalInputList.Add( ZOOMOUT__DigitalInput__, ZOOMOUT );
    
    AUTOFOCUS = new Crestron.Logos.SplusObjects.DigitalInput( AUTOFOCUS__DigitalInput__, this );
    m_DigitalInputList.Add( AUTOFOCUS__DigitalInput__, AUTOFOCUS );
    
    FOCUSNEAR = new Crestron.Logos.SplusObjects.DigitalInput( FOCUSNEAR__DigitalInput__, this );
    m_DigitalInputList.Add( FOCUSNEAR__DigitalInput__, FOCUSNEAR );
    
    FOCUSFAR = new Crestron.Logos.SplusObjects.DigitalInput( FOCUSFAR__DigitalInput__, this );
    m_DigitalInputList.Add( FOCUSFAR__DigitalInput__, FOCUSFAR );
    
    RECALLHOME = new Crestron.Logos.SplusObjects.DigitalInput( RECALLHOME__DigitalInput__, this );
    m_DigitalInputList.Add( RECALLHOME__DigitalInput__, RECALLHOME );
    
    SAVEHOME = new Crestron.Logos.SplusObjects.DigitalInput( SAVEHOME__DigitalInput__, this );
    m_DigitalInputList.Add( SAVEHOME__DigitalInput__, SAVEHOME );
    
    PRIVACYON = new Crestron.Logos.SplusObjects.DigitalInput( PRIVACYON__DigitalInput__, this );
    m_DigitalInputList.Add( PRIVACYON__DigitalInput__, PRIVACYON );
    
    PRIVACYOFF = new Crestron.Logos.SplusObjects.DigitalInput( PRIVACYOFF__DigitalInput__, this );
    m_DigitalInputList.Add( PRIVACYOFF__DigitalInput__, PRIVACYOFF );
    
    PRIVACYTOGGLE = new Crestron.Logos.SplusObjects.DigitalInput( PRIVACYTOGGLE__DigitalInput__, this );
    m_DigitalInputList.Add( PRIVACYTOGGLE__DigitalInput__, PRIVACYTOGGLE );
    
    AUTOFRAMEON = new Crestron.Logos.SplusObjects.DigitalInput( AUTOFRAMEON__DigitalInput__, this );
    m_DigitalInputList.Add( AUTOFRAMEON__DigitalInput__, AUTOFRAMEON );
    
    AUTOFRAMEOFF = new Crestron.Logos.SplusObjects.DigitalInput( AUTOFRAMEOFF__DigitalInput__, this );
    m_DigitalInputList.Add( AUTOFRAMEOFF__DigitalInput__, AUTOFRAMEOFF );
    
    AUTOFRAMETOGGLE = new Crestron.Logos.SplusObjects.DigitalInput( AUTOFRAMETOGGLE__DigitalInput__, this );
    m_DigitalInputList.Add( AUTOFRAMETOGGLE__DigitalInput__, AUTOFRAMETOGGLE );
    
    AUTOFOCUSISON = new Crestron.Logos.SplusObjects.DigitalOutput( AUTOFOCUSISON__DigitalOutput__, this );
    m_DigitalOutputList.Add( AUTOFOCUSISON__DigitalOutput__, AUTOFOCUSISON );
    
    PRIVACYISON = new Crestron.Logos.SplusObjects.DigitalOutput( PRIVACYISON__DigitalOutput__, this );
    m_DigitalOutputList.Add( PRIVACYISON__DigitalOutput__, PRIVACYISON );
    
    AUTOFRAMEISON = new Crestron.Logos.SplusObjects.DigitalOutput( AUTOFRAMEISON__DigitalOutput__, this );
    m_DigitalOutputList.Add( AUTOFRAMEISON__DigitalOutput__, AUTOFRAMEISON );
    
    BRIGHTNESS = new Crestron.Logos.SplusObjects.AnalogInput( BRIGHTNESS__AnalogSerialInput__, this );
    m_AnalogInputList.Add( BRIGHTNESS__AnalogSerialInput__, BRIGHTNESS );
    
    SATURATION = new Crestron.Logos.SplusObjects.AnalogInput( SATURATION__AnalogSerialInput__, this );
    m_AnalogInputList.Add( SATURATION__AnalogSerialInput__, SATURATION );
    
    SHARPNESS = new Crestron.Logos.SplusObjects.AnalogInput( SHARPNESS__AnalogSerialInput__, this );
    m_AnalogInputList.Add( SHARPNESS__AnalogSerialInput__, SHARPNESS );
    
    CONTRAST = new Crestron.Logos.SplusObjects.AnalogInput( CONTRAST__AnalogSerialInput__, this );
    m_AnalogInputList.Add( CONTRAST__AnalogSerialInput__, CONTRAST );
    
    EXPOSUREMODE = new Crestron.Logos.SplusObjects.AnalogInput( EXPOSUREMODE__AnalogSerialInput__, this );
    m_AnalogInputList.Add( EXPOSUREMODE__AnalogSerialInput__, EXPOSUREMODE );
    
    IRIS = new Crestron.Logos.SplusObjects.AnalogInput( IRIS__AnalogSerialInput__, this );
    m_AnalogInputList.Add( IRIS__AnalogSerialInput__, IRIS );
    
    SHUTTER = new Crestron.Logos.SplusObjects.AnalogInput( SHUTTER__AnalogSerialInput__, this );
    m_AnalogInputList.Add( SHUTTER__AnalogSerialInput__, SHUTTER );
    
    GAIN = new Crestron.Logos.SplusObjects.AnalogInput( GAIN__AnalogSerialInput__, this );
    m_AnalogInputList.Add( GAIN__AnalogSerialInput__, GAIN );
    
    AUTOWHITEBALANCEMODE = new Crestron.Logos.SplusObjects.AnalogInput( AUTOWHITEBALANCEMODE__AnalogSerialInput__, this );
    m_AnalogInputList.Add( AUTOWHITEBALANCEMODE__AnalogSerialInput__, AUTOWHITEBALANCEMODE );
    
    AUTOWHITEBALANCESENSITIVITY = new Crestron.Logos.SplusObjects.AnalogInput( AUTOWHITEBALANCESENSITIVITY__AnalogSerialInput__, this );
    m_AnalogInputList.Add( AUTOWHITEBALANCESENSITIVITY__AnalogSerialInput__, AUTOWHITEBALANCESENSITIVITY );
    
    WHITEBALANCEHUE = new Crestron.Logos.SplusObjects.AnalogInput( WHITEBALANCEHUE__AnalogSerialInput__, this );
    m_AnalogInputList.Add( WHITEBALANCEHUE__AnalogSerialInput__, WHITEBALANCEHUE );
    
    WHITEBALANCEREDGAIN = new Crestron.Logos.SplusObjects.AnalogInput( WHITEBALANCEREDGAIN__AnalogSerialInput__, this );
    m_AnalogInputList.Add( WHITEBALANCEREDGAIN__AnalogSerialInput__, WHITEBALANCEREDGAIN );
    
    WHITEBALANCEBLUEGAIN = new Crestron.Logos.SplusObjects.AnalogInput( WHITEBALANCEBLUEGAIN__AnalogSerialInput__, this );
    m_AnalogInputList.Add( WHITEBALANCEBLUEGAIN__AnalogSerialInput__, WHITEBALANCEBLUEGAIN );
    
    BRIGHTNESSVALUE = new Crestron.Logos.SplusObjects.AnalogOutput( BRIGHTNESSVALUE__AnalogSerialOutput__, this );
    m_AnalogOutputList.Add( BRIGHTNESSVALUE__AnalogSerialOutput__, BRIGHTNESSVALUE );
    
    SATURATIONVALUE = new Crestron.Logos.SplusObjects.AnalogOutput( SATURATIONVALUE__AnalogSerialOutput__, this );
    m_AnalogOutputList.Add( SATURATIONVALUE__AnalogSerialOutput__, SATURATIONVALUE );
    
    SHARPNESSVALUE = new Crestron.Logos.SplusObjects.AnalogOutput( SHARPNESSVALUE__AnalogSerialOutput__, this );
    m_AnalogOutputList.Add( SHARPNESSVALUE__AnalogSerialOutput__, SHARPNESSVALUE );
    
    CONTRASTVALUE = new Crestron.Logos.SplusObjects.AnalogOutput( CONTRASTVALUE__AnalogSerialOutput__, this );
    m_AnalogOutputList.Add( CONTRASTVALUE__AnalogSerialOutput__, CONTRASTVALUE );
    
    GAINVALUE = new Crestron.Logos.SplusObjects.AnalogOutput( GAINVALUE__AnalogSerialOutput__, this );
    m_AnalogOutputList.Add( GAINVALUE__AnalogSerialOutput__, GAINVALUE );
    
    WHITEBALANCEHUEVALUE = new Crestron.Logos.SplusObjects.AnalogOutput( WHITEBALANCEHUEVALUE__AnalogSerialOutput__, this );
    m_AnalogOutputList.Add( WHITEBALANCEHUEVALUE__AnalogSerialOutput__, WHITEBALANCEHUEVALUE );
    
    WHITEBALANCEREDGAINVALUE = new Crestron.Logos.SplusObjects.AnalogOutput( WHITEBALANCEREDGAINVALUE__AnalogSerialOutput__, this );
    m_AnalogOutputList.Add( WHITEBALANCEREDGAINVALUE__AnalogSerialOutput__, WHITEBALANCEREDGAINVALUE );
    
    WHITEBALANCEBLUEGAINVALUE = new Crestron.Logos.SplusObjects.AnalogOutput( WHITEBALANCEBLUEGAINVALUE__AnalogSerialOutput__, this );
    m_AnalogOutputList.Add( WHITEBALANCEBLUEGAINVALUE__AnalogSerialOutput__, WHITEBALANCEBLUEGAINVALUE );
    
    EXPOSUREMODEVALUE = new Crestron.Logos.SplusObjects.StringOutput( EXPOSUREMODEVALUE__AnalogSerialOutput__, this );
    m_StringOutputList.Add( EXPOSUREMODEVALUE__AnalogSerialOutput__, EXPOSUREMODEVALUE );
    
    IRISVALUE = new Crestron.Logos.SplusObjects.StringOutput( IRISVALUE__AnalogSerialOutput__, this );
    m_StringOutputList.Add( IRISVALUE__AnalogSerialOutput__, IRISVALUE );
    
    SHUTTERVALUE = new Crestron.Logos.SplusObjects.StringOutput( SHUTTERVALUE__AnalogSerialOutput__, this );
    m_StringOutputList.Add( SHUTTERVALUE__AnalogSerialOutput__, SHUTTERVALUE );
    
    AUTOWHITEBALNCEMODEVALUE = new Crestron.Logos.SplusObjects.StringOutput( AUTOWHITEBALNCEMODEVALUE__AnalogSerialOutput__, this );
    m_StringOutputList.Add( AUTOWHITEBALNCEMODEVALUE__AnalogSerialOutput__, AUTOWHITEBALNCEMODEVALUE );
    
    AUTOWHITEBALANCESENSITIVITYVALUE = new Crestron.Logos.SplusObjects.StringOutput( AUTOWHITEBALANCESENSITIVITYVALUE__AnalogSerialOutput__, this );
    m_StringOutputList.Add( AUTOWHITEBALANCESENSITIVITYVALUE__AnalogSerialOutput__, AUTOWHITEBALANCESENSITIVITYVALUE );
    
    COREID = new StringParameter( COREID__Parameter__, this );
    m_ParameterList.Add( COREID__Parameter__, COREID );
    
    COMPONENTNAME = new StringParameter( COMPONENTNAME__Parameter__, this );
    m_ParameterList.Add( COMPONENTNAME__Parameter__, COMPONENTNAME );
    
    
    TILTUP.OnDigitalPush.Add( new InputChangeHandlerWrapper( TILTUP_OnPush_0, false ) );
    TILTUP.OnDigitalRelease.Add( new InputChangeHandlerWrapper( TILTUP_OnRelease_1, false ) );
    TILTDOWN.OnDigitalPush.Add( new InputChangeHandlerWrapper( TILTDOWN_OnPush_2, false ) );
    TILTDOWN.OnDigitalRelease.Add( new InputChangeHandlerWrapper( TILTDOWN_OnRelease_3, false ) );
    PANLEFT.OnDigitalPush.Add( new InputChangeHandlerWrapper( PANLEFT_OnPush_4, false ) );
    PANLEFT.OnDigitalRelease.Add( new InputChangeHandlerWrapper( PANLEFT_OnRelease_5, false ) );
    PANRIGHT.OnDigitalPush.Add( new InputChangeHandlerWrapper( PANRIGHT_OnPush_6, false ) );
    PANRIGHT.OnDigitalRelease.Add( new InputChangeHandlerWrapper( PANRIGHT_OnRelease_7, false ) );
    ZOOMIN.OnDigitalPush.Add( new InputChangeHandlerWrapper( ZOOMIN_OnPush_8, false ) );
    ZOOMIN.OnDigitalRelease.Add( new InputChangeHandlerWrapper( ZOOMIN_OnRelease_9, false ) );
    ZOOMOUT.OnDigitalPush.Add( new InputChangeHandlerWrapper( ZOOMOUT_OnPush_10, false ) );
    AUTOFOCUS.OnDigitalPush.Add( new InputChangeHandlerWrapper( AUTOFOCUS_OnPush_11, false ) );
    FOCUSNEAR.OnDigitalPush.Add( new InputChangeHandlerWrapper( FOCUSNEAR_OnPush_12, false ) );
    FOCUSNEAR.OnDigitalRelease.Add( new InputChangeHandlerWrapper( FOCUSNEAR_OnRelease_13, false ) );
    FOCUSFAR.OnDigitalPush.Add( new InputChangeHandlerWrapper( FOCUSFAR_OnPush_14, false ) );
    FOCUSFAR.OnDigitalRelease.Add( new InputChangeHandlerWrapper( FOCUSFAR_OnRelease_15, false ) );
    ZOOMOUT.OnDigitalRelease.Add( new InputChangeHandlerWrapper( ZOOMOUT_OnRelease_16, false ) );
    RECALLHOME.OnDigitalPush.Add( new InputChangeHandlerWrapper( RECALLHOME_OnPush_17, false ) );
    SAVEHOME.OnDigitalPush.Add( new InputChangeHandlerWrapper( SAVEHOME_OnPush_18, false ) );
    PRIVACYON.OnDigitalPush.Add( new InputChangeHandlerWrapper( PRIVACYON_OnPush_19, false ) );
    PRIVACYOFF.OnDigitalPush.Add( new InputChangeHandlerWrapper( PRIVACYOFF_OnPush_20, false ) );
    PRIVACYTOGGLE.OnDigitalPush.Add( new InputChangeHandlerWrapper( PRIVACYTOGGLE_OnPush_21, false ) );
    AUTOFRAMEON.OnDigitalPush.Add( new InputChangeHandlerWrapper( AUTOFRAMEON_OnPush_22, false ) );
    AUTOFRAMEOFF.OnDigitalPush.Add( new InputChangeHandlerWrapper( AUTOFRAMEOFF_OnPush_23, false ) );
    AUTOFRAMETOGGLE.OnDigitalPush.Add( new InputChangeHandlerWrapper( AUTOFRAMETOGGLE_OnPush_24, false ) );
    BRIGHTNESS.OnAnalogChange.Add( new InputChangeHandlerWrapper( BRIGHTNESS_OnChange_25, true ) );
    SATURATION.OnAnalogChange.Add( new InputChangeHandlerWrapper( SATURATION_OnChange_26, true ) );
    SHARPNESS.OnAnalogChange.Add( new InputChangeHandlerWrapper( SHARPNESS_OnChange_27, true ) );
    CONTRAST.OnAnalogChange.Add( new InputChangeHandlerWrapper( CONTRAST_OnChange_28, true ) );
    EXPOSUREMODE.OnAnalogChange.Add( new InputChangeHandlerWrapper( EXPOSUREMODE_OnChange_29, true ) );
    IRIS.OnAnalogChange.Add( new InputChangeHandlerWrapper( IRIS_OnChange_30, true ) );
    SHUTTER.OnAnalogChange.Add( new InputChangeHandlerWrapper( SHUTTER_OnChange_31, true ) );
    GAIN.OnAnalogChange.Add( new InputChangeHandlerWrapper( GAIN_OnChange_32, true ) );
    AUTOWHITEBALANCEMODE.OnAnalogChange.Add( new InputChangeHandlerWrapper( AUTOWHITEBALANCEMODE_OnChange_33, true ) );
    AUTOWHITEBALANCESENSITIVITY.OnAnalogChange.Add( new InputChangeHandlerWrapper( AUTOWHITEBALANCESENSITIVITY_OnChange_34, true ) );
    WHITEBALANCEHUE.OnAnalogChange.Add( new InputChangeHandlerWrapper( WHITEBALANCEHUE_OnChange_35, true ) );
    WHITEBALANCEREDGAIN.OnAnalogChange.Add( new InputChangeHandlerWrapper( WHITEBALANCEREDGAIN_OnChange_36, true ) );
    WHITEBALANCEBLUEGAIN.OnAnalogChange.Add( new InputChangeHandlerWrapper( WHITEBALANCEBLUEGAIN_OnChange_37, true ) );
    
    _SplusNVRAM.PopulateCustomAttributeList( true );
    
    NVRAM = _SplusNVRAM;
    
}

public override void LogosSimplSharpInitialize()
{
    CAMERA  = new QscQsys.NamedComponents.QsysCamera();
    
    
}

public UserModuleClass_QSYS_CAMERA ( string InstanceName, string ReferenceID, Crestron.Logos.SplusObjects.CrestronStringEncoding nEncodingType ) : base( InstanceName, ReferenceID, nEncodingType ) {}




const uint TILTUP__DigitalInput__ = 0;
const uint TILTDOWN__DigitalInput__ = 1;
const uint PANLEFT__DigitalInput__ = 2;
const uint PANRIGHT__DigitalInput__ = 3;
const uint ZOOMIN__DigitalInput__ = 4;
const uint ZOOMOUT__DigitalInput__ = 5;
const uint AUTOFOCUS__DigitalInput__ = 6;
const uint FOCUSNEAR__DigitalInput__ = 7;
const uint FOCUSFAR__DigitalInput__ = 8;
const uint RECALLHOME__DigitalInput__ = 9;
const uint SAVEHOME__DigitalInput__ = 10;
const uint PRIVACYON__DigitalInput__ = 11;
const uint PRIVACYOFF__DigitalInput__ = 12;
const uint PRIVACYTOGGLE__DigitalInput__ = 13;
const uint AUTOFRAMEON__DigitalInput__ = 14;
const uint AUTOFRAMEOFF__DigitalInput__ = 15;
const uint AUTOFRAMETOGGLE__DigitalInput__ = 16;
const uint BRIGHTNESS__AnalogSerialInput__ = 0;
const uint SATURATION__AnalogSerialInput__ = 1;
const uint SHARPNESS__AnalogSerialInput__ = 2;
const uint CONTRAST__AnalogSerialInput__ = 3;
const uint EXPOSUREMODE__AnalogSerialInput__ = 4;
const uint IRIS__AnalogSerialInput__ = 5;
const uint SHUTTER__AnalogSerialInput__ = 6;
const uint GAIN__AnalogSerialInput__ = 7;
const uint AUTOWHITEBALANCEMODE__AnalogSerialInput__ = 8;
const uint AUTOWHITEBALANCESENSITIVITY__AnalogSerialInput__ = 9;
const uint WHITEBALANCEHUE__AnalogSerialInput__ = 10;
const uint WHITEBALANCEREDGAIN__AnalogSerialInput__ = 11;
const uint WHITEBALANCEBLUEGAIN__AnalogSerialInput__ = 12;
const uint AUTOFOCUSISON__DigitalOutput__ = 0;
const uint PRIVACYISON__DigitalOutput__ = 1;
const uint AUTOFRAMEISON__DigitalOutput__ = 2;
const uint BRIGHTNESSVALUE__AnalogSerialOutput__ = 0;
const uint SATURATIONVALUE__AnalogSerialOutput__ = 1;
const uint SHARPNESSVALUE__AnalogSerialOutput__ = 2;
const uint CONTRASTVALUE__AnalogSerialOutput__ = 3;
const uint EXPOSUREMODEVALUE__AnalogSerialOutput__ = 4;
const uint IRISVALUE__AnalogSerialOutput__ = 5;
const uint SHUTTERVALUE__AnalogSerialOutput__ = 6;
const uint GAINVALUE__AnalogSerialOutput__ = 7;
const uint AUTOWHITEBALNCEMODEVALUE__AnalogSerialOutput__ = 8;
const uint AUTOWHITEBALANCESENSITIVITYVALUE__AnalogSerialOutput__ = 9;
const uint WHITEBALANCEHUEVALUE__AnalogSerialOutput__ = 10;
const uint WHITEBALANCEREDGAINVALUE__AnalogSerialOutput__ = 11;
const uint WHITEBALANCEBLUEGAINVALUE__AnalogSerialOutput__ = 12;
const uint COREID__Parameter__ = 10;
const uint COMPONENTNAME__Parameter__ = 11;

[SplusStructAttribute(-1, true, false)]
public class SplusNVRAM : SplusStructureBase
{

    public SplusNVRAM( SplusObject __caller__ ) : base( __caller__ ) {}
    
    
}

SplusNVRAM _SplusNVRAM = null;

public class __CEvent__ : CEvent
{
    public __CEvent__() {}
    public void Close() { base.Close(); }
    public int Reset() { return base.Reset() ? 1 : 0; }
    public int Set() { return base.Set() ? 1 : 0; }
    public int Wait( int timeOutInMs ) { return base.Wait( timeOutInMs ) ? 1 : 0; }
}
public class __CMutex__ : CMutex
{
    public __CMutex__() {}
    public void Close() { base.Close(); }
    public void ReleaseMutex() { base.ReleaseMutex(); }
    public int WaitForMutex() { return base.WaitForMutex() ? 1 : 0; }
}
 public int IsNull( object obj ){ return (obj == null) ? 1 : 0; }
}


}
