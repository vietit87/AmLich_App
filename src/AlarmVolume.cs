using System;
using System.Runtime.InteropServices;

// Windows Core Audio, default multimedia playback endpoint.
internal sealed class AlarmVolume : IDisposable {
 [ComImport,Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")] class Enumerator {}
 [ComImport,Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
 interface IDevices {void EnumAudioEndpoints(int flow,int mask,out IntPtr value);void GetDefaultAudioEndpoint(int flow,int role,out IDevice dev);}
 [ComImport,Guid("D666063F-1587-4E43-81F1-B948E807363F"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
 interface IDevice {void Activate(ref Guid iid,int context,IntPtr args,[MarshalAs(UnmanagedType.IUnknown)]out object result);}
 [ComImport,Guid("5CDF2C82-841E-4546-9722-0CF74078229A"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
 interface IVolume {
   void Register(IntPtr callback);void Unregister(IntPtr callback);void GetChannelCount(out uint count);
   void SetLevel(float db,ref Guid context);void SetScalar(float value,ref Guid context);
   void GetLevel(out float db);void GetScalar(out float value);
   void SetChannelLevel(uint channel,float db,ref Guid context);void SetChannelScalar(uint channel,float value,ref Guid context);
   void GetChannelLevel(uint channel,out float db);void GetChannelScalar(uint channel,out float value);
   void SetMute([MarshalAs(UnmanagedType.Bool)]bool mute,ref Guid context);void GetMute([MarshalAs(UnmanagedType.Bool)]out bool mute);
 }
 IVolume endpoint;float prior;bool muted,saved;Guid context=Guid.Empty;
 public void Start(int level){
   IDevices devices=null;IDevice device=null;
   try{
     devices=(IDevices)new Enumerator();devices.GetDefaultAudioEndpoint(0,1,out device);
     var iid=typeof(IVolume).GUID;object raw;device.Activate(ref iid,23,IntPtr.Zero,out raw);endpoint=(IVolume)raw;
     endpoint.GetScalar(out prior);endpoint.GetMute(out muted);saved=true;
     endpoint.SetScalar(level/100f,ref context);endpoint.SetMute(false,ref context);
   }catch(COMException){Dispose();}
   finally{if(device!=null)Marshal.ReleaseComObject(device);if(devices!=null)Marshal.ReleaseComObject(devices);}
 }
 public void Dispose(){
   if(endpoint==null)return;
   try{if(saved){if(muted)endpoint.SetMute(true,ref context);endpoint.SetScalar(prior,ref context);if(!muted)endpoint.SetMute(false,ref context);}}
   catch(COMException){}finally{Marshal.ReleaseComObject(endpoint);endpoint=null;saved=false;}
 }
}
