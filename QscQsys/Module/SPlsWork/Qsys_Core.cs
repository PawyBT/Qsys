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
using QscQsys.ModuleFramework.Events;
using QscQsys.Intermediaries;
using QscQsys.Communications;
using JetBrains.Annotations;
using QscQsys;
using QscQsys.NamedComponents;
using QscQsys.ModuleFramework.Logging;
using QscQsys.Communications.Sockets;
using QscQsys.Utils;
using QscQsys.NamedComponents.GenericComponentControl;
using QscQsys.NamedControls;

namespace UserModule_QSYS_CORE
{
    public class UserModuleClass_QSYS_CORE : SplusObject
    {
        static CCriticalSection g_criticalSection = new CCriticalSection();
        
        
        Crestron.Logos.SplusObjects.DigitalInput INITIALIZE;
        Crestron.Logos.SplusObjects.DigitalInput USEEXTERNALCONNECTION;
        Crestron.Logos.SplusObjects.AnalogInput DEBUGMODE;
        Crestron.Logos.SplusObjects.AnalogInput PORT;
        Crestron.Logos.SplusObjects.StringInput PRIMARYIPADDRESS;
        Crestron.Logos.SplusObjects.StringInput BACKUPIPADDRESS;
        Crestron.Logos.SplusObjects.StringInput USERNAME;
        Crestron.Logos.SplusObjects.StringInput PASSWORD;
        Crestron.Logos.SplusObjects.BufferInput RESPONSE;
        Crestron.Logos.SplusObjects.DigitalOutput ISINITIALIZED;
        Crestron.Logos.SplusObjects.DigitalOutput PRIMARYISCONNECTED;
        Crestron.Logos.SplusObjects.DigitalOutput BACKUPISCONNECTED;
        Crestron.Logos.SplusObjects.DigitalOutput PRIMARYISACTIVE;
        Crestron.Logos.SplusObjects.DigitalOutput BACKUPISACTIVE;
        Crestron.Logos.SplusObjects.DigitalOutput ISLOGGEDIN;
        Crestron.Logos.SplusObjects.DigitalOutput ISREDUNDANT;
        Crestron.Logos.SplusObjects.DigitalOutput ISEMULATOR;
        Crestron.Logos.SplusObjects.StringOutput DESIGNNAME;
        Crestron.Logos.SplusObjects.StringOutput COMMAND;
        StringParameter DEFAULT_PRIMARYIPADDRESS;
        StringParameter DEFAULT_BACKUPIPADDRESS;
        UShortParameter DEFAULT_PORT;
        StringParameter DEFAULT_USERNAME;
        StringParameter DEFAULT_PASSWORD;
        StringParameter COREID;
        CrestronString _PRIMARYIPA;
        CrestronString _BACKUPIPA;
        CrestronString _USERNAME;
        CrestronString _PASSWORD;
        ushort _WAITTILLSTART = 0;
        ushort _ALLOWPROPS = 0;
        ushort _PORT = 0;
        QscQsys.QsysCore PROCESSOR;
        object INITIALIZE_OnPush_0 ( Object __EventInfo__ )
        
            { 
            Crestron.Logos.SplusObjects.SignalEventArgs __SignalEventArg__ = (Crestron.Logos.SplusObjects.SignalEventArgs)__EventInfo__;
            try
            {
                SplusExecutionContext __context__ = SplusThreadStartCode(__SignalEventArg__);
                
                __context__.SourceCodeLine = 31;
                while ( Functions.TestForTrue  ( ( Functions.Not( _WAITTILLSTART ))  ) ) 
                    {
                    __context__.SourceCodeLine = 31;
                    ; 
                    __context__.SourceCodeLine = 31;
                    }
                
                __context__.SourceCodeLine = 33;
                PROCESSOR . Initialize ( COREID  .ToString(), _PRIMARYIPA .ToString(), _BACKUPIPA .ToString(), (ushort)( _PORT ), _USERNAME .ToString(), _PASSWORD .ToString(), (ushort)( USEEXTERNALCONNECTION  .Value )) ; 
                
                
            }
            catch(Exception e) { ObjectCatchHandler(e); }
            finally { ObjectFinallyHandler( __SignalEventArg__ ); }
            return this;
            
        }
        
    object DEBUGMODE_OnChange_1 ( Object __EventInfo__ )
    
        { 
        Crestron.Logos.SplusObjects.SignalEventArgs __SignalEventArg__ = (Crestron.Logos.SplusObjects.SignalEventArgs)__EventInfo__;
        try
        {
            SplusExecutionContext __context__ = SplusThreadStartCode(__SignalEventArg__);
            
            __context__.SourceCodeLine = 38;
            PROCESSOR . Debug ( (ushort)( DEBUGMODE  .UshortValue )) ; 
            
            
        }
        catch(Exception e) { ObjectCatchHandler(e); }
        finally { ObjectFinallyHandler( __SignalEventArg__ ); }
        return this;
        
    }
    
object PRIMARYIPADDRESS_OnChange_2 ( Object __EventInfo__ )

    { 
    Crestron.Logos.SplusObjects.SignalEventArgs __SignalEventArg__ = (Crestron.Logos.SplusObjects.SignalEventArgs)__EventInfo__;
    try
    {
        SplusExecutionContext __context__ = SplusThreadStartCode(__SignalEventArg__);
        
        __context__.SourceCodeLine = 43;
        while ( Functions.TestForTrue  ( ( Functions.Not( _ALLOWPROPS ))  ) ) 
            {
            __context__.SourceCodeLine = 43;
            ; 
            __context__.SourceCodeLine = 43;
            }
        
        __context__.SourceCodeLine = 45;
        while ( Functions.TestForTrue  ( ( Functions.BoolToInt (_PRIMARYIPA != PRIMARYIPADDRESS))  ) ) 
            { 
            __context__.SourceCodeLine = 47;
            _PRIMARYIPA  .UpdateValue ( PRIMARYIPADDRESS  ) ; 
            __context__.SourceCodeLine = 48;
            if ( Functions.TestForTrue  ( ( _WAITTILLSTART)  ) ) 
                { 
                __context__.SourceCodeLine = 50;
                PROCESSOR . PrimaryHost  =  ( _PRIMARYIPA  )  .ToString() ; 
                } 
            
            __context__.SourceCodeLine = 45;
            } 
        
        
        
    }
    catch(Exception e) { ObjectCatchHandler(e); }
    finally { ObjectFinallyHandler( __SignalEventArg__ ); }
    return this;
    
}

object BACKUPIPADDRESS_OnChange_3 ( Object __EventInfo__ )

    { 
    Crestron.Logos.SplusObjects.SignalEventArgs __SignalEventArg__ = (Crestron.Logos.SplusObjects.SignalEventArgs)__EventInfo__;
    try
    {
        SplusExecutionContext __context__ = SplusThreadStartCode(__SignalEventArg__);
        
        __context__.SourceCodeLine = 57;
        while ( Functions.TestForTrue  ( ( Functions.Not( _ALLOWPROPS ))  ) ) 
            {
            __context__.SourceCodeLine = 57;
            ; 
            __context__.SourceCodeLine = 57;
            }
        
        __context__.SourceCodeLine = 59;
        while ( Functions.TestForTrue  ( ( Functions.BoolToInt (_BACKUPIPA != BACKUPIPADDRESS))  ) ) 
            { 
            __context__.SourceCodeLine = 61;
            _BACKUPIPA  .UpdateValue ( BACKUPIPADDRESS  ) ; 
            __context__.SourceCodeLine = 62;
            if ( Functions.TestForTrue  ( ( _WAITTILLSTART)  ) ) 
                { 
                __context__.SourceCodeLine = 64;
                PROCESSOR . BackupHost  =  ( _BACKUPIPA  )  .ToString() ; 
                } 
            
            __context__.SourceCodeLine = 59;
            } 
        
        
        
    }
    catch(Exception e) { ObjectCatchHandler(e); }
    finally { ObjectFinallyHandler( __SignalEventArg__ ); }
    return this;
    
}

object USERNAME_OnChange_4 ( Object __EventInfo__ )

    { 
    Crestron.Logos.SplusObjects.SignalEventArgs __SignalEventArg__ = (Crestron.Logos.SplusObjects.SignalEventArgs)__EventInfo__;
    try
    {
        SplusExecutionContext __context__ = SplusThreadStartCode(__SignalEventArg__);
        
        __context__.SourceCodeLine = 71;
        while ( Functions.TestForTrue  ( ( Functions.Not( _ALLOWPROPS ))  ) ) 
            {
            __context__.SourceCodeLine = 71;
            ; 
            __context__.SourceCodeLine = 71;
            }
        
        __context__.SourceCodeLine = 73;
        while ( Functions.TestForTrue  ( ( Functions.BoolToInt (_USERNAME != USERNAME))  ) ) 
            { 
            __context__.SourceCodeLine = 75;
            _USERNAME  .UpdateValue ( USERNAME  ) ; 
            __context__.SourceCodeLine = 76;
            if ( Functions.TestForTrue  ( ( _WAITTILLSTART)  ) ) 
                { 
                __context__.SourceCodeLine = 78;
                PROCESSOR . Username  =  ( _USERNAME  )  .ToString() ; 
                } 
            
            __context__.SourceCodeLine = 73;
            } 
        
        
        
    }
    catch(Exception e) { ObjectCatchHandler(e); }
    finally { ObjectFinallyHandler( __SignalEventArg__ ); }
    return this;
    
}

object PASSWORD_OnChange_5 ( Object __EventInfo__ )

    { 
    Crestron.Logos.SplusObjects.SignalEventArgs __SignalEventArg__ = (Crestron.Logos.SplusObjects.SignalEventArgs)__EventInfo__;
    try
    {
        SplusExecutionContext __context__ = SplusThreadStartCode(__SignalEventArg__);
        
        __context__.SourceCodeLine = 85;
        while ( Functions.TestForTrue  ( ( Functions.Not( _ALLOWPROPS ))  ) ) 
            {
            __context__.SourceCodeLine = 85;
            ; 
            __context__.SourceCodeLine = 85;
            }
        
        __context__.SourceCodeLine = 87;
        while ( Functions.TestForTrue  ( ( Functions.BoolToInt (_PASSWORD != PASSWORD))  ) ) 
            { 
            __context__.SourceCodeLine = 89;
            _PASSWORD  .UpdateValue ( PASSWORD  ) ; 
            __context__.SourceCodeLine = 90;
            if ( Functions.TestForTrue  ( ( _WAITTILLSTART)  ) ) 
                { 
                __context__.SourceCodeLine = 92;
                PROCESSOR . Password  =  ( _PASSWORD  )  .ToString() ; 
                } 
            
            __context__.SourceCodeLine = 87;
            } 
        
        
        
    }
    catch(Exception e) { ObjectCatchHandler(e); }
    finally { ObjectFinallyHandler( __SignalEventArg__ ); }
    return this;
    
}

object PORT_OnChange_6 ( Object __EventInfo__ )

    { 
    Crestron.Logos.SplusObjects.SignalEventArgs __SignalEventArg__ = (Crestron.Logos.SplusObjects.SignalEventArgs)__EventInfo__;
    try
    {
        SplusExecutionContext __context__ = SplusThreadStartCode(__SignalEventArg__);
        
        __context__.SourceCodeLine = 99;
        while ( Functions.TestForTrue  ( ( Functions.Not( _ALLOWPROPS ))  ) ) 
            {
            __context__.SourceCodeLine = 99;
            ; 
            __context__.SourceCodeLine = 99;
            }
        
        __context__.SourceCodeLine = 101;
        while ( Functions.TestForTrue  ( ( Functions.BoolToInt (_PORT != PORT  .UshortValue))  ) ) 
            { 
            __context__.SourceCodeLine = 103;
            _PORT = (ushort) ( PORT  .UshortValue ) ; 
            __context__.SourceCodeLine = 104;
            if ( Functions.TestForTrue  ( ( _WAITTILLSTART)  ) ) 
                { 
                __context__.SourceCodeLine = 106;
                PROCESSOR . Port = (ushort) ( _PORT ) ; 
                } 
            
            __context__.SourceCodeLine = 101;
            } 
        
        
        
    }
    catch(Exception e) { ObjectCatchHandler(e); }
    finally { ObjectFinallyHandler( __SignalEventArg__ ); }
    return this;
    
}

public void NEWISREGISTERED ( SimplSharpString ID , ushort VALUE ) 
    { 
    try
    {
        SplusExecutionContext __context__ = SplusSimplSharpDelegateThreadStartCode();
        
        __context__.SourceCodeLine = 113;
        ISINITIALIZED  .Value = (ushort) ( VALUE ) ; 
        
        
    }
    finally { ObjectFinallyHandler(); }
    }
    
public void NEWPRIMARYISCONNECTED ( SimplSharpString ID , ushort VALUE ) 
    { 
    try
    {
        SplusExecutionContext __context__ = SplusSimplSharpDelegateThreadStartCode();
        
        __context__.SourceCodeLine = 118;
        PRIMARYISCONNECTED  .Value = (ushort) ( VALUE ) ; 
        
        
    }
    finally { ObjectFinallyHandler(); }
    }
    
public void NEWBACKUPISCONNECTED ( SimplSharpString ID , ushort VALUE ) 
    { 
    try
    {
        SplusExecutionContext __context__ = SplusSimplSharpDelegateThreadStartCode();
        
        __context__.SourceCodeLine = 123;
        BACKUPISCONNECTED  .Value = (ushort) ( VALUE ) ; 
        
        
    }
    finally { ObjectFinallyHandler(); }
    }
    
public void NEWCORESTATUS ( SimplSharpString ID , SimplSharpString DNAME , ushort REDUNDANT , ushort EMULATOR ) 
    { 
    try
    {
        SplusExecutionContext __context__ = SplusSimplSharpDelegateThreadStartCode();
        
        __context__.SourceCodeLine = 128;
        DESIGNNAME  .UpdateValue ( DNAME  .ToString()  ) ; 
        __context__.SourceCodeLine = 129;
        ISREDUNDANT  .Value = (ushort) ( REDUNDANT ) ; 
        __context__.SourceCodeLine = 130;
        ISEMULATOR  .Value = (ushort) ( EMULATOR ) ; 
        
        
    }
    finally { ObjectFinallyHandler(); }
    }
    
public void NEWISLOGGEDIN ( SimplSharpString ID , ushort STATUS ) 
    { 
    try
    {
        SplusExecutionContext __context__ = SplusSimplSharpDelegateThreadStartCode();
        
        __context__.SourceCodeLine = 135;
        ISLOGGEDIN  .Value = (ushort) ( STATUS ) ; 
        
        
    }
    finally { ObjectFinallyHandler(); }
    }
    
public void NEWSENDINGCOMMAND ( SimplSharpString ID , SimplSharpString COMM ) 
    { 
    CrestronString TX;
    TX  = new CrestronString( Crestron.Logos.SplusObjects.CrestronStringEncoding.eEncodingASCII, 65534, this );
    
    try
    {
        SplusExecutionContext __context__ = SplusSimplSharpDelegateThreadStartCode();
        
        __context__.SourceCodeLine = 142;
        TX  =  ( COMM  .ToString()  )  .ToString() ; 
        __context__.SourceCodeLine = 143;
        COMMAND  .UpdateValue ( TX  ) ; 
        
        
    }
    finally { ObjectFinallyHandler(); }
    }
    
public void NEWPRIMARYISACTIVE ( ) 
    { 
    try
    {
        SplusExecutionContext __context__ = SplusSimplSharpDelegateThreadStartCode();
        
        __context__.SourceCodeLine = 148;
        BACKUPISACTIVE  .Value = (ushort) ( 0 ) ; 
        __context__.SourceCodeLine = 149;
        PRIMARYISACTIVE  .Value = (ushort) ( 1 ) ; 
        
        
    }
    finally { ObjectFinallyHandler(); }
    }
    
public void NEWBACKUPISACTIVE ( ) 
    { 
    try
    {
        SplusExecutionContext __context__ = SplusSimplSharpDelegateThreadStartCode();
        
        __context__.SourceCodeLine = 154;
        PRIMARYISACTIVE  .Value = (ushort) ( 0 ) ; 
        __context__.SourceCodeLine = 155;
        BACKUPISACTIVE  .Value = (ushort) ( 1 ) ; 
        
        
    }
    finally { ObjectFinallyHandler(); }
    }
    
object RXGATHERHANDLER ( Object __EventInfo__ ) 
    { 
    GatherEventArgs E = (GatherEventArgs)__EventInfo__;
    try
    {
        SplusExecutionContext __context__ = SplusSimplSharpDelegateThreadStartCode();
        
        __context__.SourceCodeLine = 160;
        try 
            { 
            __context__.SourceCodeLine = 162;
            if ( Functions.TestForTrue  ( ( Functions.BoolToInt (E.Results == 0))  ) ) 
                { 
                __context__.SourceCodeLine = 164;
                PROCESSOR . NewExternalResponse ( E.RxString .ToString()) ; 
                } 
            
            } 
        
        catch (Exception __splus_exception__)
            { 
            SimplPlusException __splus_exceptionobj__ = new SimplPlusException(__splus_exception__, this );
            
            __context__.SourceCodeLine = 169;
            GenerateUserError ( "RxGatherHandler Exception: {0}\r\n", Functions.GetExceptionMessage (  __splus_exceptionobj__ ) ) ; 
            
            }
            
            __context__.SourceCodeLine = 171;
            Functions.RearmGatherAsync ( E .  Input ) ; 
            
            
        }
        finally { ObjectFinallyHandler(); E.Input.SetCanSpawnEvent(); }
        return this;
        }
        
    public override object FunctionMain (  object __obj__ ) 
        { 
        try
        {
            SplusExecutionContext __context__ = SplusFunctionMainStartCode();
            
            __context__.SourceCodeLine = 176;
            WaitForInitializationComplete ( ) ; 
            __context__.SourceCodeLine = 178;
            _PORT = (ushort) ( DEFAULT_PORT  .Value ) ; 
            __context__.SourceCodeLine = 179;
            _PRIMARYIPA  .UpdateValue ( DEFAULT_PRIMARYIPADDRESS  ) ; 
            __context__.SourceCodeLine = 180;
            _BACKUPIPA  .UpdateValue ( DEFAULT_BACKUPIPADDRESS  ) ; 
            __context__.SourceCodeLine = 181;
            _USERNAME  .UpdateValue ( DEFAULT_USERNAME  ) ; 
            __context__.SourceCodeLine = 182;
            _PASSWORD  .UpdateValue ( DEFAULT_PASSWORD  ) ; 
            __context__.SourceCodeLine = 184;
            if ( Functions.TestForTrue  ( ( Functions.BoolToInt (Functions.GatherAsync( "\u0000" , RESPONSE , RXGATHERHANDLER , 500 ) == Functions.ToSignedLongInteger( -( 1 ) )))  ) ) 
                { 
                } 
            
            __context__.SourceCodeLine = 188;
            // RegisterDelegate( PROCESSOR , ONISREGISTERED , NEWISREGISTERED ) 
            PROCESSOR .OnIsRegistered  = NEWISREGISTERED; ; 
            __context__.SourceCodeLine = 189;
            // RegisterDelegate( PROCESSOR , ONPRIMARYISCONNECTED , NEWPRIMARYISCONNECTED ) 
            PROCESSOR .OnPrimaryIsConnected  = NEWPRIMARYISCONNECTED; ; 
            __context__.SourceCodeLine = 190;
            // RegisterDelegate( PROCESSOR , ONBACKUPISCONNECTED , NEWBACKUPISCONNECTED ) 
            PROCESSOR .OnBackupIsConnected  = NEWBACKUPISCONNECTED; ; 
            __context__.SourceCodeLine = 191;
            // RegisterDelegate( PROCESSOR , ONNEWCORESTATUS , NEWCORESTATUS ) 
            PROCESSOR .OnNewCoreStatus  = NEWCORESTATUS; ; 
            __context__.SourceCodeLine = 192;
            // RegisterDelegate( PROCESSOR , ONPRIMARYISACTIVE , NEWPRIMARYISACTIVE ) 
            PROCESSOR .OnPrimaryIsActive  = NEWPRIMARYISACTIVE; ; 
            __context__.SourceCodeLine = 193;
            // RegisterDelegate( PROCESSOR , ONBACKUPISACTIVE , NEWBACKUPISACTIVE ) 
            PROCESSOR .OnBackupIsActive  = NEWBACKUPISACTIVE; ; 
            __context__.SourceCodeLine = 194;
            // RegisterDelegate( PROCESSOR , ONISLOGGEDIN , NEWISLOGGEDIN ) 
            PROCESSOR .OnIsLoggedIn  = NEWISLOGGEDIN; ; 
            __context__.SourceCodeLine = 195;
            // RegisterDelegate( PROCESSOR , ONSENDINGCOMMAND , NEWSENDINGCOMMAND ) 
            PROCESSOR .OnSendingCommand  = NEWSENDINGCOMMAND; ; 
            __context__.SourceCodeLine = 197;
            _ALLOWPROPS = (ushort) ( 1 ) ; 
            __context__.SourceCodeLine = 200;
            Functions.Delay (  (int) ( 1000 ) ) ; 
            __context__.SourceCodeLine = 201;
            _WAITTILLSTART = (ushort) ( 1 ) ; 
            
            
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
        _PRIMARYIPA  = new CrestronString( Crestron.Logos.SplusObjects.CrestronStringEncoding.eEncodingASCII, 255, this );
        _BACKUPIPA  = new CrestronString( Crestron.Logos.SplusObjects.CrestronStringEncoding.eEncodingASCII, 255, this );
        _USERNAME  = new CrestronString( Crestron.Logos.SplusObjects.CrestronStringEncoding.eEncodingASCII, 100, this );
        _PASSWORD  = new CrestronString( Crestron.Logos.SplusObjects.CrestronStringEncoding.eEncodingASCII, 100, this );
        
        INITIALIZE = new Crestron.Logos.SplusObjects.DigitalInput( INITIALIZE__DigitalInput__, this );
        m_DigitalInputList.Add( INITIALIZE__DigitalInput__, INITIALIZE );
        
        USEEXTERNALCONNECTION = new Crestron.Logos.SplusObjects.DigitalInput( USEEXTERNALCONNECTION__DigitalInput__, this );
        m_DigitalInputList.Add( USEEXTERNALCONNECTION__DigitalInput__, USEEXTERNALCONNECTION );
        
        ISINITIALIZED = new Crestron.Logos.SplusObjects.DigitalOutput( ISINITIALIZED__DigitalOutput__, this );
        m_DigitalOutputList.Add( ISINITIALIZED__DigitalOutput__, ISINITIALIZED );
        
        PRIMARYISCONNECTED = new Crestron.Logos.SplusObjects.DigitalOutput( PRIMARYISCONNECTED__DigitalOutput__, this );
        m_DigitalOutputList.Add( PRIMARYISCONNECTED__DigitalOutput__, PRIMARYISCONNECTED );
        
        BACKUPISCONNECTED = new Crestron.Logos.SplusObjects.DigitalOutput( BACKUPISCONNECTED__DigitalOutput__, this );
        m_DigitalOutputList.Add( BACKUPISCONNECTED__DigitalOutput__, BACKUPISCONNECTED );
        
        PRIMARYISACTIVE = new Crestron.Logos.SplusObjects.DigitalOutput( PRIMARYISACTIVE__DigitalOutput__, this );
        m_DigitalOutputList.Add( PRIMARYISACTIVE__DigitalOutput__, PRIMARYISACTIVE );
        
        BACKUPISACTIVE = new Crestron.Logos.SplusObjects.DigitalOutput( BACKUPISACTIVE__DigitalOutput__, this );
        m_DigitalOutputList.Add( BACKUPISACTIVE__DigitalOutput__, BACKUPISACTIVE );
        
        ISLOGGEDIN = new Crestron.Logos.SplusObjects.DigitalOutput( ISLOGGEDIN__DigitalOutput__, this );
        m_DigitalOutputList.Add( ISLOGGEDIN__DigitalOutput__, ISLOGGEDIN );
        
        ISREDUNDANT = new Crestron.Logos.SplusObjects.DigitalOutput( ISREDUNDANT__DigitalOutput__, this );
        m_DigitalOutputList.Add( ISREDUNDANT__DigitalOutput__, ISREDUNDANT );
        
        ISEMULATOR = new Crestron.Logos.SplusObjects.DigitalOutput( ISEMULATOR__DigitalOutput__, this );
        m_DigitalOutputList.Add( ISEMULATOR__DigitalOutput__, ISEMULATOR );
        
        DEBUGMODE = new Crestron.Logos.SplusObjects.AnalogInput( DEBUGMODE__AnalogSerialInput__, this );
        m_AnalogInputList.Add( DEBUGMODE__AnalogSerialInput__, DEBUGMODE );
        
        PORT = new Crestron.Logos.SplusObjects.AnalogInput( PORT__AnalogSerialInput__, this );
        m_AnalogInputList.Add( PORT__AnalogSerialInput__, PORT );
        
        PRIMARYIPADDRESS = new Crestron.Logos.SplusObjects.StringInput( PRIMARYIPADDRESS__AnalogSerialInput__, 255, this );
        m_StringInputList.Add( PRIMARYIPADDRESS__AnalogSerialInput__, PRIMARYIPADDRESS );
        
        BACKUPIPADDRESS = new Crestron.Logos.SplusObjects.StringInput( BACKUPIPADDRESS__AnalogSerialInput__, 255, this );
        m_StringInputList.Add( BACKUPIPADDRESS__AnalogSerialInput__, BACKUPIPADDRESS );
        
        USERNAME = new Crestron.Logos.SplusObjects.StringInput( USERNAME__AnalogSerialInput__, 100, this );
        m_StringInputList.Add( USERNAME__AnalogSerialInput__, USERNAME );
        
        PASSWORD = new Crestron.Logos.SplusObjects.StringInput( PASSWORD__AnalogSerialInput__, 100, this );
        m_StringInputList.Add( PASSWORD__AnalogSerialInput__, PASSWORD );
        
        DESIGNNAME = new Crestron.Logos.SplusObjects.StringOutput( DESIGNNAME__AnalogSerialOutput__, this );
        m_StringOutputList.Add( DESIGNNAME__AnalogSerialOutput__, DESIGNNAME );
        
        COMMAND = new Crestron.Logos.SplusObjects.StringOutput( COMMAND__AnalogSerialOutput__, this );
        m_StringOutputList.Add( COMMAND__AnalogSerialOutput__, COMMAND );
        
        RESPONSE = new Crestron.Logos.SplusObjects.BufferInput( RESPONSE__AnalogSerialInput__, 65534, this );
        m_StringInputList.Add( RESPONSE__AnalogSerialInput__, RESPONSE );
        
        DEFAULT_PORT = new UShortParameter( DEFAULT_PORT__Parameter__, this );
        m_ParameterList.Add( DEFAULT_PORT__Parameter__, DEFAULT_PORT );
        
        DEFAULT_PRIMARYIPADDRESS = new StringParameter( DEFAULT_PRIMARYIPADDRESS__Parameter__, this );
        m_ParameterList.Add( DEFAULT_PRIMARYIPADDRESS__Parameter__, DEFAULT_PRIMARYIPADDRESS );
        
        DEFAULT_BACKUPIPADDRESS = new StringParameter( DEFAULT_BACKUPIPADDRESS__Parameter__, this );
        m_ParameterList.Add( DEFAULT_BACKUPIPADDRESS__Parameter__, DEFAULT_BACKUPIPADDRESS );
        
        DEFAULT_USERNAME = new StringParameter( DEFAULT_USERNAME__Parameter__, this );
        m_ParameterList.Add( DEFAULT_USERNAME__Parameter__, DEFAULT_USERNAME );
        
        DEFAULT_PASSWORD = new StringParameter( DEFAULT_PASSWORD__Parameter__, this );
        m_ParameterList.Add( DEFAULT_PASSWORD__Parameter__, DEFAULT_PASSWORD );
        
        COREID = new StringParameter( COREID__Parameter__, this );
        m_ParameterList.Add( COREID__Parameter__, COREID );
        
        
        INITIALIZE.OnDigitalPush.Add( new InputChangeHandlerWrapper( INITIALIZE_OnPush_0, true ) );
        DEBUGMODE.OnAnalogChange.Add( new InputChangeHandlerWrapper( DEBUGMODE_OnChange_1, false ) );
        PRIMARYIPADDRESS.OnSerialChange.Add( new InputChangeHandlerWrapper( PRIMARYIPADDRESS_OnChange_2, true ) );
        BACKUPIPADDRESS.OnSerialChange.Add( new InputChangeHandlerWrapper( BACKUPIPADDRESS_OnChange_3, true ) );
        USERNAME.OnSerialChange.Add( new InputChangeHandlerWrapper( USERNAME_OnChange_4, true ) );
        PASSWORD.OnSerialChange.Add( new InputChangeHandlerWrapper( PASSWORD_OnChange_5, true ) );
        PORT.OnAnalogChange.Add( new InputChangeHandlerWrapper( PORT_OnChange_6, true ) );
        
        _SplusNVRAM.PopulateCustomAttributeList( true );
        
        NVRAM = _SplusNVRAM;
        
    }
    
    public override void LogosSimplSharpInitialize()
    {
        PROCESSOR  = new QscQsys.QsysCore();
        
        
    }
    
    public UserModuleClass_QSYS_CORE ( string InstanceName, string ReferenceID, Crestron.Logos.SplusObjects.CrestronStringEncoding nEncodingType ) : base( InstanceName, ReferenceID, nEncodingType ) {}
    
    
    
    
    const uint INITIALIZE__DigitalInput__ = 0;
    const uint USEEXTERNALCONNECTION__DigitalInput__ = 1;
    const uint DEBUGMODE__AnalogSerialInput__ = 0;
    const uint PORT__AnalogSerialInput__ = 1;
    const uint PRIMARYIPADDRESS__AnalogSerialInput__ = 2;
    const uint BACKUPIPADDRESS__AnalogSerialInput__ = 3;
    const uint USERNAME__AnalogSerialInput__ = 4;
    const uint PASSWORD__AnalogSerialInput__ = 5;
    const uint RESPONSE__AnalogSerialInput__ = 6;
    const uint ISINITIALIZED__DigitalOutput__ = 0;
    const uint PRIMARYISCONNECTED__DigitalOutput__ = 1;
    const uint BACKUPISCONNECTED__DigitalOutput__ = 2;
    const uint PRIMARYISACTIVE__DigitalOutput__ = 3;
    const uint BACKUPISACTIVE__DigitalOutput__ = 4;
    const uint ISLOGGEDIN__DigitalOutput__ = 5;
    const uint ISREDUNDANT__DigitalOutput__ = 6;
    const uint ISEMULATOR__DigitalOutput__ = 7;
    const uint DESIGNNAME__AnalogSerialOutput__ = 0;
    const uint COMMAND__AnalogSerialOutput__ = 1;
    const uint DEFAULT_PRIMARYIPADDRESS__Parameter__ = 10;
    const uint DEFAULT_BACKUPIPADDRESS__Parameter__ = 11;
    const uint DEFAULT_PORT__Parameter__ = 12;
    const uint DEFAULT_USERNAME__Parameter__ = 13;
    const uint DEFAULT_PASSWORD__Parameter__ = 14;
    const uint COREID__Parameter__ = 15;
    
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
